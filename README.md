# Third Person Overhaul with Locomotion (preservation re-upload)

> [!IMPORTANT]
> **This is an unofficial re-upload, made only to preserve the mod.** I did not make it. All credit goes to the original author, **crazee** (GitHub: [freshpepsijapan](https://github.com/freshpepsijapan)).
>
> The original mod page and GitHub repository were no longer available on 2026-12-30. The mod's page listed it under the **MIT License** with public source code, which allows it to be shared again with credit and the license included.
>
> This copy is not affiliated with or endorsed by the author, and it is not being developed or supported here. If you are the author and want something changed, please open an issue.

**Version:** 0.1.42 (the last release) | **For:** SPT 5.0.0 | **License:** MIT

**Download:** get `crazee.thirdpersonoverhaul-0.1.42-SPT-5.0.zip` from the [Releases](../../releases) page. It is the author's own unmodified file.

SHA-256: `5ad9d3e6a408661ce53ab3b079b9d57592509c33e9a6df856da8e34adbb49c44`

---

# Original description

*The author's text from the mod page. Headings and lists were laid out again from a saved plain-text copy. The page also had a YouTube video, but its link was not saved.*

**Third Person Overhaul with Locomotion and 360° Movement**

Third Person Overhaul with Locomotion gives SPT 5.0.0 an over-the-shoulder camera with shoulder swapping and configurable movement. Walk or sprint in any direction with optional 360° walking and adjustable turning, acceleration, and braking. Switch between shoulder aim and first-person sights in the same raid.

## Compatibility

- Built for SPT 5.0.0 (game build `1.3.5.1.48982`).
- Fully compatible with ThisIsSparta - Breach Doors with a Kick QTE! (Thanks to 0kraut30_10706 for confirming)
- Any other mod that edits third person animations or adds custom items with animations is not guaranteed to work

## Known issues

- When spawning into a raid the weapon laser points towards the crosshair instead of following the barrel, switch to a different weapon and back to it to fix it.
- This is only a tiny visual issue tho, the actual accuracy of the weapon is not affected
- After switching weapons the issue is completely gone for the rest of the Raid
- Unable to fix this issue currently

## Installation

1. Extract the contents of the folder into your SPT folder.
2. Launch the game and open **F12 → crazee.thirdpersonoverhaul**.

## Default controls

- **Hold middle mouse** to switch between first and third person.
- **Tap middle mouse** in third person to swap shoulders.
- **Hold right mouse** in third person to aim over the shoulder.
- **Tap right mouse** to enter first-person ADS, then tap it again to return.
- **Hold Shift** while aiming over the shoulder for extra zoom.

## F12 settings

Rebind the perspective and shoulder controls, choose your starting view, and toggle **360° walking**, **Always use first-person ADS**, or **Shift zoom**. You can also pick a crosshair style and an NVG display mode.

Experiment with the camera offsets, movement smoothing, and aim settings to find what feels right for you.

## Credits

Thanks to JankyTheClown / SleepingPills for the camera and fireport references from [HollywoodCam](https://github.com/SleepingPills/HollywoodCam). The MIT notice is included in `Credits.txt`.

This mod was made with the assist of AI Coding tools

---

# Original page details

| | |
| --- | --- |
| Author | crazee |
| Original page | `https://sp-mod.com/mod/3714/third-person-overhaul-with-locomotion` |
| Original source | `https://github.com/freshpepsijapan/crazee.thirdpersonoverhaul` |
| GUID | `crazee.thirdpersonoverhaul` |
| Category | Overhauls |
| License | MIT License |
| Fika compatibility | Unknown |
| First published | 2026-12-24 |
| Last updated | 2026-12-27 |

The page also carried this standard notice: "This mod may make permanent changes to your profile, and may not be removable without starting a new profile."

The version history is in [CHANGELOG.md](CHANGELOG.md).

# What is in this copy

| Item | State |
| --- | --- |
| Install ZIP 0.1.42 | Original file, matches the checksum the author's release showed |
| `Source/*.cs` | All 16 code files from the author's v0.1.42 tag, unchanged |
| `Source/Credits.txt` | Original, from the install ZIP |
| `Original/README.md` | The original repository's README, recovered from a saved copy |
| `LICENSE` | Added for this copy, see below |

**Missing:** `Source/README.md` (settings and build notes), `Source/crazee.thirdpersonoverhaul.csproj`, and versions 0.1.39 to 0.1.41 were not saved. Without the project file the source does not build as it is. If you have any of these, please open an issue.

# License

The mod page listed the mod under the MIT License, but the original repository had no separate license file for the mod's own code. The [LICENSE](LICENSE) file here is the standard MIT text with the author's name filled in for this copy. The MIT notice for HollywoodCam is in [Source/Credits.txt](Source/Credits.txt).
