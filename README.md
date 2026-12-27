# Tidebar Motion for RiptOPL

A PS3-style crossbar for the PS2: a theme with its own icons and backgrounds, plus a modified copy of [RiptOPL](https://github.com/NathanNeurotic/RiptOPL) that animates it.

![Tidebar Motion](preview/preview.png)

[Preview video](preview/Tidebar-Motion-preview.mp4). The preview was made on a PC with invented game names.

> **This is a modified, unofficial build of RiptOPL.** Please don't report problems with it to the RiptOPL project.

## What it does

- The selected game stays in one place while the list glides past it.
- Games, Apps, Favorites and the other pages slide sideways.
- The selected item grows, turns white and has a soft, pulsing glow.
- Each game shows its own disc art if you have it, or a plain disc if not.
- Exiting a game comes back to this RiptOPL instead of the PS2 browser.

## What's in here

| Folder | Contents |
|---|---|
| `APPS/` | `RIPTOPL-CROSSBAR.ELF`, the modified RiptOPL (RetroAchievements edition, unpacked) |
| `THM/` | `thm_TidebarMotion`, the theme |
| `source/` | `crossbar.patch`, every change made to RiptOPL |
| `licenses/` | RiptOPL's license and credits |

The theme needs this build to move. In the normal RiptOPL it shows as a plain list.

## Install

Keep your normal RiptOPL. This one runs beside it.

1. Copy `THM/thm_TidebarMotion` into the `THM` folder on the PS2's games drive (beside `DVD` and `CD`), or into `THM` on a USB drive.
2. Put `APPS/RIPTOPL-CROSSBAR.ELF` on the console:
   - **To try it:** copy it to a USB drive and start it from wLaunchELF.
   - **To keep it (PSBBN installer):** put it in the `APPS` folder on your PC and run **Install Games and Apps > Add Additional Games and Apps**.
3. In this RiptOPL, choose **Settings > Theme & Artwork > Theme > Theme > TidebarMotion** and save.

Don't use **Check for Updates** in this build. It installs the official RiptOPL over it.

## Exiting a game

Leave **Settings > System > General > IGR Path** blank to come back to this RiptOPL. Type `Browser` there if you want the PS2 browser.

- **PS2 games:** hold L1+L2+R1+R2 and press Start+Select. If the in-game menu opens, choose **Exit Game**.
- **PS1 games:** open Ember's menu and choose **Exit Game**. This build adds `exit path` to Ember's `settings.txt` unless you have set one.

You still land in the PS2 browser when:

- this RiptOPL was started from USB (PS2 games)
- the game was started from the console's main menu
- RetroAchievements is on for that game, because there isn't enough memory left
- the game uses the Neutrino core, or has Mode 6 (Disable IGR) on

## Going back

Start your normal RiptOPL. Both share one settings file, so pick another theme there if you like.

## Status

Reported working on a real PS2. RiptOPL's test suite passes with these changes. It is based on RiptOPL's development code from December 27, 2026, not on a stable release.

## Building it yourself

Apply the patch to RiptOPL commit `4c54b58c`, then build with RiptOPL's own tools:

```sh
git clone https://github.com/NathanNeurotic/RiptOPL.git
cd RiptOPL
git checkout 4c54b58c
git apply /path/to/source/crossbar.patch
python3 tools/build_edition.py ra --configuration standard --toolchain gcc
```

The result is `build/editions/ra-gcc/bin/riptopl.elf`. RiptOPL's documentation covers installing the PS2 build kit.

SHA-256 of the included ELF:

```
abcd996171438c77a5a5d72a0cc0359c21a143fb634d62eea6414d67f892552c
```

## License

RiptOPL is by NathanNeurotic and its contributors, under the Academic Free License 3.0. The modified build and the patch are under the same license. See `LICENSE` and `licenses/CREDITS`.
