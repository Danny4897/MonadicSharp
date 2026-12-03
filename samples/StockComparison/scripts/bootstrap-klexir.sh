#!/usr/bin/env sh
set -eu
root=$(CDPATH= cd -- "$(dirname -- "$0")/.." && pwd)
mkdir -p "$root/.klexir"
clone_pin() {
  name=$1 sha=$2; dir="$root/.klexir/$name"
  if [ -e "$dir" ] && [ ! -d "$dir/.git" ]; then
    printf 'Refusing to overwrite %s\n' "$dir" >&2; exit 1
  fi
  if [ ! -d "$dir/.git" ]; then git init -q "$dir"; fi
  existing=$(git -C "$dir" rev-parse --verify HEAD 2>/dev/null || true)
  if [ -n "$existing" ] && [ "$existing" != "$sha" ]; then
    printf 'Wrong commit in %s. Move it aside and rerun.\n' "$dir" >&2; exit 1
  fi
  if [ -n "$(git -C "$dir" status --short)" ]; then
    printf 'Working tree in %s is not clean. Move it aside and rerun.\n' "$dir" >&2; exit 1
  fi
  if [ -z "$existing" ]; then
    git -C "$dir" fetch -q --depth=1 "https://github.com/Danny4897/$name.git" "$sha"
    git -C "$dir" checkout -q --detach "$sha"
  fi
  [ "$(git -C "$dir" rev-parse HEAD)" = "$sha" ]
}
clone_pin Klexir.Lang dc3b33fe067d3ccfd1cd2383ef23e6da8e9d6cdf
clone_pin Klexir.Runtime aae4da676ce4169338334d74cfe346b0681034c9
printf 'Pinned Klexir sources are ready. Run with -p:EnableKlexir=true.\n'
