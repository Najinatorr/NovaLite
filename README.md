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

**English** · [Nederlands](README-NL.md) · [Report a problem](https://github.com/Najinatorr/NovaLite/issues/new/choose)

Nova Lite gives you a Windows mixer, headset controls and battery readings for the **SteelSeries Arctis Nova Pro Wireless**. Keep the Mini-HUD in the corner of your game, adjust Discord without changing the game volume, or use your phone as a second screen.

**First public test build · Windows · .NET Framework 4.8**  
Tested with one USB base station identified as `1038:12E0`. Check [compatibility](#compatibility) before installing. The installer is unsigned.

![Nova Lite dashboard with the headset and spare batteries, EQ and individual app volumes](docs/dashboard.png)

[Features](#features) · [Gallery](#gallery) · [Install](#install) · [Phone control](#phone-control) · [Shortcuts](#shortcuts) · [Performance](#performance) · [FAQ](#faq) · [Roadmap](#roadmap) · [Contribute](#contribute)

## Features

| What you want to do | Where to go |
| --- | --- |
| Check whether the spare battery is ready | The dashboard shows both batteries. **Studio → Activity** tracks discharge and Bluetooth playback. |
| Change how the headset sounds | Open **2.4 GHz** for noise control, transparency, sidetone, mic volume, mic LED and EQ. |
| Turn down one loud app | Drag its mixer slider. Click its icon to mute it. |
| Hear teammates over a game | **Studio → ChatMix** adjusts the balance between game and chat apps. |
| Listen to music from your phone | **Bluetooth → Phone mix** lowers PC audio while keeping Discord at its original level. Try 50% before enabling automatic mode. |
| Check what your microphone picks up | Open **Studio → Mic test** for a live meter or a 5- or 10-second recording. Leaving the page discards the recording. |
| Start in a smaller window | Choose a view and delay under **Studio → Startup**, then enable startup with Windows. |
| Adjust the base station | Try the shutdown timer or experimental OLED settings. Check the physical display after sending a change. |

## Gallery

| Compact mixer | Mini-HUD settings in Studio |
| :---: | :---: |
| ![HUD showing per-app volumes and ChatMix](docs/hud.png) | ![Mini-HUD size, opacity, layout and color settings](docs/studio.png) |

![Horizontal Mini-HUD with battery, microphone, Bluetooth and volume](docs/mini-hud.png)

These previews use simulated values. The Mini-HUD example is in Dutch.

## Compatibility

| Setup | Support in 1.1.0 |
| --- | --- |
| Arctis Nova Pro Wireless, USB `1038:12E0`, interface `04`, collection `01` | Target configuration. Tested on one setup. |
| Other USB IDs, revisions or firmware | Unverified. Nova Lite skips unrecognized control interfaces. |
| Multiple matching base stations | USB control stops until only one remains connected. |
| Bluetooth only | Headset settings require the USB base station connected to the PC. |

**Check your model** under **Studio → Connection → Device check and test report**. If it differs, [report your hardware](https://github.com/Najinatorr/NovaLite/issues/new?template=compatibility.yml). A working setup is useful feedback too.

## Install

1. Connect one base station to the PC by USB and select the correct input on the station. Exit any running Nova Lite instance from the system tray.
2. [Download NovaLite-1.1.0-Setup.zip](https://github.com/Najinatorr/NovaLite/releases/download/v1.1.0/NovaLite-1.1.0-Setup.zip). The **Source code** archives are for developers.
3. Extract the ZIP. Check the package origin and read **Leesmij.txt**. Run **NovaLite-1.1.0.msi** to install for your Windows account.
4. Open **Nova Lite** from Start. Click the intro to skip it.

<details>
<summary>Verify the download in PowerShell</summary>

Open PowerShell in the folder containing the ZIP and run

~~~powershell
Get-FileHash .\NovaLite-1.1.0-Setup.zip -Algorithm SHA256
~~~

Expected SHA-256 for the **ZIP** is `98059e4c41925a15e39872acad4b07b8df1be46fb4c6e9e2b515bdab1c62c818`. The included **SHA256.txt** covers the extracted MSI. Stop if the values do not match.

</details>

### First run

Select **Options → Language → EN** or click **English** in Studio. The selection persists. Choose the Nova as your Windows playback device, play audio quietly and test one mixer slider. Note your original headset settings before editing them. Changes can take effect immediately.

<details>
<summary>Show language settings</summary>

![Language buttons under Options](docs/language.png)

</details>

## Phone control

The optional web controller works over your home network. **The phone controls the PC over Wi-Fi.** Bluetooth carries phone audio to the headset separately.

1. Connect the phone and PC to the same trusted private network. Open **Studio → Phone** and choose the PC’s local address.
2. Start the remote and scan the QR code. Verify the certificate fingerprint against Studio before pairing. Stop if it differs or you cannot verify it.
3. Connect and open **Mixer**, **Headset** or **EQ**. Choose **Follow PC**, **NL** or **EN**. Remember only a phone you control.
4. On iPhone, use Safari’s **Share → Add to Home Screen**. The Home Screen app may ask for the pairing code again.

There is no fixed session timer. Leave Nova Lite running on the PC. If your PC address changes, you may need to renew the certificate, pairing and Home Screen shortcut. See the [iPhone certificate guide in Dutch](Leesmij.txt) before installing a profile. The root and server certificates have different fingerprints.

### Privacy and access

Remote control starts disabled on a fresh profile. When enabled it listens on the selected private address over HTTPS on port `8443`. Never forward that port to the internet. Keep QR codes, pairing codes and private files out of screenshots.

Closing Nova Lite stops the service but preserves pairing. To revoke access for **all** phones, use the stop-and-revoke action in **Studio → Phone**. Read the [security policy](SECURITY.md) before sharing diagnostics.

## Shortcuts

| Action | Result |
| --- | --- |
| Ctrl + Alt + M, if enabled in Options | Toggle the Windows mic. The headset’s physical mute is independent. |
| Hold F8, if enabled in ChatMix | Temporarily reduce PC app levels to 20%. Release to restore levels that were not manually changed. Other apps can still receive F8. |
| Single-click / double-click the Mini-HUD | Open the HUD / return to the dashboard. |
| Right-click the Mini-HUD | Open quick actions. |
| Enter / Esc in the color picker | Apply / cancel the new accent. |

**Customize the Mini-HUD** in **Studio → Mini-HUD**. Pick up to four fields in order, for example `Battery,Spare,Mic,Volume`. You can also choose BT or Time. Adjust the size, opacity, orientation, hover expansion and accent. Reopen the Mini-HUD to see changes.

## Performance

One measurement on the original test PC with **Studio → Performance** open showed **0.139% average CPU** across the whole PC and **73.6 MiB average physical memory** for Nova Lite. This is a sample from version 1.0.1. It is not a benchmark for 1.1.0.

To compare on your PC, start a new measurement and keep the page visible. It samples once a second. Use the same duration and audio workload for each run.

## FAQ

<details>
<summary>Why does Bluetooth say Unknown while music is playing?</summary>

The base station can repeat an old status after a USB interruption. Pause and resume music on the phone to trigger a fresh reading. The app cannot force a firmware refresh.

</details>

<details>
<summary>Why are the headset or mixer controls missing?</summary>

Check the active USB input and the device report. For the mixer, play audio through the Nova and refresh the app list. Renamed or ambiguous Windows audio devices can prevent detection.

</details>

<details>
<summary>Why is the battery estimate still learning?</summary>

Nova Lite learns from complete 12.5% discharge steps. Charging, a battery swap or loss of the USB connection can interrupt a measurement. The first estimate is approximate.

</details>

<details>
<summary>Can I use SteelSeries GG alongside Nova Lite?</summary>

Both can be running. If a setting changes unexpectedly, close the other controller temporarily and repeat one change. Test ChatMix, Phone mix and F8 separately to isolate volume changes.

</details>

<details>
<summary>How do I update or uninstall?</summary>

Updates are manual. Exit from the tray, download the [latest installer](https://github.com/Najinatorr/NovaLite/releases/latest) and run it. Before uninstalling, revoke phone access and remove any Nova certificate profile from your phone. Uninstall through Windows Installed apps. Your settings remain in `%LOCALAPPDATA%\NovaLite`.

</details>

## Roadmap

Ideas for testing and development, with no scheduled release dates.

- [x] Dutch and English UI, Mini-HUD and local phone control
- [ ] Test additional base stations and firmware with volunteers
- [ ] Improve first-run setup and Bluetooth recovery
- [ ] Add an optional check for new GitHub releases
- [ ] Review remote access and session handling before wider rollout

## Contribute

[Report a bug](https://github.com/Najinatorr/NovaLite/issues/new?template=bug_report.md) · [Suggest a feature](https://github.com/Najinatorr/NovaLite/issues/new?template=feature_request.md) · [Run the test checklist](docs/TESTING.md)

English and Dutch reports are welcome. Include the app version, Windows version, model, steps and expected result. Remove personal data and full device paths. For sensitive findings, follow [SECURITY.md](SECURITY.md).

### Build from source

Use a separate Windows test account or VM with PowerShell, the .NET Framework compiler and Python 3.12. Close Nova Lite and keep loopback port 8443 available. From the repository root run

~~~powershell
python -m pip install -r requirements-build.txt
.\Build.ps1
~~~

The script builds the app, runs tests with simulated USB responses and verifies the MSI. Hardware testing is still needed. See the [changelog](CHANGELOG.md) for version history.

## License and credits

Nova Lite is licensed under the [GNU General Public License v3.0](LICENSE). This independent community project is not affiliated with or endorsed by SteelSeries. Device names identify the hardware. [USB protocol reference](https://github.com/TimP4w/HaloDaemon-plugins/blob/main/steelseries_arctis/docs/protocol.md).

If Nova Lite helps you, star the repository or tell us which headset setup worked for you.
