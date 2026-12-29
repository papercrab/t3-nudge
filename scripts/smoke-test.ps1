# Check that a Windows build reads a sample T3 database correctly.
# Usage: ./scripts/smoke-test.ps1 <executable>
param(
  [Parameter(Mandatory = $true)]
  [string]$App
)

$ErrorActionPreference = "Stop"
$work = Join-Path ([IO.Path]::GetTempPath()) ("t3-nudge-smoke-" + [guid]::NewGuid())
New-Item -ItemType Directory -Path $work | Out-Null

function Invoke-Nudge([string[]]$NudgeArgs) {
  $stdout = Join-Path $work "stdout.txt"
  $stderr = Join-Path $work "stderr.txt"
  $process = Start-Process -FilePath $App -ArgumentList $NudgeArgs -Wait -PassThru -NoNewWindow -RedirectStandardOutput $stdout -RedirectStandardError $stderr
  return @{
    ExitCode = $process.ExitCode
    Output = (Get-Content -Raw $stdout)
  }
}

try {
  $db = Join-Path $work "sample.sqlite"
  python -c "import sqlite3, pathlib, sys; db, sql = sys.argv[1], pathlib.Path(sys.argv[2]).read_text(encoding='utf-8'); con = sqlite3.connect(db); con.executescript(sql); con.commit()" $db (Join-Path $PSScriptRoot "sample-db.sql")

  $check = Invoke-Nudge @("check", "--db", $db)
  if ($check.Output.Trim() -ne "17 pending") { throw "Expected '17 pending', got '$($check.Output)'" }

  $null = Invoke-Nudge @("check", "--json", "--db", $db)
  python -c "import subprocess, sys; sys.exit(subprocess.run([sys.executable, sys.argv[1]], stdin=open(sys.argv[2], encoding='utf-8-sig')).returncode)" (Join-Path $PSScriptRoot "check-messages.py") (Join-Path $work "stdout.txt")
  if ($LASTEXITCODE -ne 0) { throw "The pop-up messages are not as expected" }

  $missing = Invoke-Nudge @("check", "--db", (Join-Path $work "missing.sqlite"))
  if ($missing.ExitCode -eq 0) { throw "A missing database should fail" }

  Write-Host "Smoke test passed"
}
finally {
  Remove-Item -Recurse -Force $work
}
