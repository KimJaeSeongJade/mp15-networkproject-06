---
name: my-work
description: 나에게 배정된 이슈와 내가 리뷰어로 지정된 PR을 모아 보여 주고, 무엇부터 할지 고르게 한다. "내 작업", "나한테 온 거", "할 일 뭐 있어" 같은 요청에 사용.
---

# 내 작업 확인

> 「이슈 관리」가 `GitHub`일 때 쓴다. 지시·승인 규칙은 `Docs/Conventions/discord.md` 3장을 따른다.

1. 조회 (읽기 전용):
   - 배정된 이슈: `gh issue list --assignee @me --state open --json number,title,labels,updatedAt`
   - 리뷰 요청된 PR: `gh pr list --search "review-requested:@me" --state open --json number,title,author,updatedAt`
   - 내가 연 PR 중 변경 요청을 받은 것: `gh pr list --author @me --state open --json number,title,reviewDecision`
2. 표로 보여 준다: 종류, 번호, 제목, 라벨, 마지막 갱신. 우선순위 라벨이 있으면 그 순서로, 없으면 오래된 순서로 정렬한다.
3. 다음 행동을 한 줄씩 제안한다: 이슈는 `/start-work <번호>`, 리뷰 요청은 `/review-pr <번호>`, 변경 요청은 해당 브랜치로 수정.
4. 주인이 고르기 전에는 작업을 시작하지 않는다. 이슈 상태·담당자를 바꾸지 않는다.
5. 아무것도 없으면 "배정된 작업 없음"으로 한 줄만 보고한다.

## 하지 않을 것
- 다른 사람에게 배정된 이슈를 가져와서 처리하기 (주인이 담당자를 바꾸라고 승인한 경우만 `/issue`로 바꾼다).
- 조회 결과를 근거 없이 요약해서 상태를 추측하기.
