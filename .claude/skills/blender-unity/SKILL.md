---
name: blender-unity
description: 블렌더에서 만든 모델·리그·애니메이션을 우리 팀 유니티 규칙(단위, 축, 이름, 예산, 저장 위치)에 맞춰 내보낸다. 블렌더 작업을 시작하거나 FBX를 유니티로 보낼 때, "유니티로 내보내", "에셋 만들어" 같은 요청에 사용. blender-* 스킬보다 이 규칙이 우선한다.
---

# 블렌더 → 유니티 팀 규칙

> 「팀이 정하는 값」은 프로젝트마다 바꿔 쓴다. 바꾸면 이 파일을 고치고 PR에 적는다.

## 1. 작업 전
- Blender MCP로 코드를 실행하기 전에 `.blend`를 저장한다. 저장하지 않은 변경이 있으면 먼저 사용자에게 묻는다.
- 블렌더 버전은 팀 전원이 같은 버전을 쓴다 (팀이 정하는 값: `5.3.x`).

## 2. 단위 · 크기
- 1 unit = 1m. Scene Properties → Units: Metric, Unit Scale 1.0.
- 기준 크기 (팀이 정하는 값): 사람 캐릭터 키 1.8m, 문 높이 2.1m.
- 원점(Origin): 소품·캐릭터는 바닥 가운데, 문은 경첩 쪽.
- 내보내기 전에 회전·크기를 적용한다 (Apply Rotation & Scale). 스케일이 1이 아니면 내보내지 않는다.

## 3. 내보내기 (FBX)
`blender-export-pipelines`의 유니티 프리셋을 쓴다. 설정을 손으로 바꾸지 않는다.

| 종류 | 프리셋 | 핵심 설정 |
|---|---|---|
| 정적 모델 (소품, 배경) | `unity` | FBX All 스케일, Forward -Z, Up Y, Apply Transform 켬 |
| 뼈대 있는 모델 (캐릭터) | `unity_skeletal` | Apply Transform 끔. 유니티에서 Bake Axis Conversion 켬 |

```text
python .claude/skills/blender-core/scripts/run_in_blender.py --blend <파일>.blend --tool export_asset -- --preset unity --objects <이름> --out <경로>.fbx
python .claude/skills/blender-core/scripts/run_in_blender.py --blend <파일>.blend --tool check_export --require-pass -- --file <경로>.fbx
```
- 내보낸 뒤 `check_export`로 다시 불러와 검사한다. 통과하지 못하면 유니티에 넣지 않는다.
- 머티리얼은 FBX로 옮기지 않는다. 유니티(URP)에서 다시 만든다. 텍스처만 내보낸다.

## 4. 이름 규칙
| 종류 | 형식 | 예 |
|---|---|---|
| 정적 메시 | `SM_<이름>` | `SM_Crate` |
| 캐릭터 메시 | `SK_<이름>` | `SK_Hero` |
| 애니메이션 파일 | `<캐릭터>@<동작>.fbx` | `Hero@Run.fbx` |
| LOD | `<이름>_LOD0/1/2` | `SM_Crate_LOD1` |
| 텍스처 | `T_<이름>_<종류>` (BaseMap, Normal, Mask) | `T_Crate_Normal` |
| 뼈 | 좌우는 `.L` / `.R` | `UpperArm.L` |

- 이름은 영어, 띄어쓰기 없이 PascalCase로 쓴다.

## 5. 예산 (팀이 정하는 값)
| 종류 | 삼각형 수 | 텍스처 |
|---|---|---|
| 작은 소품 | 1,000 이하 | 512 |
| 큰 소품 · 배경 | 5,000 이하 | 1024 |
| 주인공 캐릭터 | 20,000 이하 | 2048 |
| 일반 캐릭터 · 적 | 10,000 이하 | 1024 |

- 예산을 넘으면 `blender-game-optimization`으로 줄이거나 LOD를 만들고, 넘긴 이유를 보고한다.

## 6. 캐릭터 · 애니메이션
- 휴머노이드 캐릭터는 T-포즈로 바인드하고, 뼈는 Hips가 루트가 되게 한다 (유니티 Humanoid 최소 15개 뼈).
- 내보내는 뼈는 변형 뼈(Deform)만 넣는다.
- 동작 하나 = 클립 하나. 반복 동작(대기, 걷기, 뛰기)은 `loop_check`를 통과해야 한다.
- 프레임 레이트 (팀이 정하는 값): 30fps. 블렌더 기본값은 24fps이므로 Output Properties → Frame Rate를 먼저 바꾼다.

## 7. 저장 위치
| 파일 | 위치 |
|---|---|
| 원본 `.blend` | `ArtSource/<종류>/` (유니티 `Assets/` 밖. Git LFS 대상) |
| 내보낸 FBX | `Assets/Art/Models/<종류>/`, 애니메이션은 `Assets/Art/Animations/<캐릭터>/` |
| 텍스처 | `Assets/Art/Textures/<종류>/` |

- `.blend`를 `Assets/` 안에 두지 않는다. 유니티가 직접 불러오려면 팀원 모두 블렌더가 있어야 한다.

## 8. 유니티 가져오기 확인
- Model 탭: Scale Factor 1, Convert Units 켬. 캐릭터는 Rig → Humanoid.
- 씬에 놓았을 때 회전이 (0,0,0), 크기가 (1,1,1)이고 기준 큐브(1m)와 크기가 맞는지 확인한다.
- 확인하지 못한 항목은 보고에 「사용자 확인 필요」로 적는다.
