# 기본 공격과 장전

## 목적
왼쪽 클릭을 누르고 있으면 총알이 마우스 위치까지 낮은 포물선으로 날아가고, 맞은 적의 게이지를 올린다. 총알 수와 맞음은 호스트만 정한다.
수치와 규칙은 [캐릭터 구조](../Design/06-캐릭터-구조.md)와 [페인트 명세](../Design/08-페인트-명세.md), 장전 동작은 [프로젝트 구조](../Design/01-프로젝트-구조.md)를 따른다.

## 구성
| 파일 | 하는 일 |
|---|---|
| `Assets/Scripts/Game/Player/PlayerAttack` | 발사 요청과 허락, 총알 수, 장전. `Player.prefab`에 붙어 있음 |
| `Assets/Scripts/Game/Player/Bullet` | 포물선으로 날아가다 맞거나 바닥에 떨어지면 사라짐 |
| `Assets/Scripts/Game/Player/PlayerInputHandler` | 왼쪽 클릭과 R키 입력 |
| `Assets/Scripts/Game/Player/CharacterData` | 캐릭터마다 다른 수치 (칠하는 크기, 발사 간격, 사거리, 총알 속도, 총알 수, 장전 시간). 실제 값은 `Assets/Data/Characters/`에 캐릭터마다 하나씩 있고, [고른 캐릭터](player-character.md)의 것을 읽음 |
| `Assets/Scripts/Game/Player/AttackRuleData` | 모두 같은 수치를 담는 데이터 |
| `Assets/Data/AttackRule.asset` | 실제 수치 (총알 반지름 0.2m, 위치 차이 2m, 나가는 높이 1m, 가장 높은 높이 1.5m, 발사 시간 여유 0.1초) |
| `Assets/Prefabs/Player/Bullet.prefab` | 총알 모습. 네트워크 오브젝트가 아님 |

## 흐름
1. 쏘는 사람의 PC가 총알을 바로 보여 주고, 호스트에게 내 위치와 떨어질 위치를 보낸다. 떨어질 위치는 `PlayerMovement.AimPoint`(마우스가 가리키는 바닥)이고, 사거리보다 멀면 사거리 끝으로 당긴다.
2. 호스트가 확인하고 사거리를 한 번 더 맞춘 다음, 총알을 1발 줄인 뒤, 진짜 총알을 만들고 다른 PC에 알린다.
3. 호스트의 총알이 끝나면 아래처럼 처리한다. 다른 PC의 총알은 보여 주기만 한다.

| 끝난 이유 | `player` | `hitWall` | 처리 |
|---|---|---|---|
| 사람에게 맞음 | 맞은 사람 | false | `TakeHit(쏜 사람 번호)`를 부르고, 그 사람 발밑을 칠하라고 알림. 같은 팀이면 발밑만 칠해짐 |
| 벽이나 담에 맞음 | null | true | 맞은 곳을 알림 |
| 바닥에 떨어짐 | null | false | 그 자리를 알림 |

총알은 Rigidbody 없이 시간으로 위치를 계산한다. 그래서 모든 PC에서 같은 길로 날아간다.

호스트가 발사를 거절하는 경우: 기절 중, 장전 중, 총알 0발, 너무 빠른 발사, 위치가 2m 넘게 다름.

## 장전
- R키를 누르거나 총알이 0발이 되면 시작한다. 장전 시간이 지나면 가득 찬다.
- 기절하면 끊기고, 깨어난 뒤 처음부터 다시 한다. 0발이면 깨어나자마자 저절로 시작하고, 남아 있으면 R키를 다시 눌러야 한다.

## 쓰는 방법
```csharp
// 페인트: 호스트에서만 불린다. 구독은 끝날 때 꼭 해제한다.
private void OnEnable() => PlayerAttack.OnPaintRequested += HandlePaint;
private void OnDisable() => PlayerAttack.OnPaintRequested -= HandlePaint;

// 플레이어 번호(1~4), 위치, 반지름(m), 벽에 맞았는지
private void HandlePaint(int playerNumber, Vector3 position, float radius, bool hitWall)
{
    // hitWall이 true면 색만 칠하고 점수는 없다.
}

// 화면 표시: 모든 PC에서 읽을 수 있다.
_ammoText.text = $"{attack.Ammo} / {attack.MaxAmmo}";
_reloadIcon.SetActive(attack.IsReloading);
```

## 지킬 것
- 칠하기 위치는 x, z만 쓴다. y는 총알 높이라서 바닥 높이가 아닐 수 있다.
- 플레이어 번호는 `PlayerNumbers`가 없는 씬(개인 테스트 씬)에서 0이다. 0이면 칠하지 않는다.
- 사람은 `PlayerHitState`로 찾는다. 총알이 맞으려면 같은 오브젝트에 Collider가 있어야 하고, `Player.prefab`에는 Is Trigger를 켠 `CapsuleCollider`가 붙어 있다.
- 그 밖의 Collider는 모두 벽으로 본다. 총알이 지나가야 하는 곳은 Is Trigger를 켠다.
- 총알은 바닥 5cm 위에서 끝난다. 바닥에 닿으면 벽으로 보기 때문이다. 바닥에 이보다 높은 장식을 놓으면 Collider를 빼거나 Is Trigger를 켠다.
- 가장 높은 높이는 1.55m를 넘기지 않는다. 1.6m부터는 넘을 수 있는 담(1.4m) 위로 지나간다.

## 아직 없는 것
- 초고압 분사 중에 발사 막기
- 총알 색 (지금은 흰색), 발사 효과음
