# 고른 캐릭터 적용

## 목적
대기실에서 고른 캐릭터의 모습과 능력치를 게임 속 캐릭터에 끼운다.
수치는 [캐릭터 구조](../Design/06-캐릭터-구조.md)를 따른다.

## 구성
| 파일 | 하는 일 |
|---|---|
| `Assets/Scripts/Game/Player/PlayerCharacter` | 고른 캐릭터를 찾아 모델을 세우고, 능력치(`Data`)를 알려 줌. `Player.prefab`에 붙어 있음 |
| `Assets/Data/Characters/` | 캐릭터마다 하나씩 있는 능력치 |
| `Assets/Prefabs/Character/<이름>/CH_<이름>.prefab` | 캐릭터 모델 |

## 흐름
캐릭터가 네트워크에 생길 때 각 PC가 `RoomSlots`에서 고른 캐릭터를 읽어 `Model` 아래에 모델을 만든다. 모두가 이미 받아 둔 값이라 네트워크로 새로 보내는 값은 없다.

## 쓰는 방법
```csharp
// 네트워크에 생긴 뒤에 읽는다.
float speed = GetComponent<PlayerCharacter>().Data.MoveSpeed;
```

## 지킬 것
- `PlayerCharacter`의 Characters와 Model Prefabs는 `CharacterType` 순서(블레이즈, 닥터 스플래시, 헥스, 글리치)로 넣는다.
- 새 모델이 오면 Model Prefabs를 갈아 끼우고, 컨트롤러에 상체 레이어를 넣는다 ([모션](player-motion.md)). 캐릭터 프리팹의 크기는 1로 두고, 게임에서 보이는 크기는 `Player.prefab`의 `Model` Scale로 정한다.
- 모델은 프리팹에 없고 생길 때 끼워진다. 모델 안을 찾는 코드는 `Awake`에서 찾지 않는다.
- 대기실을 거치지 않은 테스트 씬에서는 블레이즈로 나온다.

## 아직 없는 것
스킬, 캐릭터 키에 맞춘 머리 위 닉네임 높이
