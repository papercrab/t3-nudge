# Contributing to T3 Nudge

Bug reports, ideas, themes and code are all welcome.

## Report a bug or suggest an idea

Open an [issue](https://github.com/papercrab/t3-nudge/issues). For a bug, include:

- Your T3 Nudge version and your system (Windows 10, Windows 11 or Ubuntu).
- What you did, what you expected and what happened.
- A screenshot, if it helps. Check it for private text first.

Never attach your `statev2.sqlite` or other T3 data. It can contain private conversations.

For a security problem, follow [SECURITY.md](SECURITY.md) instead of opening an issue.

## Share a theme

You do not need to write code. Make a theme in the app and click **Share**. See
[Share themes](README.md#share-themes).

## Change the code

For anything larger than a small fix, open an issue first so we can agree on the approach.

1. Fork the repository and create a branch.
2. Make your change. The README has a [map of the source files](README.md#build-from-source)
   and explains [how to add a built-in theme](README.md#add-a-built-in-theme).
3. Build and check it, as shown below.
4. Open a pull request that says what changed and why. Add screenshots if it changes how something looks.

### Build and check

You need the .NET 8 SDK and Python 3.

On Windows, in PowerShell:

```powershell
./scripts/publish.ps1
./scripts/smoke-test.ps1 artifacts/win-x64-selfcontained/T3Nudge.exe
```

On Ubuntu, where the smoke test also needs `sqlite3`:

```bash
scripts/package-deb.sh
sudo apt install ./artifacts/t3-nudge_*_amd64.deb
scripts/smoke-test.sh t3-nudge
```

The smoke test runs the app against a sample database and compares its messages with
`scripts/expected-messages.txt`. If you change the wording on purpose, update that file too.

To try your build without touching your own settings, set `T3NUDGE_HOME` to an empty folder and start
the app with `--demo`.

GitHub Actions builds and checks every pull request on Windows and Ubuntu.

### Keep in mind

- Formatting rules are in `.editorconfig`. Most editors apply them automatically.
- T3 Nudge must never write to T3's files.
- It must not contact the internet unless the user turns that on.
- Leave the Paper Crab logo and credit as they are. See [BRAND.md](BRAND.md).
- If users will notice your change, add a line under **Unreleased** in [CHANGELOG.md](CHANGELOG.md).

Contributions are released under the [MIT license](LICENSE).
