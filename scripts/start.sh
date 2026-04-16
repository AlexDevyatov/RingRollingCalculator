#!/usr/bin/env bash
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
API_PROJECT="$ROOT_DIR/src/Api/WebApplication1.Api.csproj"
DEFAULT_HTTP_PORT="${HTTP_PORT:-5192}"
DEFAULT_HTTPS_PORT="${HTTPS_PORT:-7192}"

cd "$ROOT_DIR"

"$ROOT_DIR/scripts/test.sh"

find_free_port() {
  local port="$1"

  while lsof -n -P -iTCP:"$port" -sTCP:LISTEN >/dev/null 2>&1; do
    port=$((port + 1))
  done

  echo "$port"
}

HTTP_PORT="$(find_free_port "$DEFAULT_HTTP_PORT")"
HTTPS_PORT="$(find_free_port "$DEFAULT_HTTPS_PORT")"

echo "Запуск API и статического фронтенда..."
echo "Откройте http://localhost:$HTTP_PORT или https://localhost:$HTTPS_PORT"

dotnet run --project "$API_PROJECT" --no-launch-profile --urls "http://localhost:$HTTP_PORT;https://localhost:$HTTPS_PORT"
