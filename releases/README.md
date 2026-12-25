# Botobia updates (GitHub only)

Botobia is distributed through GitHub Releases only — no Google Play.

## For players / testers

1. Download the latest APK from this repo's **Releases** page.
2. Install it over the previous version (same package + signing key keeps your save).
3. In game, tap **Check Updates**: the game reads `update-manifest.json`,
   downloads only changed content packs when possible, verifies SHA-256,
   and falls back to the full APK link for code updates.

Manifest URL used by the in-game updater:
`https://raw.githubusercontent.com/iNeonyne/NeoCube/main/releases/update-manifest.json`

## For releasing

1. Build and verify the APK (package, signing, size, SHA-256).
2. Create a GitHub Release tagged `vX.Y.Z` and attach the APK + any content-pack zips.
3. Update `update-manifest.json`: version, versionCode, APK URL, sizeBytes,
   sha256, notes, and contentPacks entries (name, version, url, sizeBytes, sha256).
4. Commit the manifest to `main`. Testers tap Check Updates in game.

Never commit tokens, licence files, build logs, `Library/`, or Asset Store files.
