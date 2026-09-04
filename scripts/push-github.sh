#!/usr/bin/env bash
#
# 推送到 Remote_GitHub —— 乾淨版，不含 mockup/ output/ reference/
# 這三個目錄已在 .gitignore，master 本身就不帶它們，所以這裡就是一般 push。

set -euo pipefail
cd "$(git rev-parse --show-toplevel)"

BRANCH="$(git rev-parse --abbrev-ref HEAD)"

# 保險：確認乾淨版真的沒把本機資產帶進去
LEAKED="$(git ls-files -- mockup output reference || true)"
if [ -n "$LEAKED" ]; then
  echo "✗ master 上仍追蹤著本應只留 NAS 的檔案，中止推送：" >&2
  echo "$LEAKED" >&2
  echo "  修法：git rm -r --cached mockup output reference && git commit" >&2
  exit 1
fi

echo "→ 推送 $BRANCH → Remote_GitHub/$BRANCH"
git push Remote_GitHub "$BRANCH"
echo "✓ GitHub 推送完成"
