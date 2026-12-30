# T3 Nudge

**Never leave T3 Code waiting without knowing it.** T3 Nudge pops up when
[T3 Code](https://t3.codes) needs your approval or an answer and you are in another window.

![A pop-up that says a project wants to run the command npm test, with Approve, Decline and Dismiss buttons and a small Show T3 button](docs/popup.png)

**[Download for Windows or Ubuntu](https://github.com/papercrab/t3-nudge/releases/latest)** | [How to install](#install)

Free and open source. Unofficial: not made or endorsed by T3 Tools, Inc.

## Why use it

An agent can stop to ask you something minutes after you look away, and it waits until
you answer. T3 Nudge helps when you:

- **Answer without switching windows.** Approve or decline a simple request right on the pop-up.
- **Do something else during a long task.** Read, write or browse, and come back when you are needed.
- **Run several threads at once.** The pop-up names the thread that is waiting.
- **Want to know if it is urgent.** See the command or question before you switch windows.
- **Step away from your desk.** The pop-up stays on screen until you deal with it.

It only tells you when T3 needs you, not when a task finishes.

## How it works

1. T3 Code asks for something while you are in another window.
2. A pop-up shows which thread is waiting and what it wants.
3. Click **Approve** or **Decline** to answer, **Show T3** to answer there, or **Dismiss** to hide the pop-up.

See [Answer from the pop-up](#answer-from-the-pop-up) for when the answer buttons appear.

## Install

You need T3 Code desktop, opened and signed in at least once. Nothing else.

### Windows 10 or 11

1. Download `T3Nudge.exe` from the [latest release](https://github.com/papercrab/t3-nudge/releases/latest) and save it somewhere easy, such as the Desktop.
2. Double-click it.
3. If Windows says **Windows protected your PC**, click **More info**, then
   **Run anyway**. The file is unsigned, so only do this if you got it from the release page above.
4. The T3 Nudge window opens. Click **Try it out**. A pop-up should appear.
5. Close the window. T3 Nudge keeps running and starts when you sign in.

To stop it, right-click the crab icon near the clock (it may be
behind the small **^**) and choose **Exit**. To remove it, turn off
**Start when I sign in**, then delete the file.

### Ubuntu 24.04 (Intel/AMD, 64-bit)

1. Download `t3-nudge_0.7.0_amd64.deb` from the [latest release](https://github.com/papercrab/t3-nudge/releases/latest) to Downloads.
2. Open **Terminal** and run:

   ```bash
   sudo apt install ~/Downloads/t3-nudge_0.7.0_amd64.deb
   ```

3. Open **T3 Nudge** from the app menu.
4. In its window, click **Try it out**. A pop-up should appear.

To stop it, click the crab icon in the top bar and choose **Exit**. To remove it, run
`sudo apt remove t3-nudge`.

### Ubuntu notes

- Ubuntu's default Wayland session does not let apps see each other's windows. If
  T3 Code runs natively on Wayland, the pop-up also appears while you are in T3.
- **Show T3** opens T3 Code by its installed app entry (`com.t3tools.T3Code`) when
  its window cannot be found.
- The tray icon needs AppIndicator support. Ubuntu includes it. Plain GNOME needs
  the AppIndicator extension.

## Answer from the pop-up

**Approve** says yes once, the same as **Approve** in T3 Code. It never chooses "always allow".
**Decline** says no, the same as **Decline** in T3 Code. The agent is told you said no. **Dismiss** is not an answer:
it only hides the pop-up, and T3 Code keeps waiting.

- They appear for yes-or-no requests: run a command, change or read a file, use an app, or
  get a permission.
- If the text is long, **Approve** says **Read more** until you reach the end.
- Questions, sign-ins, code pushes and anything the pop-up cannot show in full still open in T3.
- They wake up a moment after the pop-up appears, so a stray click does not answer for you.
- If T3 Code is set to full access, it seldom asks, so you will seldom see the buttons.

To remove them, open T3 Nudge and untick **Show Approve and Decline**.

## Themes

![The T3 Nudge window, with a theme slideshow, your own themes and ready-made ones](docs/themes.png)

| Theme | What you see |
| --- | --- |
| Plain card | Default. A small T3-style card |
| Ocean animals | A sea creature holds the message, with two small friends |
| Fruit | A large fruit with two smaller ones |
| Sticky notes | A stack of paper notes with tape, a pin or a clip |
| Robot inventions | A blueprint of a robot idea, named and labeled |
| Modern girl | A soft handbag, a compact mirror or a perfume bottle, in glass |
| Femme fatale | A nightcap, a black cat full of city lights, or a love letter |
| Garden | Flowers under a bell jar, a planted glass bowl, or a lily pond |
| Sports | A winner's cup, a fan-shaped backboard, or a breaking wave |

The decorative themes show a different picture each time, and none repeats until
all have been shown (or the app restarts).

To open themes:

1. Open **T3 Nudge** again, the same way you started it. Its window opens, even if it is already running.
2. Click a theme. It is saved straight away.

You can also click **Change theme** on any pop-up, or click the crab
icon near the clock (Windows, sometimes behind the **^**) or in the top bar (Ubuntu).

### Move the pop-up

Drag the pop-up by any part except its buttons. The next one appears in the same spot. To undo it, open
T3 Nudge and click **Move it back to the corner**.

### Pick a font

Under **Font**, choose one of nine free fonts for your pop-ups: Nunito, Roboto, Open Sans, Montserrat,
Poppins, Fredoka, Gelasio, Atkinson Hyperlegible or Inter.

To use another, click **Add your own font** and pick a `.ttf` or `.otf` file. If the font comes as several
files, such as regular and bold, pick them all together. [Google Fonts](https://fonts.google.com) has many
open source ones. Added fonts stay on your computer and are never shared with your themes. **Remove this font**
deletes the app's copy.

### Make your own

1. Open T3 Nudge and click **Make your own theme**.
2. Describe it, such as "a sleepy orange cat with a ball of yarn".
3. Type how many pictures should take turns, from 1 to 20. Each new pop-up shows a different one. Click **Draw my theme**.
4. Ask for changes until you like it. Give it a name and put your own name in **Made by**.
5. Click **Save and use**, or **Save for later**. **Back to themes** returns to the main page.

To add pictures to a theme you already have, click **Edit**, type a higher number and click **Redraw it**. The ones
you have stay as they are. More pictures take longer and use more of your AI plan.

This uses Claude Code or Codex if you have one, with your own account and its usage limits.
With any other AI chat, open **Use a different AI chat, or paste a theme from a friend** and follow the steps.

Your themes are listed under **Your themes**, where you can edit, share or delete each one. Click
**Select several** to delete several at once. They are saved as small files in `%APPDATA%\T3Nudge\themes`
on Windows or `~/.config/T3Nudge/themes` on Ubuntu.

### Share themes

Click **Share** under one of your themes:

- **Share with everyone** copies the theme and opens a GitHub page to paste it into. You need a
  GitHub account, and the page is public. Themes are checked before they join the community slideshow.
- **Save a file to send** makes a file. A friend opens it with **Add a theme file**.
- **Copy to paste in a message** copies it as text.

A theme holds only words, colors and shapes, so it cannot run anything.

To see what others made, click **Show top community themes** in the slideshow. The ones with the most
votes come first. To vote, click **Vote on GitHub** and give the theme a thumbs up.

### Make an NFT collection

Under **Your themes**, click **Select several**, tick some themes and click **Make a collection**. T3 Nudge saves
a folder with a picture of each theme (the first, if it has several) and its details in the ERC-721 metadata format that NFT marketplaces use.

T3 Nudge does not mint anything, sell anything or connect to a wallet. You do that with a marketplace
or minting tool you choose. Minting is public, can cost money and usually cannot be undone. Only mint
work you made.

## Details

| Behavior | Detail |
| --- | --- |
| Detect waiting work | Reads T3's local database every 2.5 seconds, read-only |
| Pop-up | Lower-right of the screen under the pointer, until you drag it somewhere else. Does not take keyboard focus |
| Move it | Drag any part except the buttons. It stays on that screen, in that spot. **Move it back to the corner** in the T3 Nudge window undoes it |
| Hide while T3 is focused | See [Ubuntu notes](#ubuntu-notes) for the Wayland exception |
| Show T3 | Brings T3 Code forward |
| Approve or Decline | Says yes once, or no, through T3 Code on this computer |
| Dismiss | Hides that request until restart or **Show pending again** |
| Start at login | On by default. Turn it off in the tray menu |
| Size | Small, Medium or Large, in the T3 Nudge window |
| Light or dark | Matches the system, or pick one in the theme window. Only the plain card, ocean and fruit themes change, and themes you make. The others keep their own colors |

T3 Nudge never writes to T3's files. Approvals go through T3 Code itself.

## What the pop-up says

| T3 is asking to | Pop-up |
| --- | --- |
| Run a command | Wants to run a command |
| Change or read files | Wants to change files, Wants to read a file |
| Use a connected app | An app needs your OK, with the app's name |
| Push code that runs Git hooks | Wants to push code, with the branch |
| Get another permission | Needs your permission |
| Ask you something | Has a question for you, with the question |
| Get a sign-in or secret | Needs a sign-in or secret, with what it is for |
| Link or move to another computer | Wants to link a computer, Wants to switch computers |
| Send feedback to T3 | Wants to send T3 feedback |

Each click on **Try it out** shows a different example, labeled as a test.

## Privacy

- The app contacts nothing on the internet by itself, unless you turn on **Show top community themes**.
  Then it gets the list from GitHub each time you open its window. GitHub sees your IP address, as with any website.
- **Approve** and **Decline** ask T3's own command-line tool for a permission that lasts two minutes, then send
  your answer to T3 Code on this computer. The permission is not saved.
- **Make theme** runs your Claude Code or Codex, which sends your description to that service.
- Reads `~/.t3/userdata/statev2.sqlite` (`%USERPROFILE%\.t3\...` on Windows), or
  the same file under `T3CODE_HOME` if that is set.
- Request text appears on screen. Exit before sharing your screen.
- Sign-in and secret requests show only the name of what is needed, never the secret itself.
- A keyword filter hides text that looks like a secret. It is not complete.
- Never send anyone your `statev2.sqlite` or other T3 data.

## Keep track of it

- The tray tooltip shows `T3 Nudge | N pending`.
- `T3Nudge.exe check` on Windows, or `t3-nudge check` on Ubuntu, prints the pending count.
- GitHub Actions builds Windows and Ubuntu on each pull request and each change to `main`, then keeps those files as run artifacts.
- The version is in `src/T3Nudge/T3Nudge.csproj`.

## Build from source

Needs the .NET 8 SDK.

| Output | Command | Run on |
| --- | --- | --- |
| `artifacts/win-x64-selfcontained/T3Nudge.exe` | `./scripts/publish.ps1` | Windows |
| `artifacts/t3-nudge_<version>_amd64.deb` | `scripts/package-deb.sh` | Linux |
| `artifacts/t3-nudge_<version>_amd64.deb` | `python scripts/package-deb.py` after a linux-x64 publish | Windows or Linux |

`scripts/check-brand.py` stops a build that has lost or changed the Paper Crab logo or credit.
`scripts/smoke-test.ps1` and `scripts/smoke-test.sh` check a build against a
sample database shaped like live T3. CI builds both and attaches them to each run.

```
src/T3Nudge/
  Program.cs                entry point, options, single-instance lock
  SingleInstance.cs         a second launch opens the running copy
  App.cs                    tray icon, polling
  T3Responder.cs            sends a yes or no to T3 Code
  Command.cs                runs the T3, Claude Code and Codex tools
  PopupWindow.cs            the floating window
  NotificationView.cs       text and buttons, shared with the previews
  GlassPane.cs              blur and tint for the glass themes
  ThemeWindow.cs            the main window, one page at a time
  HomePage.cs               slideshow, settings and the list of themes
  Slideshow.cs              featured and community themes
  CreateThemePage.cs        make, name and credit a theme
  CollectionPage.cs         prepare an NFT collection
  Ui.cs                     shared look of the window
  Brand.cs                  the Paper Crab mark and shapes
  PopupFonts.cs             fonts that come with the app or are added
  PopupPlace.cs             where the user dragged the pop-up
  Themes/                   artwork, one file per theme, and themes users make
  T3Theme.cs                T3's light and dark colors
  Settings.cs               saved choices
  Autostart.cs              start at login
  PendingRequestReader.cs   read-only database query
  RequestMessage.cs         the wording for each kind of request
  Platform/                 finding and showing the T3 window, per system
packaging/linux/            app menu entry and icon
```

Options: `check` prints the pending count and exits, `check --json` prints the
pending requests, `--demo` shows the test pop-up at start, `--background` starts
without opening the window, `--db <path>` reads another database. Set `T3NUDGE_HOME` to a folder
to run a separate test copy with its own settings.

## Add a built-in theme

Create a file in `Themes/` that returns a `BoxTheme`, and add it to
`ThemeCatalog`. Keep artwork outside `Scene.Body`, where the text goes. For a glass
theme, use `ObjectScene`, which blurs what is behind the text so it stays readable.

## Approve a community theme

For the project owner. Shared themes arrive as issues labeled `theme-submission`. Paste one into
T3 Nudge to see it, then add the label `community-theme` to list it. Remove the label or close the
issue to take it down. The poster can still edit the issue afterwards, so look again now and then.

## License

MIT. See [LICENSE](LICENSE). The fonts that come with the app are under the
SIL Open Font License. Their [licenses](src/T3Nudge/Assets/Fonts/Licenses) are included.

The Paper Crab name and crab logo are not covered by the MIT license. See [BRAND.md](BRAND.md) before you
share a changed copy.

Made by Paper Crab.
