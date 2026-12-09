#!/usr/bin/env bash
# Copies the compiled timepicker-ui CSS (produced by `cd app && npm run build:rollup`)
# into the Blazor RCL's static web assets. Re-run after changing the SCSS themes.
set -euo pipefail

repo_root="$(cd "$(dirname "$0")/../.." && pwd)"
dist="$repo_root/dist/css"
dest="$repo_root/blazor/src/TimepickerUI.Blazor/wwwroot/css"

if [ ! -d "$dist" ]; then
  echo "error: $dist not found. Run 'cd app && npm run build:rollup' first." >&2
  exit 1
fi

mkdir -p "$dest/themes"
cp "$dist/main.css" "$dest/"
cp "$dist/index.css" "$dest/"
cp "$dist"/themes/*.css "$dest/themes/"

echo "Synced CSS -> $dest"
