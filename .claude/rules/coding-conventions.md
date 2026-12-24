---
paths:
  - "**/*.cs"
---

# C# 코딩 컨벤션

## 0. 적용 원칙 (가장 먼저)
- **기존 코드가 있으면 기존 코드의 일관된 스타일이 이 문서보다 우선한다.** 같은 파일·같은 폴더의 네이밍, 상수 표기, 중괄호, 줄바꿈(LF/CRLF)을 따른다.
- 이 문서의 규칙은 새 파일, 또는 기존 스타일이 정해지지 않은 곳에 적용한다.
- 네임스페이스·asmdef 도입, 일괄 이름 변경 같은 스타일 정리는 요청받았을 때만 별도 작업으로 한다. 기능 수정 중에 겸사겸사 하지 않는다 (참조가 대량으로 깨질 수 있다).

## 1. 기본 원칙
- 새 패턴보다 가독성, 작은 변경, 인접 코드와의 일관성을 우선한다.
- 단순 기능을 위해 불필요한 인터페이스, 범용 프레임워크, 계층을 추가하지 않는다.
- Inspector 연동이 필요 없는 일시적 런타임 로직은 순수 C# 클래스를 우선 검토한다.
- 의미 있는 조절 값은 숫자를 바로 쓰지 않는다. Inspector에서 조절할 값은 `[SerializeField]`, 고정 값은 상수로 뺀다. 수식의 0, 1, -1, 2, 0.5 등은 그대로 써도 된다.

## 2. 네이밍
| 대상 | 규칙 | 예시 |
|---|---|---|
| 클래스, 구조체, 메서드, 프로퍼티, 이벤트 | PascalCase | `PlayerMover`, `TakeDamage()` |
| private 필드 (static 포함) | `_camelCase` | `_moveSpeed` |
| public 필드 | PascalCase (되도록 쓰지 않는다) | `Count` |
| 상수 | 기존 코드를 따른다. 새 프로젝트면 PascalCase | `MaxHealth` |
| 지역 변수, 매개변수 | camelCase | `moveInput` |
| 인터페이스 | `I` + PascalCase | `IDamageable` |
| 열거형 | 단수형, 멤버에 타입 이름 반복 금지 | `PlayerState.Idle` |
| 이벤트 | `On` + 과거형/명사 | `OnDied` |
| 코루틴 / async | `~Routine` / `~Async` | `RespawnRoutine()`, `LoadStageAsync()` |
- bool은 질문처럼: `isGrounded`, `hasKey`, `canJump`. 메서드는 동사로 시작한다.
- 모호한 축약어를 피한다 (`pos`→`position`). UI, ID, HP처럼 널리 쓰는 말은 허용한다.
- 저장·직렬화하는 enum은 값을 명시한다 (`None = 0, Weapon = 1`). 중간에 멤버를 추가해도 데이터가 깨지지 않게 하기 위함이다.

## 3. 구현 규칙
- 클래스·메서드의 책임을 분리하고, 깊은 중첩보다 조기 반환을 쓴다.
- **기존 공개 API와 직렬화 필드명을 보존한다.** 직렬화 필드명을 바꾸면 씬·프리팹 연결이 끊긴다. 꼭 바꿔야 하면 `[FormerlySerializedAs]`를 쓰고 보고한다.
- Inspector 노출은 `public` 대신 `[SerializeField] private`.
- 이벤트는 구독한 수명 주기에 맞춰 해제한다 (`OnEnable` ↔ `OnDisable`). 클래스 간 알림은 `event Action<T>`.
- static 상태(싱글턴, 전역 플래그)를 바꾸면 끝날 때(`OnDisable`, 게임 종료, 씬 전환) 원래 값으로 되돌린다.
- 구 `Input` 클래스는 「입력 시스템」이 구 Input을 허용할 때만 쓴다.

## 4. 성능 (자주 호출되는 경로: `Update`, `FixedUpdate`, `LateUpdate`, 매 틱 RPC)
- `GetComponent`, `Camera.main`, `Find` 계열은 캐싱한다.
- 참조 타입(`new List`, 배열, 문자열 결합, LINQ)을 매 프레임 만들지 않는다. 구조체는 괜찮다.
- 태그 비교는 `CompareTag`. 자주 만들고 지우는 오브젝트는 풀링을 검토한다.
- `WaitForSeconds` 같은 대기 객체는 반복 사용 시 캐싱한다.

## 5. null·비동기
- `UnityEngine.Object`에는 `?.`, `??`, `is null`을 쓰지 않는다 (파괴된 오브젝트를 못 잡는다). `!= null`로 검사한다.
- 반드시 연결돼야 하는 Inspector 참조는 null 체크로 숨기지 않는다.
- `async void`는 이벤트 핸들러에서만, try/catch로 감싸서 쓴다. `Task.Run`으로 Unity API를 부르지 않는다. 오브젝트 수명에 묶인 작업은 `destroyCancellationToken`을 넘긴다.

## 6. 네트워크 (「네트워크」가 `없음`이 아닐 때)
- 게임 판정·점수·랜덤 결과는 서버(호스트)에서 정하고 클라이언트에는 결과만 보낸다.
- RPC·NetworkVariable 시그니처 변경은 데이터 계약 변경이다 (`behavior-guidelines.md` 5장 사전 승인).
- 늦게 들어오거나 나간 플레이어, 중복·늦은 입력을 고려한다.

## 7. 주석
- 소스코드 주석은 한국어로 쓴다 (식별자·Unity 용어는 원문).
- 무엇을 하는지보다 **왜** 그렇게 했는지, 불변 조건, 이해하기 어려운 타이밍 로직에 쓴다. 설명은 한국어, 식별자는 원문.
- 클래스, public 메서드·프로퍼티에는 `/// <summary>`를 한두 줄 단다 (무엇을 하는지, 누가 부르는지).
- `[SerializeField]`·public 필드에는 `[Tooltip("설명 (단위, 범위)")]`을 단다. 인스펙터에서 비개발자가 읽는다.
  예: `[Tooltip("이동 속도 (m/s, 0~20)")] [SerializeField] private float moveSpeed = 5f;`
- 숫자 상수·변수에는 단위를 적는다 (초, m, %, 프레임).
- 코드만 봐도 아는 줄에는 달지 않는다.
- 위 규칙은 이번에 쓰거나 고친 코드에만 적용한다. 기존 코드에 한꺼번에 다는 일은 별도 이슈로 한다.
- 사용하지 않는 코드는 주석 처리하지 말고 지운다 (이번에 쓰거나 고친 코드에만 적용).
- 임시 `Debug.Log`는 작업이 끝나면 지운다. 진단용으로 남겨야 하면 이유와 제거 시점을 주석에 적고 보고한다.

## 8. 검증
- 컴파일 오류, null 처리, 경계값(첫·마지막 입력, 0개·최대 인원, 시간 경계)을 확인한다.
- 실제로 확인하지 않은 컴파일·빌드를 성공했다고 보고하지 않는다.
