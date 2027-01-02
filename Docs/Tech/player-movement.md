# 플레이어 이동과 카메라

## 목적
내 캐릭터를 바로 움직이고, 다른 PC에 위치와 방향을 보여 준다.
동기화 규칙은 [네트워크 동기화 명세](../Design/09-네트워크-동기화-명세.md)를 따른다.

## 구성
| 파일 (`Assets/Scripts/Game/Player/`) | 하는 일 |
|---|---|
| `CharacterData` | 캐릭터 수치. 여기서는 이동 속도만 씀. [고른 캐릭터](player-character.md)의 것을 읽음 |
| `PlayerInputHandler` | 내 키보드·마우스 입력 받기. 다른 스크립트는 읽기만 함 |
| `PlayerMovement` | 이동, 마우스 쪽 보기 |
| `TopDownCamera` | 내 캐릭터 따라가기 |

## 흐름
입력 → `PlayerMovement`가 `CharacterController`로 이동 → `NetworkTransform`(소유자 권한)이 다른 PC에 전송

## 크기와 카메라
| 항목 | 값 | 바꾸는 곳 |
|---|---|---|
| 보이는 크기 | 1.8배 | `Player.prefab`의 `Model` Scale |
| 충돌 크기 | 반지름 0.55m, 키 1.8m | `Player.prefab`의 `CharacterController` |
| 카메라 | 거리 44m, 각도 60도, Field of View 30 | 씬마다 메인 카메라의 `TopDownCamera`와 `Camera` |
| 그림자 거리 | 76m (맵 3개는 `MapShadowDistance`가 72~76m로 따로 정함) | `PC_RPAsset` |

## 지킬 것
- 맨 위 `Player`의 Scale은 1로 둔다. 키우면 충돌 크기도 같이 커져 좁은 길에 낀다. 보이는 크기는 `Model`만 바꾼다.
- `CharacterController`는 프리팹에서 꺼 둔다. 켜 두면 참가한 사람이 시작 위치가 아닌 곳에 나올 수 있다.
- 남의 캐릭터는 `CharacterController`를 끈다. 그래서 플레이어끼리 서로 통과한다.
- 피격 판정용 콜라이더는 따로 붙여야 한다.
- 새 키는 `PlayerInputHandler`에 추가한다.

## 쓰는 방법
- `NetworkManager`의 Player Prefab은 비워 둔다. 넣으면 게임 씬이 아닌 곳에서도 캐릭터가 생겨 오류가 난다. 캐릭터는 `Game` 씬의 `GamePlayerSpawner`가 만든다.
- 메인 카메라에 `TopDownCamera`를 붙인다. 없으면 캐릭터가 생길 때 오류가 난다.

## 아직 없는 것
둔화
