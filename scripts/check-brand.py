#!/usr/bin/env python3
"""Stop a build that has lost or changed the Paper Crab logo or credit. See BRAND.md.

After an approved change to a picture, run with --update and commit the result.
"""

from __future__ import annotations

import hashlib
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
SELF = Path(__file__).resolve()

PICTURES = {
    "src/T3Nudge/Assets/crab.svg": "9ecf61f25bbc3afbd1d1490f926c786d0208b3c8ac93348fc6fdaab020e70fad",
    "src/T3Nudge/Assets/icon.ico": "9f599c81f39afa14b98916449488dfee6bc346c733f66f329fe8ea67b2ff904c",
    "packaging/linux/t3-nudge.svg": "3c2f03477211efd9fb2f3a46c3ef1eb48982ebd51fd72a249ff436db7d7bc32e",
}

WORDS = {
    "LICENSE": ["Copyright (c) 2026 papercrab"],
    "README.md": ["Made by Paper Crab."],
    "src/T3Nudge/Ui.cs": ['Text("Paper Crab"', 'Note("Made by")'],
    "src/T3Nudge/HomePage.cs": ["Inset(Masthead())", "new CrabMark", "Ui.MadeBy()"],
    "src/T3Nudge/T3Nudge.csproj": ["<Company>Paper Crab</Company>"],
}


def fingerprint(name: str) -> str:
    data = (ROOT / name).read_bytes()
    if name.endswith(".svg"):
        data = data.replace(b"\r\n", b"\n")  # Git may change these on Windows.
    return hashlib.sha256(data).hexdigest()


def main() -> int:
    if "--update" in sys.argv:
        text = SELF.read_text(encoding="utf-8")
        for name in PICTURES:
            text = re.sub(rf'("{re.escape(name)}": ")[^"]*', rf"\g<1>{fingerprint(name)}", text)
        SELF.write_text(text, encoding="utf-8", newline="\n")
        print("Updated")
        return 0

    problems = []
    for name, expected in PICTURES.items():
        if not (ROOT / name).exists():
            problems.append(f"{name} is missing")
        elif fingerprint(name) != expected:
            problems.append(f"{name} was changed")
    for name, words in WORDS.items():
        text = (ROOT / name).read_text(encoding="utf-8") if (ROOT / name).exists() else ""
        problems += [f"{name} no longer has: {word}" for word in words if word not in text]
    for problem in problems:
        print(problem, file=sys.stderr)
    print("Brand check failed. See BRAND.md." if problems else "Brand check passed")
    return 1 if problems else 0


if __name__ == "__main__":
    sys.exit(main())
