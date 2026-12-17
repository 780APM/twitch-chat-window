# Twitch Chat Window

![Twitch Chat Window — Live Twitch chat on one screen](branding/wordmark.png)

A small Twitch chat overlay with adjustable opacity, free positioning and click-through mode.

After you connect and switch back to your game, the overlay stays hidden until a chat message arrives. Each new message restarts a **30-second** reading period. When chat goes quiet, the whole window fades away, including the header and stream metrics. The next message brings it back at your chosen opacity without taking focus.

Use **Alt+Tab** to review the current channel’s chat. The window stays visible while focused. With click-through locked, use **Page Up** and **Page Down** to scroll, **Home** for the first message and **End** for the latest. Switching back to your game resumes the original timer and keeps the lock in place. History stays in memory until you switch channels or quit. Moderated messages are removed.

After connecting to a channel, the overlay shows broadcast uptime and the current viewer count, including in click-through mode. It checks the public channel name through [IVR](https://api.ivr.fi/) once a minute and updates the uptime clock between checks. Offline streams and unavailable metrics are labeled separately.

## Download

Open the **[latest release](https://github.com/780APM/twitch-chat-window/releases/latest)** and choose your operating system:

- **Windows:** `TwitchChatWindow.exe`
- **Linux:** `TwitchChatWindow-x86_64.AppImage`

GitHub also generates source-code archives automatically. You do not need those to use the app.

## Linux — KDE Plasma 6+

1. Download **TwitchChatWindow-x86_64.AppImage**.
2. Right-click it, open **Properties → Permissions**, and allow it to run as an executable.
3. Open the AppImage. It saves a copy for your user account and adds **Twitch Chat Window** to your application menu/search. No sudo, repository setup or .NET installation is needed.
4. Enter a Twitch username and connect. Drag the title to place the window anywhere, including across monitors. Drag the bottom-right grip to resize it.
5. Choose **Click through** before returning to your game. Press **Ctrl+Shift+F10** to unlock the running overlay without restarting it or taking focus from your game.

The Linux AppImage includes .NET, GTK 3 and their supporting libraries. It requires **KDE Plasma 6 or newer** on x86-64 Linux with glibc 2.35 or newer, including current Arch/CachyOS. A Wayland session also needs XWayland, which is normally already present on Plasma. The app can run in Plasma X11 sessions too. If a shortcut is already assigned elsewhere, change **Unlock overlay** under **Twitch Chat Window** in Plasma’s keyboard shortcut settings. You can also right-click the app launcher and choose **Unlock overlay**. Alt+Tab, taskbar restore and reopening the launcher all preserve the lock.

The app stays above fullscreen Wayland and X11 games. On first launch it automatically adds a KDE window rule that raises only Twitch Chat Window above fullscreen windows. It keeps one movable window and one taskbar entry. **−** minimizes it and **×** quits.

The rule appears as **Twitch Chat Window above fullscreen games** under **System Settings → Window Management → Window Rules**. Existing rules are preserved, with a backup at `~/.config/kwinrulesrc.before-twitch-chat-window` when a rules file already exists. When uninstalling, you can remove this rule along with the saved AppImage and launcher.

The saved copy is `~/.local/share/twitch-chat-window/TwitchChatWindow.AppImage` (or under `XDG_DATA_HOME` when set). Launching a newer downloaded AppImage replaces that saved copy and updates the launcher. Close an older running version once after upgrading so the next launch loads the new version.

### Previous pacman installations

AppImage replaces our custom pacman distribution. If you ran an earlier repository setup, remove the `Include = /etc/pacman.d/twitch-chat-window.conf` line that setup added to `/etc/pacman.conf`, then remove that app-specific drop-in file. If you added a full `[twitch-chat-window]` section manually, remove only that section. Other repositories should remain unchanged. You can remove the older system package after the AppImage is working. Existing git tags preserve the old packaging source.

## Windows

Download **TwitchChatWindow.exe** and open it on Windows 10 or 11 with .NET Framework 4.8 or later.

Enter a Twitch username and connect. Drag the title to move the overlay, or its edges to resize it. Use **Opacity** to adjust visibility, choose **Click through** before playing, and press **Ctrl+Shift+F10** to unlock it from your game. Use borderless fullscreen or windowed mode if exclusive fullscreen hides the overlay.

The app reads public Twitch chat over a secure WebSocket connection. Timestamps show local time and the feed reconnects automatically if the connection drops.

## Build from source

On Windows, run `powershell -ExecutionPolicy Bypass -File .\Build.ps1`. The script uses the compiler included in Windows .NET Framework and creates `TwitchChatWindow.exe`.

On Linux, install the .NET 10 SDK and run `./linux/build.sh` to publish into `out/TwitchChatWindow`. Run `./linux/build-appimage.sh` on Ubuntu 22.04 to produce `out/TwitchChatWindow-x86_64.AppImage`; the build job in `.github/workflows/build.yml` lists its development dependencies. Set `DOTNET=/path/to/dotnet` if the SDK is outside your PATH. Packaging tools are checked against pinned SHA-256 hashes.

## Publishing

Set the shared Linux and Windows version in `VERSION`, update `linux/RELEASE-NOTES.md`, then push a matching version tag. GitHub Actions builds the AppImage on Ubuntu 22.04, tests the real AppImage on Arch KDE Wayland, builds Windows, and publishes exactly two application files after the checks pass. Checksums appear in the release notes rather than as another download.

The [brand assets](branding/README.md) include the logo, wordmark and Windows icon.
