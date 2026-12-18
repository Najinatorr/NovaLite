# Test plan for 1.1.0

Record the Windows build, exact model on the box, USB product ID and result of each step. A test skipped for unavailable hardware stays unverified.

1. Clean install on a second Windows account or PC. Check Start and desktop shortcuts, launch and verify both batteries against the base station.
2. Open Studio → Verbinding → Apparaatcontrole en testrapport. Confirm that no serial number, device path, IP address or pairing code appears.
3. Check app volume and microphone state. Use low volume and restore the original settings. Check the physical mute button separately.
4. While phone music is audible, interrupt and reconnect the USB link if convenient. For a stale 01-00 after a known connection, expect Onbekend. Check the HUD and Studio activity timer. Pause and resume. Expect Verbonden followed by Speelt af if the station sends 04-01 and 04-04. Verify a normal Bluetooth switch-off still shows Uit.
5. If using the optional phone remote, test reconnect after sleep. Do not send screenshots of the QR page.
6. Upgrade from 1.0.1. Check settings, accent color and phone pairing. Check optional sign-in startup on the next normal restart.
7. Test uninstall in a disposable account. Check that shortcuts have gone and preferences remain.
8. Test two matching devices or an unknown variant only when available. Stop if detection is ambiguous. Do not force a USB restart.

## Release gate

Verify the build and archive checksums, review source and asset rights, select a license, and test at least one independent machine before a public stable release. List confirmed USB IDs individually. Log failures separately from untested variants.

## Language checks

- Switch from NL to EN in Options. Check the tray menu, mixer, EQ decimals and Mini-HUD.
- Switch back in Studio while the Mini-HUD page is open. Check that the selected fields keep their order and the accent stays the same.
- Restart in each language and confirm the last selection persists.
- Pair a phone. Check Follow PC, then select the other language on the phone and change the desktop language twice. Verify the phone override survives a reload. Restore Follow PC.
