#!/usr/bin/env bash
# Build a self-contained .deb for Ubuntu. Run on Linux with the .NET 8 SDK.
set -euo pipefail
cd "$(dirname "$0")/.."

version=$(sed -n 's:.*<Version>\(.*\)</Version>.*:\1:p' src/T3Nudge/T3Nudge.csproj)
root=artifacts/deb-root
output="artifacts/t3-nudge_${version}_amd64.deb"
rm -rf "$root"

dotnet publish src/T3Nudge/T3Nudge.csproj -c Release -r linux-x64 --self-contained true \
  -o "$root/usr/lib/t3-nudge"

install -Dm644 packaging/linux/t3-nudge.desktop "$root/usr/share/applications/t3-nudge.desktop"
install -Dm644 packaging/linux/t3-nudge.svg "$root/usr/share/icons/hicolor/scalable/apps/t3-nudge.svg"
install -Dm644 LICENSE "$root/usr/share/doc/t3-nudge/copyright"
mkdir -p "$root/usr/bin" "$root/DEBIAN"
ln -s ../lib/t3-nudge/T3Nudge "$root/usr/bin/t3-nudge"
find "$root/usr" -type d -exec chmod 755 {} +
find "$root/usr/lib" -type f -exec chmod 644 {} +
chmod 755 "$root/usr/lib/t3-nudge/T3Nudge"

cat > "$root/DEBIAN/control" <<CONTROL
Package: t3-nudge
Version: $version
Architecture: amd64
Maintainer: papercrab <334806119+papercrab@users.noreply.github.com>
Installed-Size: $(du -sk "$root/usr" | cut -f1)
Depends: libc6, libstdc++6, libx11-6, libice6, libsm6, libxcursor1, libxi6, libxrandr2, libfontconfig1, libgtk-3-bin
Section: utils
Priority: optional
Description: Pop-up for T3 Code approvals
 Shows a small card when T3 Code is waiting for an approval or a reply
 and is not the focused window. Reads the local T3 database read-only.
CONTROL

dpkg-deb --build --root-owner-group "$root" "$output"
echo "Built $output"
