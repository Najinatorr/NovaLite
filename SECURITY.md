# Security and privacy

Phone access is optional and disabled by default on a fresh profile. Enabling it listens on a selected private IPv4 address on port 8443 while Nova runs. Authorized clients can change the mixer, microphone and headset settings. Keep the port private. Use only a trusted home network. Never forward the port to the internet.

Keep pairing codes and QR images private. Revoke them via Studio → Telefoon → Bediening stoppen en toegang intrekken. Closing the desktop app alone preserves the pairing. Local settings, protected credentials and diagnostic logs are stored in %LOCALAPPDATA%\NovaLite.

Installing a root certificate is a trust decision. Only use the public certificate generated on your own PC after verifying the full SHA-256 fingerprint. Never use a profile from another tester. Remove the profile when you stop using the feature.

The device report lists SteelSeries model IDs and status information. Review it before sharing. Do not attach raw logs, settings, private keys or screenshots containing credentials.

For sensitive findings use private vulnerability reporting if enabled on the repository. If unavailable, request a private contact channel without posting details. Do not publish credentials or personal data in issues.
