# 피격 게이지와 기절

## 목적
맞은 칸을 세고, 꽉 차면 기절시킨다. 모든 PC에서 똑같이 보이게 호스트만 값을 바꾼다.
수치와 규칙은 [캐릭터 구조](../Design/06-캐릭터-구조.md), 동기화는 [네트워크 동기화 명세](../Design/09-네트워크-동기화-명세.md)를 따른다.

## 구성
| 파일 | 하는 일 |
|---|---|
| `Assets/Scripts/Game/Player/PlayerHitState` | 칸 세기, 기절, 무적. `Player.prefab`에 붙어 있음 |
| `Assets/Scripts/Game/Player/PlayerBlink` | 무적인 동안 0.1초 간격으로 캐릭터를 깜빡이게 함. 각 PC가 자기 화면에서 처리하고 판정에는 영향 없음 |
| `Assets/Scripts/Game/Player/HitPhase` | 상태 이름 (평소, 무적, 기절) |
| `Assets/Scripts/Game/Player/HitRuleData` | 칸 수와 시간을 담는 데이터 |
| `Assets/Data/HitRule.asset` | 실제 수치 (3칸, 기절 3초, 무적 0.75초). 모든 캐릭터가 같이 씀 |

## 흐름
| 지금 상태 | 일어난 일 | 다음 상태 |
|---|---|---|
| 평소 | 맞음 (1~2칸째) | 0.75초 무적 → 평소 |
| 평소 | 맞음 (3칸째) | 3초 기절 → 0칸, 0.75초 무적 → 평소 |
| 무적, 기절 | 맞음 | 무시. 기절 시간도 늘지 않음 |

기절 중에는 `PlayerMovement`가 이동과 회전을 멈춘다.

## 쓰는 방법
```csharp
// 맞았을 때: 호스트에서 부른다. 기본 공격과 스킬이 같은 함수를 쓴다.
if (target.TryGetComponent(out PlayerHitState hitState))
    hitState.TakeHit(attackerNumber); // 때린 사람의 플레이어 번호 (1~4)

// 공격이나 스킬을 막을 때
if (_hitState.IsStunned) return;
```

## 지킬 것
- 칸 수는 `TakeHit(때린 사람 번호)`로만 올린다. 호스트가 아닌 PC에서 부르면 무시된다.
- 누가 맞았는지 찾는 일과 바닥 칠하기는 부르는 쪽이 한다. 무적이어도 바닥은 칠한다.
- 같은 팀이 때리면 `TakeHit`이 알아서 무시한다. 부르는 쪽은 팀을 확인하지 않고, 바닥은 똑같이 칠한다. 팀은 `RoomSlots`에서 읽고, 개인전(팀 0)과 대기실이 없는 테스트 씬에서는 누구든 맞는다.
- `Gauge`는 기절 중에 3이고, 깨어날 때 0이 된다.
- `PlayerBlink`는 무적이 아니면 `Model`의 Renderer를 켜 둔다. 수풀 숨기처럼 캐릭터를 숨기는 기능을 만들 때는 서로 부딪히지 않게 맞춘다.
- 이동은 본인 PC가 정하므로, 방장이 아닌 사람은 기절 소식을 받은 뒤에 멈춘다.

## 아직 없는 것
- 맞음 애니메이션, 맞음·기절 효과음, 아이템전 효과(무적 구슬, 기절 폭탄, 해독제)
