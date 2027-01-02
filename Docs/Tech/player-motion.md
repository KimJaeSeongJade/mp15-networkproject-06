# 게임 캐릭터 모션

## 목적
게임에서 캐릭터의 상태에 맞는 모션을 튼다.

## 구성
| 파일 | 하는 일 |
|---|---|
| `Assets/Scripts/Game/Player/PlayerMotion` | 상태를 보고 모션을 고름. `Player.prefab`에 붙어 있음 |
| `Assets/Prefabs/Character/<이름>/CH_<이름>.controller` | 모션 목록. `Base Layer`는 온몸, `Upper`는 상체 |
| `Assets/Prefabs/Character/<이름>/CH_<이름>_Upper.mask` | `Upper`가 움직일 뼈. `Spine`부터 위쪽과 메시(표정) |

## 고르는 순서
| 레이어 | 먼저인 것부터 | 기준 |
|---|---|---|
| 온몸 | 담 넘기 → 기절 → 달리기 → 대기 | `PlayerVault.IsVaulting`, `PlayerHitState.IsStunned`, 움직인 거리 |
| 상체 | 장전 → 발사 → 없음 | `PlayerAttack.IsReloading`, 총알 수가 줄어든 것 |

- 상체 모션은 달리면서도 나온다. 담을 넘거나 기절하면 끈다.
- 모두 이미 받고 있는 값이라 네트워크로 새로 보내는 것은 없다.
- 남의 담 넘기는 위치가 늦게 도착하는 만큼(0.2초) 늦게 시작하고 끝낸다.

## 지킬 것
- 온몸 모션은 `PlayerMotion`에서만 튼다. 다른 코드가 같이 틀면 서로 덮어쓴다.
- 모션 상태 이름은 네 캐릭터가 같아야 하고, 하나라도 빠지면 그 모션이 안 나온다 (`InGame_Run` 등).
- **새 모델이 오면** 컨트롤러에 `Upper` 레이어(Weight 1, 마스크, `Empty`, `InGame_Shoot`, `InGame_Reload`)를 넣는다. 처음 상태는 모션이 빈 `Empty`다.
- 마스크의 뼈 경로는 `Animator`가 붙은 오브젝트 아래부터 적는다 (`Blaze_Rig/Hips/Spine`). 프리팹 이름까지 넣으면 표정만 움직이고 팔은 안 움직인다.

## 아직 없는 것
- 뒤나 옆으로 달리는 모션. 마우스 반대쪽으로 가면 앞으로 뛰는 모션 그대로 미끄러진다.
- 맞았을 때, 스킬, 승리와 패배 모션
