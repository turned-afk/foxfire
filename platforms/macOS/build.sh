#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")/../.."
[[ "$(uname -s)" == Darwin ]] || { echo "A Mac is required"; exit 1; }
host=$(uname -m)
echo "Build host: $host; distribution: arm64"
mkdir -p dist artifacts
work=$(mktemp -d "$PWD/artifacts/macos.XXXXXX")
app="$work/Foxfire.app"
bin="$app/Contents/MacOS"
res="$app/Contents/Resources"
mkdir -p "$bin" "$res" "$work/Fox.iconset"
cp platforms/macOS/Info.plist "$app/Contents/"
plutil -lint "$app/Contents/Info.plist"

dotnet publish platforms/SDL/Foxfire.csproj -c Release -r osx-arm64 --self-contained true \
  -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true -o "$bin"
file "$bin/Foxfire"
lipo -verify_arch arm64 "$bin/Foxfire"
test -f "$bin/libSDL2.dylib"
test -f "$bin/libSkiaSharp.dylib"

for size in 16 32 128 256 512; do
  sips -z "$size" "$size" docs/fox.png --out "$work/Fox.iconset/icon_${size}x${size}.png" >/dev/null
  sips -z "$((2*size))" "$((2*size))" docs/fox.png --out "$work/Fox.iconset/icon_${size}x${size}@2x.png" >/dev/null
done
iconutil -c icns "$work/Fox.iconset" -o "$res/Fox.icns"

packages=${NUGET_PACKAGES:-"$HOME/.nuget/packages"}
skia="$packages/skiasharp.nativeassets.macos/3.119.1"
cp "$skia/LICENSE.txt" "$res/SkiaSharp-LICENSE.txt"
cp "$skia/THIRD-PARTY-NOTICES.txt" "$res/SkiaSharp-NOTICES.txt"
for path in "$packages"/microsoft.netcore.app.runtime.osx-arm64/10.0.*; do
  if [[ -f "$path/LICENSE.TXT" ]]; then
    cp "$path/LICENSE.TXT" "$res/dotnet-LICENSE.txt"
    cp "$path/THIRD-PARTY-NOTICES.TXT" "$res/dotnet-NOTICES.txt"
  fi
done
cp platforms/macOS/SDL-LICENSE.txt "$res/"
for lib in "$bin"/*.dylib; do
  lipo -verify_arch arm64 "$lib"
  codesign --force --sign - --timestamp=none "$lib"
done
codesign --force --sign - --timestamp=none "$app"
codesign --verify --deep --strict --verbose=2 "$app"

# Never publish the Intel test build. On ARM, play the exact unzipped app.
zip="$work/Foxfire-macOS-Apple-Silicon.zip"
ditto -c -k --keepParent "$app" "$zip"
ditto -x -k "$zip" "$work/unpacked"
codesign --verify --deep --strict "$work/unpacked/Foxfire.app"
game="$work/unpacked/Foxfire.app/Contents/MacOS/Foxfire"
if [[ "$host" == x86_64 ]]; then
  echo "Testing identical game sources on Intel. The ARM64 archive is signature-checked only."
  dotnet publish platforms/SDL/Foxfire.csproj -c Release -r osx-x64 --self-contained true \
    -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true -o "$work/intel"
  game="$work/intel/Foxfire"
fi
mkdir "$work/test"
cp tests/routes/*.bin "$work/test/"
(
  cd "$work/test"
  SDL_AUDIODRIVER=dummy "$game" --test
  grep -q '^PASS' results.txt
)
cp "$work/test/"*.png "$work/test/results.txt" dist/
cp "$zip" dist/
shasum -a 256 "dist/$(basename "$zip")"
