# Change Log

## [3.21.0](https://github.com/ProjectCeleste/Celeste.Launcher/releases/tag/v3.21.0) (2026-12-15)
- Launcher will now also work with TLS 1.3, and give an error message if the TLS version is insufficient.
- Allow players to play preview builds of the game (more news to follow on this).

## [3.19.0](https://github.com/ProjectCeleste/Celeste.Launcher/releases/tag/v3.19.0) (2026-07-10)
- Enable Limit CPU Cores by default - CWO333

## [3.18.0](https://github.com/ProjectCeleste/Celeste.Launcher/releases/tag/v3.18.0) (2026-05-16)
- Update Donation link in the Launcher by CWO333
- Add msvcp140.dll version check by NCSGeek

## [3.17.1](https://github.com/ProjectCeleste/Celeste.Launcher/releases/tag/v3.17.1) (2026-02-15)
- Fixed Launcher Crashing if Color Picker is used before a Game Scan (thanks CWO333)

## [3.17.0](https://github.com/ProjectCeleste/Celeste.Launcher/releases/tag/v3.17.0) (2026-02-15)
- Add ViewLog button to error messageboxes (thanks NCSGeek)

## [3.16.5](https://github.com/ProjectCeleste/Celeste.Launcher/releases/tag/v3.16.5) (2025-10-29)
- Fixed a bug with Steam converter that caused the launcher to crash (thanks CWO333)

## [3.16.4](https://github.com/ProjectCeleste/Celeste.Launcher/releases/tag/v3.16.4) (2025-10-28)
- Color picker translations (de,es,fr,it,zh)
- Adjust color picker window height if it doesn't fit on screen (thanks CWO333 and Sonicflare)
- Fixed Launcher Updater when converting to Steam (thanks CWO333)

## [3.16.3](https://github.com/ProjectCeleste/Celeste.Launcher/releases/tag/v3.16.3) (2025-10-11)
- Fixed a cosmetic bug with default color on ally/self/foe preview.

## [3.16.2](https://github.com/ProjectCeleste/Celeste.Launcher/releases/tag/v3.16.2) (2025-10-10)
- New feature: Color picker for customizing in-game player colors.

## [3.15.0](https://github.com/ProjectCeleste/Celeste.Launcher/releases/tag/v3.14.0) (2025-08-30)
- Better server connection security (TLS upgrade)

## [3.13.0](https://github.com/ProjectCeleste/Celeste.Launcher/releases/tag/v3.13.0) (2024-10-13)
- Indian game scanner

## [3.12.0](https://github.com/ProjectCeleste/Celeste.Launcher/releases/tag/v3.12.0) (2024-10-13)
- Indian logo in launcher

## [3.11.0](https://github.com/ProjectCeleste/Celeste.Launcher/releases/tag/v3.11.0) (2024-10-06)
- Friend list now displays Indian civs

## [3.10.0](https://github.com/ProjectCeleste/Celeste.Launcher/releases/tag/v3.10.0) (2024-05-31)
- Small French typo fix in Game Scanner messages by @Menshin
- Added missing Launcher localization strings (Limit CPU Cores option) for French language by @Menshin
- Allow settings from LegacyBootstrapper to be overriden by commandline by @KevinW1998
- GitHub actions by @martinmine
- Inno Installer + CI by @KevinW1998

## [3.9.0](https://github.com/ProjectCeleste/Celeste.Launcher/releases/tag/v3.9.0) (2024-03-27)
- New New Game Setting in the Launcher - Limit CPU Cores (thanks @CWO333)
- Updates of third-party dependencies

## [3.8.0](https://github.com/ProjectCeleste/Celeste.Launcher/releases/tag/v3.8.0) (2023-02-28)
- Fixed a crash during account registration if the key input field was left empty
- Enabled registration of accounts with email addresses using +

## [3.7.0](https://github.com/ProjectCeleste/Celeste.Launcher/releases/tag/v3.7.0) (2023-02-28)
- Increase friend list limit
- Updated package dependencies

