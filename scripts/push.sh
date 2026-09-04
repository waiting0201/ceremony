#!/usr/bin/env bash
#
# 一次推兩個 remote：
#   Remote_GitHub ← 乾淨版（不含 mockup / output / reference）
#   Remote_NAS    ← 完整版（多帶 mockup / reference）
#
# 平常只要跑這支就好：./scripts/push.sh

set -euo pipefail
DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"

"$DIR/push-github.sh"
echo
"$DIR/push-nas.sh"
