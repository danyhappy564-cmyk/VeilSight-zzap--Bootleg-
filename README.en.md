<p align="center">
  <a href="README.md"><img alt="한국어" src="https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-%ED%95%9C%EA%B5%AD%EC%96%B4%EB%A1%9C%20%EB%B3%B4%EA%B8%B0-6e7681?style=for-the-badge"></a>
  <a href="README.en.md"><img alt="English (this page)" src="https://img.shields.io/badge/English-This%20page-1f6feb?style=for-the-badge"></a>
</p>

### ⚠️ IMPORTANT NOTICE / DISCLAIMER

- **Original Author:** Sherrifpowpow
- **Original Repository:** VeilSight
- **Original Link:** https://github.com/Sherrifpowpow/VeilSight
- **License:** MIT
- **This Port By:** R_F (danyhappy564-cmyk) — unofficial, AI-assisted port. Not affiliated with or endorsed by the original author.

1. **Reflection & Take-Downs:** I deeply reflect on the ECOT incident. As an AI-assisted "vibe coder," I will immediately delete files if the original authors ask.
2. **No Re-Distribution:** These ported builds are unverified, temporary fixes. Please do NOT re-upload or share them anywhere else.
3. **Do Not Pester Original Authors:** Never report bugs or pester original modders regarding issues from my unofficial ports.
4. **Full Credit & Respect:** I will always credit original creators on GitHub and prioritize their decisions above all else.
5. **Support Original Creators:** Instead of using my ports, please visit the original authors' Forge pages to leave kind words or tips.

---

## Changelog

The full changelog (8 entries) is in the [`changelog/`](changelog/) folder, 10 per file (higher number = newer, latest: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). Per-release summaries: [Releases](../../releases).

# VeilSight

**Enemies notice you later when you hide in the dark.**

The mod measures how bright your position is and, in the dark, delays the moment a bot decides it has seen you by a few seconds. You are not invisible. The bot always sees you in the end, and stepping into light or switching on a flashlight removes the advantage at once.

**Current target: SPT 5.0**

On SPT 4.1, use the [previous release (VeilSight-zzap-Bootlegv2)](https://github.com/danyhappy564-cmyk/VeilSight-zzap--Bootleg-/releases/tag/VeilSight-zzap-Bootlegv2). Its source is on the [`4.1` branch](https://github.com/danyhappy564-cmyk/VeilSight-zzap--Bootleg-/tree/refs/heads/4.1).

Original: VeilSight by Sherrifpowpow (MIT). The "extra rules" from 1.2.0 on were added in this fork.

## How it works

1. Every 0.35 s the mod measures the light at your position: sun, time of day, clouds, indoor lighting, nearby lamps, stance and flashlight.
2. The result becomes **DARK / DIM / BRIGHT**.
3. When a bot is about to see you, the moment is held back depending on light and distance.

| Light | Forgiving (default) | Standard |
|---|---|---|
| DARK | 2.20 s + distance (m) × 0.022, max 4.00 s | 1.76 s + distance × 0.0176, max 3.20 s |
| DIM | 1.50 s + distance × 0.018, max 3.00 s | 1.20 s + distance × 0.0144, max 2.40 s |
| BRIGHT | no delay | no delay |

Within 6 m bots always see you at once. Hearing, searching, aiming and shooting are not touched.

If the light cannot be read or an error occurs, there is no delay. A bug can never make you unseen.

### Extra rules

| Rule | Effect | How to disable |
|---|---|---|
| Seen again | A bot that saw you sees you at once again within 10 s after losing you | `ReacquireMemory` = 0 |
| Night vision | Bots with night vision switched on are not delayed | `NightVisionBypass` = false |
| In combat | No delay for 8 s after you hit each other | `CombatBypass` = 0 |
| SAIN | With SAIN installed the delay is × 0.6. SAIN also accounts for darkness, so this avoids counting it twice | `SainDelayMultiplier` = 1 |
| Muzzle flash | An unsuppressed shot makes you BRIGHT for 1.5 s, a suppressed one at least DIM | `MuzzleFlashDuration` = 0 |
| Visible laser | A red or green laser makes you at least DIM. IR has no effect | `VisibleLaserExposure` = false |
| Movement | Sprinting adds 10% exposure, standing still removes 5% | `MovementWeight` = 0 |

### Exposure meter

A small orange bar at the bottom of the screen. Left is DARK, the middle DIM, right BRIGHT. You can move, resize or hide it.

## Settings (F12)

| Setting | Default | Description |
|---|---|---|
| `General / Enabled` | on | The whole mod |
| `General / SampleInterval` | 0.35 | Seconds between light samples, 0.25–0.50 |
| `General / CloseRangeBypass` | 6 | No delay within this distance (m) |
| `Balance / DifficultyPreset` | Forgiving | Standard is 20% shorter |
| `Exposure / FlashlightOverride` | on | A flashlight fully exposes you |
| `Exposure / PoseWeight` | 0.10 | Exposure a low stance can remove |
| `Exposure / MuzzleFlashDuration` | 1.5 | Seconds you stay exposed after a shot |
| `Exposure / SuppressedShotDim` | on | Suppressed shots count as at least DIM |
| `Exposure / VisibleLaserExposure` | on | Visible lasers count as at least DIM |
| `Exposure / MovementWeight` | 0.10 | How much movement affects exposure |
| `Awareness / ReacquireMemory` | 10 | Seconds for the "seen again" rule |
| `Awareness / CombatBypass` | 8 | Seconds for the "in combat" rule |
| `Awareness / NightVisionBypass` | on | Bots with night vision are not delayed |
| `Compatibility / SainDelayMultiplier` | 0.6 | Only used when SAIN is installed |
| `Meter / ShowMeter` | on | Show the meter |
| `Meter / SmoothTime`, `Scale`, `PositionX`, `PositionY` | 0.09, 1, 0.50, 0.88 | Meter smoothing, size and position |
| `Performance / LightRefreshInterval` | 10 | Seconds between searches for map lights. Raise it if you see a hitch at a fixed interval |
| `Diagnostics / DiagnosticsEnabled` | off | Writes every decision to the log. Leave off normally |

## Known limits

- Avoid combining it with other mods that change when bots see you (`EnemyInfo.SetVisible`).
- Decorative light shafts and glowing surfaces that are not real lights do not count.
- During the delay a bot's "last seen position" can still be updated.
- No multiplayer sync.

## Install

Extract `VeilSight-2.0.0.zip` into the SPT folder. It is a single client plugin, there is no server part.

`BepInEx/plugins/VeilSight/VeilSight.dll`

## Build

```
dotnet build VeilSight.csproj -c Release
```

Creates `release/VeilSight-<version>.zip`. No game install needed.

## License

Original by Sherrifpowpow, MIT. This fork is MIT as well. See [LICENSE](LICENSE).