## [3.5.0](https://github.com/ProjectCeleste/Celeste.Launcher/releases/tag/v3.5.0) (2021-04-19)
- Made game scan prompt text more clear
- Fixed an issue with settings not being saved after enabling diagnostics mode

## [3.4.3](https://github.com/ProjectCeleste/Celeste.Launcher/releases/tag/v3.4.3) (2021-03-11)
- Fixed an additional issue with fingerprint crashing the launcher on some systems

## [3.4.2](https://github.com/ProjectCeleste/Celeste.Launcher/releases/tag/v3.4.2) (2021-03-10)
- Fixed an issue with fingerprint crashing the launcher on some systems

## [3.4.1](https://github.com/ProjectCeleste/Celeste.Launcher/releases/tag/v3.4.1) (2021-02-08)
- Fixed an issue with custom scenario linking not working

## [3.4.0](https://github.com/ProjectCeleste/Celeste.Launcher/releases/tag/v3.4.0) (2021-02-07)
- Launcher will show an error message if you start it in a non-writable location
- Added some error messages for registration that was missing

## [3.3.1](https://github.com/ProjectCeleste/Celeste.Launcher/releases/tag/v3.3.1) (2021-01-14)
 - The launcher will no longer start as administrator, and will ask for admin rights when needed
 - Start game button will be disabled until the game (Spartan.exe) is closed
 - Network security fixes (use system-default settings)
 - Fixed a bug with the password context menu being badly styled

## [3.2.1](https://github.com/ProjectCeleste/Celeste.Launcher/releases/tag/v3.2.1) (2020-11-01)
- Fixed an issue with zip extraction that broke the updater

## [3.2.0](https://github.com/ProjectCeleste/Celeste.Launcher/releases/tag/v3.2.0) (2020-11-01)
- Internationalized server messages
- Fast download option has been removed as it is no longer needed
- Minor fixes

## [v3.1.0](https://github.com/ProjectCeleste/Celeste.Launcher/releases/tag/v3.1.0) (2020-07-30)

**New features:**

- Complete redesign of the user interface in WPF
- A new friend list
- Translated launcher to German, Spanish, French, Italian, Portugese, and Chinese
- Game scanner will show progress status on the taskbar
- Can start the game without using the mouse
- Fast download (optional) available when starting a game scan
- Log files that makes it easier to diagnose problems

**Changed:**
- Fixed CPU and memory leaks in game scanner
- More responsive UI
- The launcher runs on .NET Framework 4.8
- Passwords are stored using Windows Credentials Manager
- Improved UI, and clearer text and dialog messages
- Many small code-cleanups, tweaks, and fixes

## [v2.1.2.0](https://github.com/ProjectCeleste/Celeste_Launcher/tree/v2.1.2.0) (2019-10-08)

