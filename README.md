# MySports for MediaPortal 1.39

Unofficial MediaPortal 1.39 package of **MySports 1.0.0.0** by Edalex. The plugin
browses sport data from TheSportsDB and imports local sport files.

## Status

| Item | Value |
|---|---|
| Version | 1.0.0.999 (port package) |
| Package | `MySports-1.0.0.999-MP139.mpe1`, 812,465 bytes, 97 entries |
| Platform | x86 and x64, MediaPortal 1.39 |
| Client test | x64 and x86: `MySportsPlugin.dll` file version 1.0.0.0 loads and starts; window 87352 (`Window: MySportsPlugin.MySportsPlugin init`) renders under Titan; live `all_sports.php` returns 2 sports (Soccer, Motorsport) displayed in the window; 0 log errors |
| Extension GUID | `c070c5a6-6bd7-4941-83e1-9ae122291a3e` (original) |

## Changes

- Package version set to 1.0.0.999; original 1.0.0.0 plugin binary retained and
  patched with Mono.Cecil for the current TheSportsDB endpoint:
  `https://www.thesportsdb.com/api/v1/json/123/` (old key/HTTP endpoint returned
  HTTP 400; the public test key 123 returns the free sport list).
- Added the Titan skin group (window XML and media copied from the bundled
  DefaultWideHD skin); DefaultWide and DefaultWideHD remain included.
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
