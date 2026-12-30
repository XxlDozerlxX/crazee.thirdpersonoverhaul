# Changelog

The author's own version notes from the mod page.

## 0.1.42 (2026-12-27)

### New features

**Barrel obstruction indicator**

- Barrel obstruction calculation is now visible, when the barrel is obstructed the end of the weapon barrel has a "X" UI Marking and the crosshair also changes to an X to indicate that the shot will not hit
- Default detection is set to 3m, increasing will increase the range at which your crosshair will turn to an "X"
- Set to 0 to turn off

**Invert ADS / RMB functions**

- Added a toggle which will invert the Hold / Toggle RMB inputs, Hold will enter first person, toggle will keep third person ADS-ing (Off by default)

### Bug Fixes

- Updated collisions for the camera, going too close to foliage will no longer bug the camera out
- In some instances, the third person audio was muffled, this has been fixed now

## 0.1.41 (2026-12-25)

### Bug fixes

- Weapon fire mode is now visible on the HUD while in Third Person
- Compass heading is also visible while in Third Person now
- Audio for switching the Weapon fire mode and attachement / light mode plays now too while in Third Person

## 0.1.40 (2026-12-25)

**Special thanks to 0kraut30_10706 for pointing out the bugs**

### New features

- **New movement setting "Limit hip-fire walking speed"**
  - When toggled hip firing limits your walking speed to the same as while you are holding RMB, once the timer that is set in the settings expires the speed goes back to normal
- **Option to change the crosshair visibility**
  - Set to "Always visible" by default. Other options are Hide during RMB and Hide always
  - **This makes it possible to use your weapon's laser as your crosshair**

### Bug Fixes

- **Holstered pistols**
  - Pistols only appear in the leg holster if the pants model has a actual holster, the pants which do not have any hide the pistol when unequipped
- **Cycling weapon attachments**
  - Switching from Light > Laser and vice versa is now possible when holding RMB
- **Third person laser beam**
  - The laser beam actually follows the crosshair when point shooting and holding RMB
- **When spawning into a raid the weapon laser follows the crosshair instead of following the barrel, switch to a different weapon and back to it to fix it, unable to fix this issue currently**

## 0.1.39 (2026-12-24)

Initial release