[Full Changelog](https://github.com/ProjectCeleste/Celeste_Launcher/compare/v2.1.1.0...v2.1.2.0)

**Bug Fix:**

- Fix delay due to "Quick Scan" when "Play Button" is pressed.

## [v2.1.1.0](https://github.com/ProjectCeleste/Celeste_Launcher/tree/v2.1.1.0) (2019-10-05)

[Full Changelog](https://github.com/ProjectCeleste/Celeste_Launcher/compare/v2.1.0.0...v2.1.1.0)

**Bug Fix:**

- Fix issue with "Quick Scan" not beeing initialized.

## [v2.1.0.0](https://github.com/ProjectCeleste/Celeste_Launcher/tree/v2.1.0.0) (2019-10-05)

[Full Changelog](https://github.com/ProjectCeleste/Celeste_Launcher/compare/v2.0.8.0...v2.1.0.0)

**Celeste Launcher will now require .NETFramework version 4.7 instead of version 4.5!**

**Game Scanner Enhancements:**

- Add "Download Boost" (you need to check the box to enable it before run an scan and enjoy faster game update).
- File check execution speed has been improved (avg. 3x faster).

## [v2.0.8.0](https://github.com/ProjectCeleste/Celeste_Launcher/tree/v2.0.8.0) (2019-05-20)

[Full Changelog](https://github.com/ProjectCeleste/Celeste_Launcher/compare/v2.0.7.0...v2.0.8.0)

- Add support for "NatPunchtrough".
- Remove support for "old beta editor".

## [v2.0.7.0](https://github.com/ProjectCeleste/Celeste_Launcher/tree/v2.0.7.0) (2018-06-23)

[Full Changelog](https://github.com/ProjectCeleste/Celeste_Launcher/compare/v2.0.6.0...v2.0.7.0)

**New Features:**

- "Scenario Manager" : Manage your scenario for offline playing.

**Enhancements:**

- UI Improvement.
- Support for xLive Legacy "removed".

## [v2.0.6.0](https://github.com/ProjectCeleste/Celeste_Launcher/tree/v2.0.6.0) (2018-06-12)

[Full Changelog](https://github.com/ProjectCeleste/Celeste_Launcher/compare/v2.0.5.0...v2.0.6.0)

**Enhancements:**

- Scenario from "Game Editor" can now be easilly acces in "Offline Mode" using folder "/Scenario/CustomScn/".
- Ai script are now available in "Game Editor".

**Bug Fix:**

- Fix issue with "Game Editor install state".
- Fix issue where "Game Editor" use an incorrect "user folder" when started from launcher.

## [v2.0.5.0](https://github.com/ProjectCeleste/Celeste_Launcher/tree/v2.0.5.0) (2018-05-04)

[Full Changelog](https://github.com/ProjectCeleste/Celeste_Launcher/compare/v2.0.4.0...v2.0.5.0)

**New Features:**

- "Offline Mode" : You can now play custom scenario made by the community using "Game Editor".

**Enhancements:**

- Necessary file for "Diagnostic Mode" are now automatically downloaded if missing.
- "Game Editor" can now be launched without an internet connection available.

## [v2.0.4.0](https://github.com/ProjectCeleste/Celeste_Launcher/tree/v2.0.4.0) (2018-03-27)

[Full Changelog](https://github.com/ProjectCeleste/Celeste_Launcher/compare/v2.0.3.2...v2.0.4.0)

**New Features:**

- "Game Editor" : Now you can install and use the "Game Editor" (Tools Menu) to start designing map and maybe see them include in "Celeste Fan Project".
- Windows Firewall Helper : Easily configure in few click the default windows firewall for "Celeste Fan Project Launcher" and the game.

**Enhancements:**

- Windows Features Helper is now disabled on Windows 7 to avoid confusion (not needed).

## [v2.0.3.2](https://github.com/ProjectCeleste/Celeste_Launcher/tree/v2.0.3.2) (2018-02-26)

[Full Changelog](https://github.com/ProjectCeleste/Celeste_Launcher/compare/v2.0.3.1...v2.0.3.2)

**Bug Fix:**

- Fix issue with auto-updater.

## [v2.0.3.1](https://github.com/ProjectCeleste/Celeste_Launcher/tree/v2.0.3.1) (2018-02-20)

[Full Changelog](https://github.com/ProjectCeleste/Celeste_Launcher/compare/v2.0.3.0...v2.0.3.1)

**Enhancements:**

- Add support for "procdump" to help debug game issue.
- Add fallback server for "GameScan".

## [v2.0.3.0](https://github.com/ProjectCeleste/Celeste_Launcher/tree/v2.0.3.0) (2018-02-13)

[Full Changelog](https://github.com/ProjectCeleste/Celeste_Launcher/compare/v2.0.2.0...v2.0.3.0)

**New Features:**

- Friends: You can now add and see your friends activity.

**Bug Fix:**

- Fix issue with change password.

## [v2.0.2.0](https://github.com/ProjectCeleste/Celeste_Launcher/tree/v2.0.2.0) (2018-01-31)

[Full Changelog](https://github.com/ProjectCeleste/Celeste_Launcher/compare/v2.0.1.4...v2.0.2.0)

**Enhancements:**

- "GameScan" will now use as temporary folder an folder who will be create at the same location has the launcher instead of using windows temporary folder.
- "Quick GameScan" who was running before the game start has been improved its now a lot faster than before (and will no more display an UI).
- "GameScan" will no more close if an error occur in order to be able to read the "progress log".
- "Beta Update" in "GameScan" has been removed and replaced by two radio box in order to select the xLive version you want to use.

Note: "Sparta XLive" is now the default xLive version, if you have issue with it use "Legacy XLive" version.

## [v2.0.1.4](https://github.com/ProjectCeleste/Celeste_Launcher/tree/v2.0.1.4) (2018-01-08)

[Full Changelog](https://github.com/ProjectCeleste/Celeste_Launcher/compare/v2.0.1.3...v2.0.1.4)

**New Features:**

- Steam Helper: Allow to easily make "Celeste Fan Project" compatible with "Steam" (can be found in "Tools/Helpers" menu).

Note: Now steam_api.dll will be auto removed if your game installation is not "Steam" compatible.

## [v2.0.1.3](https://github.com/ProjectCeleste/Celeste_Launcher/tree/v2.0.1.3) (2017-12-23)

[Full Changelog](https://github.com/ProjectCeleste/Celeste_Launcher/compare/v2.0.1.2...v2.0.1.3)

**Bug Fix:**

- Fix issue with game scan.

## [v2.0.1.2](https://github.com/ProjectCeleste/Celeste_Launcher/tree/v2.0.1.2) (2017-12-22)

[Full Changelog](https://github.com/ProjectCeleste/Celeste_Launcher/compare/v2.0.1.1...v2.0.1.2)

**Bug Fix:**

- Various minor fix.

## [v2.0.1.1](https://github.com/ProjectCeleste/Celeste_Launcher/tree/v2.0.1.1) (2017-11-24)

[Full Changelog](https://github.com/ProjectCeleste/Celeste_Launcher/compare/v2.0.1.0...v2.0.1.1)

**Bug Fix:**

- Fix login issue with new server update.

## [v2.0.1.0](https://github.com/ProjectCeleste/Celeste_Launcher/tree/v2.0.1.0) (2017-11-21)

[Full Changelog](https://github.com/ProjectCeleste/Celeste_Launcher/compare/v2.0.0.1...v2.0.1.0)

**New Features:**

- Windows Features Helper: Enable and install in one click "Direct Play" and ".Net 3.5" on Windows 8 and more (can be found in "Tools" menu).

**Bug Fix:**

- Fix issue with "change password".
- Fix issue where login and register button can be disabled when application start.

**Enhancements:**

- Launcher and "Game File" update can now be ignored (not recommended, and you can maybe not connect if its an forced update).

## [v2.0.0.1](https://github.com/ProjectCeleste/Celeste_Launcher/tree/v2.0.0.1) (2017-11-16)

[Full Changelog](https://github.com/ProjectCeleste/Celeste_Launcher/compare/v2.0.0.0...v2.0.0.1)

**Bug Fix:**

- Beta update setting will now be remembered.
- Fix issue with registration.
- Fix issue with auto-updater.


## [v2.0.0.0](https://github.com/ProjectCeleste/Celeste_Launcher/tree/v2.0.0.0) (2017-11-14)

[Full Changelog](https://github.com/ProjectCeleste/Celeste_Launcher/compare/v1.x.x.x...v2.0.0.0)

**New Features:**

- News Block: See latest news about Celeste directly from the launcher (WIP).
- Game Scanner: Allow to easily install/update/repair game files (An quick scan will be run each time you launch the game using the launcher).
- Updater: The launcher will now auto-update on start if a new version is available.

Note: Game update and launcher update will now be separate with thoose last two new features available to handle them.

**Enhancements:**

- Common: UI Redesigned.
- Login: Add Auto-Login option.
- MP Settings: Add an option to set manually an IP ("Connection Type = Other").
- MP Settings: Improve option "LAN Only".
- ...

