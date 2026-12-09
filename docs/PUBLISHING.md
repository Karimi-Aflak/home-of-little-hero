# Publishing guide

## Recommended download layout

Upload the signed APK to itch.io as an Android download and attach the same APK to a GitHub Release. Use the README as the repository's welcoming front page, with links to both destinations. Keep binaries out of normal Git commits.

GitHub Releases supports downloadable binaries: https://docs.github.com/en/repositories/releasing-projects-on-github/about-releases

itch.io page design and screenshot guidance: https://itch.io/docs/creators/design

## Live itch.io page

https://lost-sparrow.itch.io/home-of-little-hero

## itch.io settings and assets

- Title: Little Hero Home
- Short description: A cozy parent-guided routine game with custom tasks, photo rewards and real-life responsibilities.
- Project type: Downloadable
- Platform: Android
- Suggested category: Game
- Suggested tags: family-friendly, educational, casual, cozy, singleplayer, 2d
- Language: English publication page; the game itself supports English and Persian.
- Use `ITCH_PAGE.md` for the description and `screenshots/` for real gameplay images.
- Upload the signed APK and the license-notices ZIP. Use the supplied app icon and English logo as branding assets where appropriate.
- Complete the platform's AI-content disclosure accurately: artwork/branding include AI-assisted generation/editing. Do not claim AI-free creation.
- Price is an owner decision; no price or monetization claim has been assumed here.

## GitHub preparation

1. Review the licensing scope and unresolved asset provenance in `THIRD_PARTY_NOTICES.md`.
2. Use the sanitized source ZIP as a clean import if existing Git history has not been audited. A clean archive excludes historical commits; changing `.gitignore` cannot remove secrets already committed in history.
3. Exclude `Library`, `Temp`, `Logs`, `UserSettings`, `Builds`, signing keys, game backups and credentials.
4. Search all history before making an existing repository public. No signing files were returned by the working tree's tracked-file check in this preparation, but historical commits were not certified clean.
5. Publish a tag/release for v1.9.9, upload the APK and license bundle as release assets, then verify the README download links.
6. Compare the uploaded APK's SHA-256 with `SHA256SUMS.txt`.

## Release description

Little Hero Home 1.9.9 introduces a bilingual parent-guided routine game with custom responsibilities, personal reward photos, crop controls, parent approvals and a cozy five-room dollhouse. The signed ARM64 APK includes the Lost Sparrow Studios intro and the updated bed-tidying interaction. Sleeping is not an activity in this version.

Requirements: Android 7.1+, ARM64. Package: `com.littleherohome.game`. Version code: 199. APK signing was verified; physical-device installation testing remains outstanding.

## Publication readiness

The packages are prepared locally; nothing has been uploaded or made public. Before publishing, confirm the music and historical art distribution rights, complete dependency notices, choose the final price and run a physical-device smoke test. The signed APK has not been rebuilt to embed these newly prepared documentation/license files; distribute the notices ZIP alongside it.
