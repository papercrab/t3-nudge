#!/usr/bin/env python3
"""Build the Ubuntu .deb from a linux-x64 publish. Works on Windows or Linux."""

from __future__ import annotations

import io
import os
import tarfile
import time
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
PUBLISH = ROOT / "artifacts" / "linux-x64-selfcontained"


def read_version() -> str:
    text = (ROOT / "src" / "T3Nudge" / "T3Nudge.csproj").read_text(encoding="utf-8")
    start = text.index("<Version>") + len("<Version>")
    end = text.index("</Version>", start)
    return text[start:end]


def add_bytes(tar: tarfile.TarFile, name: str, data: bytes, mode: int = 0o644) -> None:
    info = tarfile.TarInfo(name)
    info.size = len(data)
    info.mode = mode
    info.mtime = int(time.time())
    info.uid = 0
    info.gid = 0
    info.uname = "root"
    info.gname = "root"
    tar.addfile(info, io.BytesIO(data))


def add_dir(tar: tarfile.TarFile, name: str) -> None:
    info = tarfile.TarInfo(name)
    info.type = tarfile.DIRTYPE
    info.mode = 0o755
    info.mtime = int(time.time())
    info.uid = 0
    info.gid = 0
    info.uname = "root"
    info.gname = "root"
    tar.addfile(info)


def add_symlink(tar: tarfile.TarFile, name: str, target: str) -> None:
    info = tarfile.TarInfo(name)
    info.type = tarfile.SYMTYPE
    info.linkname = target
    info.mode = 0o777
    info.mtime = int(time.time())
    info.uid = 0
    info.gid = 0
    info.uname = "root"
    info.gname = "root"
    tar.addfile(info)


def tar_gz(builder) -> bytes:
    raw = io.BytesIO()
    with tarfile.open(fileobj=raw, mode="w:gz") as tar:
        builder(tar)
    return raw.getvalue()


def ar_member(name: str, data: bytes) -> bytes:
    header = (
        f"{name:<16}{int(time.time()):<12}{0:<6}{0:<6}{0o100644:<8}{len(data):<10}".encode("ascii")
        + b"`\n"
    )
    if len(header) != 60:
        raise RuntimeError(f"bad ar header for {name}: {len(header)}")
    padding = b"\n" if len(data) % 2 else b""
    return header + data + padding


def main() -> None:
    version = read_version()
    output = ROOT / "artifacts" / f"t3-nudge_{version}_amd64.deb"
    if not (PUBLISH / "T3Nudge").exists():
        raise SystemExit(f"Missing Linux publish at {PUBLISH}")

    files: list[tuple[Path, str, int]] = []
    total = 0
    for path in sorted(PUBLISH.rglob("*")):
        if path.is_file():
            relative = path.relative_to(PUBLISH).as_posix()
            mode = 0o755 if path.name == "T3Nudge" or path.suffix == ".so" or path.name == "createdump" else 0o644
            files.append((path, f"usr/lib/t3-nudge/{relative}", mode))
            total += path.stat().st_size

    desktop = (ROOT / "packaging" / "linux" / "t3-nudge.desktop").read_bytes()
    icon = (ROOT / "packaging" / "linux" / "t3-nudge.svg").read_bytes()
    copyright_text = (ROOT / "LICENSE").read_bytes()
    total += len(desktop) + len(icon) + len(copyright_text)

    def build_data(tar: tarfile.TarFile) -> None:
        for directory in (
            "usr",
            "usr/bin",
            "usr/lib",
            "usr/lib/t3-nudge",
            "usr/share",
            "usr/share/applications",
            "usr/share/icons",
            "usr/share/icons/hicolor",
            "usr/share/icons/hicolor/scalable",
            "usr/share/icons/hicolor/scalable/apps",
            "usr/share/doc",
            "usr/share/doc/t3-nudge",
        ):
            add_dir(tar, directory)
        for path, name, mode in files:
            add_bytes(tar, name, path.read_bytes(), mode)
        add_symlink(tar, "usr/bin/t3-nudge", "../lib/t3-nudge/T3Nudge")
        add_bytes(tar, "usr/share/applications/t3-nudge.desktop", desktop)
        add_bytes(tar, "usr/share/icons/hicolor/scalable/apps/t3-nudge.svg", icon)
        add_bytes(tar, "usr/share/doc/t3-nudge/copyright", copyright_text)

    control = f"""Package: t3-nudge
Version: {version}
Architecture: amd64
Maintainer: papercrab <334806119+papercrab@users.noreply.github.com>
Installed-Size: {max(1, total // 1024)}
Depends: libc6, libstdc++6, libx11-6, libice6, libsm6, libxcursor1, libxi6, libxrandr2, libfontconfig1, libgtk-3-bin
Section: utils
Priority: optional
Description: Unofficial pop-up for T3 Code approvals
 Shows a small card when T3 Code is waiting for an approval or a reply
 and is not the focused window. Reads the local T3 database read-only.
""".encode("utf-8")

    def build_control(tar: tarfile.TarFile) -> None:
        add_bytes(tar, "control", control)

    package = (
        b"!<arch>\n"
        + ar_member("debian-binary", b"2.0\n")
        + ar_member("control.tar.gz", tar_gz(build_control))
        + ar_member("data.tar.gz", tar_gz(build_data))
    )
    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_bytes(package)
    print(f"Built {output} ({output.stat().st_size} bytes)")


if __name__ == "__main__":
    main()
