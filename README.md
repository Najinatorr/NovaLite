![Nova Lite - Your headset. Your mix.](docs/banner.png)
# Nova Lite

![Release](https://img.shields.io/github/v/release/Najinatorr/NovaLite)
![Downloads](https://img.shields.io/github/downloads/Najinatorr/NovaLite/total)
![Platform](https://img.shields.io/badge/Platform-Windows-blue)
![License](https://img.shields.io/github/license/Najinatorr/NovaLite)
![Stars](https://img.shields.io/github/stars/Najinatorr/NovaLite)
![Languages](https://img.shields.io/badge/Languages-English%20%7C%20Dutch-purple)

[![Download](https://img.shields.io/badge/Download_Nova_Lite-Windows-00A98F?style=for-the-badge)](https://github.com/Najinatorr/NovaLite/releases/download/v1.1.0/NovaLite-1.1.0-Setup.zip)
[![Release Notes](https://img.shields.io/badge/Release_Notes-1.1.0-5865F2?style=for-the-badge)](https://github.com/Najinatorr/NovaLite/releases/tag/v1.1.0)

**Windows · 1.1.0 test build · English and Dutch**

An independent desktop utility for the SteelSeries Arctis Nova Pro Wireless. Check both batteries, change headset settings, adjust each app's volume, or use a compact HUD while playing. An optional phone controller works over the local network.

[Installeren en testen in het Nederlands](docs/START-NL.md) · [Test checklist](docs/TESTING.md) · [Security](SECURITY.md)

![Nova Lite showing the mixer, headset controls and equalizer with simulated values](docs/dashboard.png)

## Language

Choose **Options → Language → EN** or **Opties → Taal → NL**. You can also click **English** or **Nederlands** at the top of Studio. Changes take effect immediately and persist across restarts. On a new installation, Nova Lite starts in Dutch on a Dutch Windows system and in English otherwise. Existing Dutch settings are preserved.

The phone controller follows the desktop language by default. Choose **NL** or **EN** on your phone to override it, or **Follow PC / Volg pc** to sync again.

![Language selection in Nova Lite settings](docs/language.png)

## Check your base station first

| Hardware | What to expect |
| --- | --- |
| USB 1038:12E0, interface 04, collection 01 | Target hardware. Tested on one setup. Independent testing is welcome. |
| Other product IDs or firmware | Unverified. Unknown USB interfaces are excluded from headset commands. |
| Multiple matching stations | Disconnect all but one before using headset controls. |
| Bluetooth alone | Headset settings require the USB base station. |

The Windows mixer also needs recognizable, active Nova audio endpoints. Localized or renamed endpoints may differ. The app does not require the phone controller, automatic startup or USB restart permission.

## Install a test build

1. Use a Windows PC with .NET Framework 4.8 and one base station connected by USB. Close the previous version from the system tray.
2. Extract the setup archive. Review the included instructions. The MSI is unsigned. Only install a build whose source you trust.
3. Run **NovaLite-1.1.0.msi** for your Windows account. Open Nova Lite from Start.
4. Open **Studio → Connection → Device check and test report**. If your device is missing, report its model and USB IDs before trying any changes.

Settings apply to the headset as you edit them. Note the original value first. Base station OLED controls are experimental. After a USB interruption, **Unknown / Onbekend** means Bluetooth status is uncertain. Pause and resume phone audio to trigger a fresh status report.

## Build and test

Use Windows PowerShell or PowerShell 7 with the .NET Framework compiler, Python 3.12 and Pillow. Use a separate Windows test account or VM. Close Nova Lite first and leave loopback port 8443 free. Tests create temporary settings, exercise Windows UI and audio discovery and use simulated USB responses. They do not prove compatibility with real hardware.

~~~powershell
python -m pip install -r requirements-build.txt
.\Build.ps1
~~~

The script builds the app, runs checks and creates and verifies a per-user MSI. The packaging script uses Python 3.12's msilib. Build outputs belong in release assets, outside source control.

## Feedback

Run the [test checklist](docs/TESTING.md) and report the first failing step. Never paste pairing codes, QR images, certificates, logs or full device paths. Review the diagnostic text before sharing it.

## Credits and scope

Unofficial community project. No affiliation with or endorsement by SteelSeries. Device names identify the compatible hardware. See the [protocol reference](https://github.com/TimP4w/HaloDaemon-plugins/blob/main/steelseries_arctis/docs/protocol.md) and the [installation guide](Leesmij.txt).

## License

Nova Lite is free and open-source software licensed under the
[GNU General Public License v3.0](LICENSE).

Contributions, suggestions and bug reports are welcome.

## Support the project

If you find Nova Lite useful, consider giving this repository
a ⭐ on GitHub.

Your feedback helps improve Nova Lite for everyone.

