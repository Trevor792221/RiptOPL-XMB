# Tidebar Motion for RiptOPL

> **This is the test branch.** The new features below were tested in the PCSX2 emulator, not yet fully on a real PS2. The tested version is on the [main branch](https://github.com/Trevor792221/RiptOPL-XMB/tree/main).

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

New on this branch:

- [The USB page](#usb-drives) appears when a drive is plugged in and goes away when it is removed.
- [The Disc page](#the-disc-page) does the same for a PS2 disc and shows the game's title.
- [Store on Internal Drive](#store-games-and-apps-on-the-internal-drive) copies a game or app from USB, a CD, a DVD or a PSxMemCard's SD card.
- 12,814 disc titles are included, and a [Windows tool](#covers) fetches the covers.

![Storing a disc](preview/disc-page.png)

The pictures are from the emulator, with a made-up test disc and covers.

## What's in here

| Folder | Contents |
|---|---|
| `download/` | The ready-made USB zip, with everything needed to install |
| `APPS/` | `APP_RIPTOPLCROSSBAR`, the modified RiptOPL (RetroAchievements edition, unpacked) |
| `THM/` | `thm_TidebarMotion`, the theme |
| `Covers/` | The Windows tool that fetches covers |
| `source/` | `crossbar.patch`, every change made to RiptOPL, and `make_titles.py`, which made the title list |
| `licenses/` | Licenses and credits for RiptOPL and the title list |

The theme needs this build to move. In the normal RiptOPL it shows as a plain list.

## Download

**[Download the test version of RiptOPL-Crossbar-USB.zip](https://github.com/Trevor792221/RiptOPL-XMB/raw/test/download/RiptOPL-Crossbar-USB.zip)**

The folders inside are laid out for a USB drive, so there is nothing to rearrange.

## Install

Keep your normal RiptOPL. This one runs beside it.

1. Extract the zip and drag `APPS` and `THM` to the top level of a FAT32 or exFAT USB drive. If the drive already has those folders, let them merge.
2. **Try it from USB.** On the PS2, start wLaunchELF and run `APPS/APP_RIPTOPLCROSSBAR/RIPTOPL-CROSSBAR.ELF` from the USB drive.
3. **Copy it to the internal drive** by following [Copy from USB to the internal drive](#copy-from-usb-to-the-internal-drive).
4. In this RiptOPL, choose **Settings > Theme & Artwork > Theme > Theme > TidebarMotion** and save.

Updating from v1.0? Copy both `APPS` and `THM` again. The title list and the Disc page's picture are in them.

Don't use **Check for Updates** in this build. It installs the official RiptOPL over it.

## Copy from USB to the internal drive

For PSBBN and HOSDMenu setups. These steps use **wLaunchELF R3Z**, which comes with the PSBBN installer. Most other versions of wLaunchELF can't open the internal drive's exFAT partition.

Do this from wLaunchELF, not while RiptOPL is running.

1. Plug in the USB drive and start **wLaunchELF** from the PS2's main menu or RiptOPL's Apps page. You can also hold **Start** on a wired controller while turning the PS2 on.
2. Open **FileBrowser**.
3. **Copy the app.** Open `usb:/` > `APPS`. Highlight `APP_RIPTOPLCROSSBAR` without opening it, press **R1** and choose **Copy**.
4. **Paste it.** Press **Triangle** until you are back at the list of devices. Open `ata0:/` (**HDD 1 (exFAT)**) > `APPS`, press **R1** and choose **Paste**. Wait for it to finish.
5. **Copy the theme.** Go back to `usb:/` > `THM`, highlight `thm_TidebarMotion`, press **R1** and choose **Copy**.
6. **Paste it.** Go to `ata0:/` > `THM`, press **R1** and choose **Paste**. If there is no `THM` folder, press **R1** in `ata0:/`, choose **New Dir** and name it `THM`.
7. Turn the PS2 off, remove the USB drive and turn it back on.

The internal drive should now have:

```
ata0:/APPS/APP_RIPTOPLCROSSBAR/RIPTOPL-CROSSBAR.ELF
ata0:/APPS/APP_RIPTOPLCROSSBAR/title.cfg
ata0:/APPS/APP_RIPTOPLCROSSBAR/titles.txt
ata0:/THM/thm_TidebarMotion/conf_theme.cfg   (and its pictures)
```

Good to know:

- Keep the folder names. The [direct boot setting](#boot-straight-to-this-riptopl) relies on them.
- When updating, wLaunchELF asks whether to overwrite the folder. Choose yes.
- Use `ata0:/`, not `hdd0:/`. `hdd0:/` holds the PS2's system partitions, so don't change anything there.
- The confirm button is X or Circle, depending on your settings. The bottom of the screen shows which.

**If you use the PSBBN installer,** also put the `APP_RIPTOPLCROSSBAR` folder in the `APPS` folder on your PC. When the installer synchronizes games and apps, it deletes any app from the PS2 that isn't on the PC.

## USB drives

The USB page needs **Settings > Devices > BDM Devices Start Mode = Auto** and **USB = On**. This build turns USB on once. If you turn it off, it stays off.

## The Disc page

Put in a PS2 disc and a Disc page shows up after the drives. Open the tray and it goes away.

- **Cross** starts the disc.
- **Triangle** stores it on the internal drive or starts it with Neutrino.

The title comes from `titles.txt` in the app's folder. A game you have already stored shows the name you gave it. PS1 discs, films and music have no page.

## Store games and apps on the internal drive

**Try it with one game first.** Turn on **Write Operations** in Settings. The internal drive must be the exFAT one, with its page showing in RiptOPL.

- **From USB or a PSxMemCard's SD card:** highlight the game or app on its own page, press **Triangle** and choose **Store on Internal Drive**.
- **From a PS2 CD or DVD:** wait for the Disc page, press **Triangle** and choose **Store on Internal Drive**. The title is filled in, so press **Start** to accept it or change it first. A disc that isn't in the list gets its ID instead.

A bar shows the progress, and Circle stops it (Cross, if Circle is your confirm button). The original stays, nothing on the internal drive is replaced, and a stopped or failed copy is removed. Covers come along. Game settings and virtual memory cards don't.

**If you use the PSBBN installer,** stored games show up in RiptOPL but not in PSBBN's own menu. The installer's Synchronize removes games that aren't on the PC.

## Covers

The covers belong to the games' publishers, so they are not in this repository. `Get covers.bat` fetches them on a Windows PC from [xlenore/ps2-covers](https://github.com/xlenore/ps2-covers). It has not been tested on Windows yet.

1. Extract the whole zip, open `Covers` and double-click **Get covers.bat**. If Windows warns about it, choose **More info > Run anyway**.
2. Choose your region. North America is about 1,900 covers and a 350 MB download. You can stop at any time, and the next run continues.
3. The tool makes an `ART` folder with one file, `art.tar`. Copy the folder to the internal drive the way you copied `APPS` and `THM`, and merge it.
4. In RiptOPL, turn on **Settings > Theme & Artwork > Artwork > Cover Art .tar Archive** and save. The first start after that takes a little longer.

Not every game has a cover. Separate covers in `ART` still work for games that aren't in the file.

## Boot straight to this RiptOPL

For PSBBN installer setups, including HOSDMenu only. This RiptOPL must be on the internal drive, not USB. You change the setting on the PS2 with R3CONFIGURATOR, which comes with the PSBBN installer.

1. Open **R3CONFIGURATOR** from the PS2's main menu or RiptOPL's Apps page.
2. Choose **OSDMenu MBR**. If it asks for a file, pick **OSDMBR.CNF** on the hard drive.
3. Go to **Autoboot and launch keys > Boot auto > Paths**.
4. Edit the existing entry (`$HOSDSYS`, or `$PSBBN` on a full PSBBN install) and pick **exFAT-formatted HDD 1 > APPS > APP_RIPTOPLCROSSBAR > RIPTOPL-CROSSBAR.ELF**. Replace the old entry instead of adding a second one, because only the first gets tried. If **Boot auto** has any arguments, remove them.
5. Set **Boot CROSS** to **Browser 2.0 / HOSDMenu**, so you can still reach the normal menu.
6. Press **Start** to save, then restart the PS2.

The saved line looks like this:

```
boot_auto = ata0:/APPS/APP_RIPTOPLCROSSBAR/RIPTOPL-CROSSBAR.ELF
```

**Getting back to the normal menu**

- Hold X while turning the PS2 on. Use a wired PS2 controller, since a Bluetooth controller may not connect in time.
- If the ELF is missing, the PS2 opens its normal menu by itself.
- If RiptOPL freezes at startup, hold Select at power-on to open R3CONFIGURATOR and change **Boot auto** back.

Adding games with the PSBBN installer keeps this setting. Keep `APP_RIPTOPLCROSSBAR` in the PC's `APPS` folder too, or synchronizing removes the app. Reinstalling HOSDMenu resets it.

### Turn off the startup sound

In RiptOPL, turn off **Settings > Sound > Boot Sound** and save. The normal RiptOPL shares this setting.

## Exiting a game

Leave **Settings > System > General > IGR Path** blank to come back to this RiptOPL. Type `Browser` there if you want the PS2 browser.

- **PS2 games:** hold L1+L2+R1+R2 and press Start+Select. If the in-game menu opens, choose **Exit Game**.
- **PS1 games:** open Ember's menu and choose **Exit Game**. This build adds `exit path` to Ember's `settings.txt` unless you have set one.

**On BlueRetro, use the [PS button](#ps-button-blueretro) instead of holding the combo by hand.** By default, L2+R2+Start+Select is also a BlueRetro shortcut that switches the adapter to flightstick mode when you let go. Press those four again to switch back.

You still land in the PS2 browser when:

- this RiptOPL was started from USB (PS2 games)
- the game was started from the console's main menu
- RetroAchievements is on for that game, because there isn't enough memory left
- the game uses the Neutrino core, or has Mode 6 (Disable IGR) on

## PS button (BlueRetro)

With a [BlueRetro](https://github.com/darthcloud/BlueRetro) adapter, the PS button on a PS5 controller can open the in-game menu, like on a PS3. BlueRetro makes one button press the whole menu combo: L1+L2+R1+R2+Start+Select.

### 1. Turn on the in-game menu

In RiptOPL, turn on **Settings > PS2 Games > In-game reset > In-Game Menu (Beta)** and save. With it off, the PS button exits the game right away.

### 2. Map the button

You need Chrome or Edge on a computer with Bluetooth, or Chrome on an Android phone. iPhones and iPads don't work.

1. Turn the PS2 on and turn the controller **off** (hold PS for about 10 seconds). BlueRetro can't be found while a controller is connected.
2. Open [blueretro.io/advance.html](https://blueretro.io/advance.html), click **Connect BlueRetro**, select it in the list and click **Pair**.
3. Under **Mapping Config**, choose the first Bluetooth device. Set **Src label** to **PS4 / PS5** and **Dst label** to **PSX / PS2**.
4. Find the row with **PS** under Src and change its Dest from **Analog** to **L1**. If it stays on Analog, the button also switches analog mode on and off.
5. Click **+** five times and fill in the new rows. Give them the same **Dest ID** as the first PS row and leave the other values alone.

   | Src | Dest |
   |---|---|
   | PS | L1 (the row you changed) |
   | PS | L2 |
   | PS | R1 |
   | PS | R2 |
   | PS | Start |
   | PS | Select |

6. Click **Save** under the mappings and turn the controller back on. The change works right away.

For another controller, choose its type under **Src label** and use its Home button in place of PS.

### What it does

| Where | PS button |
|---|---|
| PS2 game (OPL core) | Opens the in-game menu |
| PS1 game (Ember) | Opens Ember's menu |
| RiptOPL's game list | Opens RiptOPL's main menu |
| Neutrino games | No menu |

### Why it sometimes has to be held

Hold the button until the menu appears, and don't press anything else. RiptOPL can only pause a PS2 game safely when the game isn't sending graphics to the screen. It checks once per frame, so a quick tap works if the game is idle at that moment. In a busy scene it keeps trying for up to about 2 seconds, but only while the button is held. If you let go first, the press is dropped.

The button also does nothing while a game isn't reading the controller, such as on some loading screens and early logos.

### If it won't connect

- Close every other BlueRetro tab. Only one can be connected at a time.
- Remove BlueRetro from **Settings > Bluetooth & devices** in Windows, and from `chrome://settings/content/bluetoothDevices` in Chrome.
- Turn the PS2 off for 10 seconds, turn it back on and try again. If that fails, restart the computer or use an Android phone.

## Going back

Start your normal RiptOPL. Both share one settings file, so pick another theme there if you like.

## Status

**New on this branch:** the USB page, the Disc page, storing, the titles and reading covers from `art.tar` were tested in PCSX2. They are not yet confirmed on a real PS2.

**From v1.0:** reported working on a real PS2. The PS button is reported working with a PS5 controller on a BlueRetro adapter. Booting straight to this RiptOPL and turning off the startup sound are reported working on a HOSDMenu-only install. RiptOPL's test suite passes with these changes. It is based on RiptOPL's development code from December 27, 2026, not on a stable release.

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
fe674468f794b118d093b0592226d49485ed42d63730fbaa528d1e8e504d02dd
```

## License

RiptOPL is by NathanNeurotic and its contributors, under the Academic Free License 3.0. The modified build and the patch are under the same license. See `LICENSE` and `licenses/CREDITS`.

`titles.txt` is made from PCSX2's game list, under the GPL 3.0. See `licenses/titles_CREDITS.txt`.
