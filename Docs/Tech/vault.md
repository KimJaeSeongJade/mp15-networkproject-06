# 담 넘기

## 목적
담 앞에서 스페이스를 누르면 0.8초 동안 반대쪽으로 넘어간다.

## 구성
| 파일 | 하는 일 |
|---|---|
| `Assets/Scripts/Game/Player/PlayerVault` | 담 찾기, 이동. `Player.prefab`에 붙어 있음 |
| `Assets/Scripts/Game/Player/VaultRuleData`, `Assets/Data/VaultRule.asset` | 넘는 시간 (0.8초), 담 찾는 거리 (0.6m), 남의 화면에서 모션을 늦게 트는 시간 (0.2초) |
| 맵 프리팹의 `Walls_Vaultable` | 넘을 수 있는 담을 모아 둔 그룹 |

## 흐름
1. 가는 쪽(안 움직이면 보는 쪽)에서 담을 찾는다. 좁은 옆면이거나 내릴 자리가 막혔으면 넘지 않는다.
2. 본인 PC가 캐릭터를 옮기고, 넘는 중인지를 모두에게 알린다.
3. 모든 PC의 `PlayerMotion`이 `InGame_Vault`를 튼다. 남의 위치는 늦게 도착하므로 모션도 0.2초 늦게 튼다.

넘는 중에는 이동과 발사를 못 하지만 맞을 수는 있다. 넘다가 기절해도 끝까지 넘는다.

## 지킬 것
- 스킬을 만들 때 `PlayerVault.IsVaulting`이 true면 막는다.
- 담은 `Walls_Vaultable` 바로 아래에 두고, `BoxCollider`의 얇은 쪽을 z축으로 맞춘다.
- 몸이 뜨는 높이는 모션에 들어 있다. 코드에서 y를 올리지 않는다.
- 새 캐릭터의 컨트롤러에는 `InGame_Vault` 상태를 꼭 넣는다.
