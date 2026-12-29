"""Compare `check --json` output (stdin) with expected-messages.txt."""
import json
import sys
from pathlib import Path

wanted = Path(__file__).with_name("expected-messages.txt").read_text(encoding="utf-8").splitlines()
actual = [
    f"{r['Kind']} | {r['Body']}".replace("\n", " / ") + (" | approve" if r["CanApprove"] else "")
    for r in json.load(sys.stdin)
]
for line in [f"missing: {w}" for w in wanted if w not in actual] + [f"unexpected: {a}" for a in actual if a not in wanted]:
    print(line)
sys.exit(actual != wanted)
