<p align="center">
  <a href="README.md"><img alt="한국어 (현재 문서)" src="https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-%ED%98%84%EC%9E%AC%20%EB%AC%B8%EC%84%9C-1f6feb?style=for-the-badge"></a>
  <a href="README.en.md"><img alt="English" src="https://img.shields.io/badge/English-Read%20in%20English-6e7681?style=for-the-badge"></a>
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

## 변경 이력

전체 변경 이력 8개는 [`changelog/`](changelog/) 폴더에 10개씩 나눠 있습니다 (번호가 클수록 최신, 최신 파일: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). 릴리즈별 요약은 [Releases](../../releases).

# VeilSight

**어두운 곳에 숨으면 적이 나를 늦게 알아챕니다.**

내가 있는 자리의 밝기를 재서, 어두우면 봇이 나를 "봤다"고 정하는 순간을 몇 초 늦춥니다. 투명해지는 것은 아닙니다. 시간이 지나면 반드시 보고, 밝은 곳으로 나가거나 손전등을 켜면 이점이 바로 사라집니다.

**현재 기준 SPT 5.0**

SPT 4.1을 쓰시면 [이전 판(VeilSight-zzap-Bootlegv2)](https://github.com/danyhappy564-cmyk/VeilSight-zzap--Bootleg-/releases/tag/VeilSight-zzap-Bootlegv2)을 받으십시오. 소스는 [`4.1` 브랜치](https://github.com/danyhappy564-cmyk/VeilSight-zzap--Bootleg-/tree/refs/heads/4.1)에 있습니다.

원작: Sherrifpowpow의 VeilSight (MIT). 1.2.0부터의 "추가 규칙"은 이 포크에서 넣은 것입니다.

## 어떻게 동작하나

1. 0.35초마다 내 자리의 밝기를 잽니다. 햇빛, 시간, 구름, 실내 조명, 근처 전등, 자세, 손전등을 봅니다.
2. 결과를 **DARK / DIM / BRIGHT** 세 단계로 나눕니다.
3. 봇이 나를 보려 할 때 밝기와 거리에 맞춰 잠깐 늦춥니다.

| 밝기 | Forgiving (기본) | Standard |
|---|---|---|
| DARK | 2.20초 + 거리(m) × 0.022, 최대 4.00초 | 1.76초 + 거리 × 0.0176, 최대 3.20초 |
| DIM | 1.50초 + 거리 × 0.018, 최대 3.00초 | 1.20초 + 거리 × 0.0144, 최대 2.40초 |
| BRIGHT | 늦추지 않음 | 늦추지 않음 |

6m 안에서는 늘 바로 봅니다. 소리, 수색, 조준, 사격 같은 다른 봇 행동은 건드리지 않습니다.

밝기를 읽지 못하거나 오류가 나면 "늦추지 않음"이 됩니다. 버그 때문에 안 보이게 되는 일은 없습니다.

### 추가 규칙

| 규칙 | 무엇이 바뀌나 | 끄는 법 |
|---|---|---|
| 다시 발견 | 나를 한 번 본 봇은 놓친 뒤 10초 안에 다시 보면 바로 봄 | `ReacquireMemory` = 0 |
| 야시경 | 야시경을 켠 봇은 늦추지 않음 | `NightVisionBypass` = false |
| 교전 중 | 서로 맞힌 뒤 8초 동안은 늦추지 않음 | `CombatBypass` = 0 |
| SAIN 보정 | SAIN이 있으면 늦추는 시간 × 0.6. SAIN도 어둠을 계산하므로 두 번 겹치지 않게 함 | `SainDelayMultiplier` = 1 |
| 총구 화염 | 소음기 없이 쏘면 1.5초 동안 BRIGHT, 소음기가 있으면 최소 DIM | `MuzzleFlashDuration` = 0 |
| 보이는 레이저 | 빨강·초록 레이저를 켜면 최소 DIM. IR은 영향 없음 | `VisibleLaserExposure` = false |
| 움직임 | 달리면 노출 +10%, 멈춰 있으면 −5% | `MovementWeight` = 0 |

### 노출 게이지

화면 아래의 작은 주황색 막대입니다. 왼쪽이 DARK, 가운데가 DIM, 오른쪽이 BRIGHT입니다. 위치와 크기를 바꾸거나 끌 수 있습니다.

## 설정 (F12)

| 항목 | 기본 | 설명 |
|---|---|---|
| `General / Enabled` | 켜짐 | 모드 전체 |
| `General / SampleInterval` | 0.35 | 밝기를 재는 간격(초). 0.25~0.50 |
| `General / CloseRangeBypass` | 6 | 이 거리(m) 안에서는 늦추지 않음 |
| `Balance / DifficultyPreset` | Forgiving | Standard는 20% 짧게 |
| `Exposure / FlashlightOverride` | 켜짐 | 손전등을 켜면 완전 노출 |
| `Exposure / PoseWeight` | 0.10 | 낮은 자세로 줄일 수 있는 노출 |
| `Exposure / MuzzleFlashDuration` | 1.5 | 쏜 뒤 노출되는 시간(초) |
| `Exposure / SuppressedShotDim` | 켜짐 | 소음 사격도 최소 DIM |
| `Exposure / VisibleLaserExposure` | 켜짐 | 보이는 레이저는 최소 DIM |
| `Exposure / MovementWeight` | 0.10 | 움직임이 노출에 주는 영향 |
| `Awareness / ReacquireMemory` | 10 | 다시 발견 규칙의 시간(초) |
| `Awareness / CombatBypass` | 8 | 교전 중 규칙의 시간(초) |
| `Awareness / NightVisionBypass` | 켜짐 | 야시경 봇은 늦추지 않음 |
| `Compatibility / SainDelayMultiplier` | 0.6 | SAIN이 있을 때만 곱하는 값 |
| `Meter / ShowMeter` | 켜짐 | 게이지 표시 |
| `Meter / SmoothTime`, `Scale`, `PositionX`, `PositionY` | 0.09, 1, 0.50, 0.88 | 게이지 부드러움, 크기, 위치 |
| `Performance / LightRefreshInterval` | 10 | 맵 조명을 다시 찾는 간격(초). 일정한 간격으로 끊기면 올림 |
| `Diagnostics / DiagnosticsEnabled` | 꺼짐 | 판정 과정을 로그에 모두 남김. 평소에는 끔 |

## 알려진 한계

- 봇의 "봤다" 판정(`EnemyInfo.SetVisible`)을 바꾸는 다른 모드와는 함께 쓰지 않는 것이 좋습니다.
- 눈에 보이는 빛줄기나 발광 표면 중 실제 조명이 아닌 장식은 밝기에 들어가지 않습니다.
- 늦추는 동안에도 봇의 "마지막으로 본 위치" 기록은 갱신될 수 있습니다.
- 멀티플레이 동기화는 없습니다.

## 설치

`VeilSight-2.0.0.zip`을 SPT 폴더에 풉니다. 클라 모드 하나뿐이고 서버 쪽은 없습니다.

`BepInEx/plugins/VeilSight/VeilSight.dll`

## 빌드

```
dotnet build VeilSight.csproj -c Release
```

`release/VeilSight-<버전>.zip`이 만들어집니다. 게임 설치 없이 빌드됩니다.

## 라이선스

원작 Sherrifpowpow, MIT. 이 포크도 MIT입니다. [LICENSE](LICENSE) 참고.
