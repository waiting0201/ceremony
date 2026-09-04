#!/usr/bin/env bash
#
# 推送到 Remote_NAS（私有網路磁碟）—— 比 GitHub 多帶 mockup/ 與 reference/
#
# 為什麼需要這支腳本：
#   git 的 .gitignore 是 repo 層級的，同一個 commit 推到哪個 remote 內容都一樣，
#   無法「依 remote 忽略不同目錄」。所以：
#     master → 乾淨版，推 Remote_GitHub
#     nas    → master + 一個把本機資產納入的 commit，推 Remote_NAS
#   nas 分支的那個 commit 每次執行都重建（父節點跟著 master 走），
#   因此對 NAS 必然是 --force；NAS 是單人備份用的 bare repo，這樣沒問題。
#
# 實作上用暫存 index（GIT_INDEX_FILE），全程不切分支、不動工作區。

set -euo pipefail
cd "$(git rev-parse --show-toplevel)"

REMOTE="Remote_NAS"
NAS_BRANCH="nas"

# NAS 要帶、但 master 不帶的目錄
INCLUDE=(mockup reference)

# 即使在 NAS 也不要進 git 歷史的東西：
#   *.bak / *.trn —— DB 備份，102M 且含 PII，一旦 commit 就永久留在歷史裡
#   .DS_Store     —— macOS 雜訊
# 若哪天真的想把 DB 備份也推上 NAS，把下面兩行 ':!*.bak' ':!*.trn' 拿掉即可。
EXCLUDE=(':!*.bak' ':!*.trn' ':!.DS_Store' ':!*/.DS_Store')

BRANCH="$(git rev-parse --abbrev-ref HEAD)"

# 有未提交的變更就停：add -f 會把 WIP 一起塞進 NAS commit，那不是我們要的
if ! git diff --quiet || ! git diff --cached --quiet; then
  echo "✗ 工作區有未提交的變更，請先 commit 或 stash 再推 NAS" >&2
  git status --short >&2
  exit 1
fi

if ! git ls-remote --exit-code "$REMOTE" >/dev/null 2>&1; then
  # 空的 bare repo 也會走到這裡（沒有 ref），所以只在「連不上」時才擋
  if ! git remote get-url "$REMOTE" >/dev/null 2>&1; then
    echo "✗ 找不到 remote：$REMOTE" >&2
    exit 1
  fi
fi

echo "→ 以 $BRANCH 為基礎重建 $NAS_BRANCH 分支…"

TMP_INDEX="$(mktemp -u -t ceremony-nas-index)"
trap 'rm -f "$TMP_INDEX"' EXIT
export GIT_INDEX_FILE="$TMP_INDEX"

git read-tree "$BRANCH"
git add -f -- "${INCLUDE[@]}" "${EXCLUDE[@]}"

ADDED="$(git ls-files -- "${INCLUDE[@]}" | wc -l | tr -d ' ')"
TREE="$(git write-tree)"
COMMIT="$(git commit-tree "$TREE" -p "$BRANCH" \
  -m "chore(nas): 納入本機資產（$(IFS=' / '; echo "${INCLUDE[*]}")）

此 commit 由 scripts/push-nas.sh 自動產生，每次推送重建。
不要在其上開發——它的父節點永遠跟著 $BRANCH 走。")"

git update-ref "refs/heads/$NAS_BRANCH" "$COMMIT"
unset GIT_INDEX_FILE

echo "→ 納入 $ADDED 個本機資產檔案"
echo "→ 推送 $NAS_BRANCH → $REMOTE/$BRANCH"
git push --force "$REMOTE" "$NAS_BRANCH:$BRANCH"
echo "✓ NAS 推送完成"
