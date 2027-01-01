# MySports for MediaPortal 1.39

## Original project

- Original repository: https://www.team-mediaportal.com/extensions/plugins/news-a-info/mysports
- Original author(s): Edalex
- Licence: GNU General Public License (per the original extension listing).
- This repository is an unofficial MediaPortal 1.39 port maintained by the
  Mediaportal-Plugin-Team. All credit for the original work remains with its authors.

Unofficial MediaPortal 1.39 package of **MySports 1.0.0.0** by Edalex. The plugin
browses sport data from TheSportsDB and imports local sport files.

## Status

| Item | Value |
|---|---|
| Version | 1.0.1.1 (port package) |
| Package | `dist/MySports-1.0.1.1-MP139.mpe1`, 2 payload files, no `%Skin%` entries |
| Platform | x86 and x64, MediaPortal 1.39 |
| Client test | x64 and x86: `MySportsPlugin.dll` file version 1.0.0.0 loads and starts; window 87352 (`Window: MySportsPlugin.MySportsPlugin init`) opens on the maintained skins; live `all_sports.php` returns 2 sports (Soccer, Motorsport) |
| Extension GUID | `c070c5a6-6bd7-4941-83e1-9ae122291a3e` (original) |

## Skins

The package no longer bundles `%Skin%` layouts. The maintained MediaPortal 1.39
skin packages own the MySports layouts and media (`MySports*.xml`,
`Media\MySports` and `Media\BH Sports.jpg`). The 1.0.1.1 package ships only
`%Plugins%\Windows\MySportsPlugin.dll` and `%Base%\extension_settings.xml`.

## Changes

- Package version set to 1.0.0.999; original 1.0.0.0 plugin binary retained and
  patched with Mono.Cecil for the current TheSportsDB endpoint:
  `https://www.thesportsdb.com/api/v1/json/123/` (old key/HTTP endpoint returned
  HTTP 400; the public test key 123 returns the free sport list).
- 1.0.1.0 added per-skin layouts for the selectable 1.39 skins; 1.0.1.1 removes
  all 840 `%Skin%` entries (and the bundled `Skins/` tree) so the skin packages
  own the layouts. The plugin binaries are unchanged.
- No source code for the 1.0.0.0 binary was found; the SVN `Sport` directory
  contains only an earlier draft.

## Known limits

- The free TheSportsDB test key exposes only two sports (Soccer, Motorsport).
  Full league/team data needs a suitable API key.
- Local sport file import and event detail windows were not exercised; the clean
  client test covers package install, plugin load, window render and online sport
  list retrieval on x86 and x64.

## Origin

Repository entry `MySports` 1.0.0.0 (Edalex, attachment link_id=371). See
`NOTICE.md`.

<!-- final-verification-screenshots -->
## Screenshots

Curated fullscreen screenshots from the MediaPortal 1.39 end-to-end verification (MySports, x64, 1920x1080, seeded test data):

| Skin | View | Screenshot |
| --- | --- | --- |
| Apollo | Interaction state | ![MySports - Apollo - Interaction state](docs/screenshots/x64-Apollo-interact-02.png) |
| Apollo | Main window | ![MySports - Apollo - Main window](docs/screenshots/x64-Apollo-main-01.png) |
| Ares | Interaction state | ![MySports - Ares - Interaction state](docs/screenshots/x64-Ares-interact-02.png) |
| Ares | Main window | ![MySports - Ares - Main window](docs/screenshots/x64-Ares-main-01.png) |
