---
name: merge
description: 머지 조건을 확인한 뒤 작업을 배포·통합 브랜치에 합치고 브랜치를 정리한다. PR 머지와 로컬 머지 모두. "머지해", "PR 합쳐", "main에 합쳐" 같은 요청에 사용.
---

# 머지

0. 「Claude의 머지」가 `금지`면 머지하지 않고 사용자가 직접 하도록 안내한다.

## A. PR 머지 (「main 반영 방식」이 PR)
1. 대상 PR: 번호를 모르면 `gh pr view`로 현재 브랜치의 PR을 찾는다.
2. 상태: `gh pr view <번호> --json state,baseRefName,headRefName,mergeable,reviewDecision,statusCheckRollup`
   - 리뷰: `APPROVED`여야 한다. 비어 있으면(리뷰 필수 설정 없음) 리뷰 없이 머지할지 묻는다. `CHANGES_REQUESTED`·`REVIEW_REQUIRED`면 멈춘다.
   - CI: 실패·진행 중인 체크가 없어야 한다. 체크가 없으면 "CI 없음"으로 보고한다.
   - 충돌: `MERGEABLE`이어야 한다. 충돌이면 `/sync`. `UNKNOWN`이면 잠시 뒤 다시 확인한다.
3. 머지 커밋 제목·지울 브랜치를 보여 주고 확인받는다 (요청 문장에 이미 있으면 그대로 진행).
4. `gh pr merge <번호> --merge` (「머지 방식」). 작업 PR이고 「머지된 작업 브랜치 삭제」가 `자동`이면 `--delete-branch`.
5. 로컬을 기준 브랜치로 옮기고 `git pull --ff-only`.

## B. 로컬 머지 (「main 반영 방식」이 로컬 머지)
1. 작업 브랜치가 커밋·push됐는지 확인한다. 미커밋 변경이 있으면 멈춘다.
2. `git fetch origin` 후 원격 배포 브랜치가 로컬보다 앞서 있으면 먼저 알린다.
3. 브랜치 전환이 안전하면: `git switch <배포 브랜치>` → `git merge --no-ff <작업 브랜치>`.
   - Unity 에디터가 프로젝트를 열고 있어 전환하면 파일이 바뀌는 경우: 체크아웃 없이 머지 커밋을 만들고(`git commit-tree` + `git update-ref`, 기준 값 확인 포함) 그 사실을 보고한다.
4. 충돌이 나면 `/sync` 3장 방식으로 처리한다.
5. push: 「커밋 후 자동 push」가 `예`이거나 사용자가 push를 요청했으면 배포 브랜치를 push한다. 아니면 push할지 묻는다.

## 정리 (공통)
- 작업 브랜치 삭제는 「머지된 작업 브랜치 삭제」를 따른다. `확인 후`면 묻고, 지울 때는 내용이 배포 브랜치에 들어갔는지 확인한 뒤 `git branch -d`(실패하면 이유 보고)와 `git push origin --delete <브랜치>`.
- 이슈: GitHub 이슈는 `closes #`로 닫혔는지 확인한다. 다른 도구는 Claude가 승인 없이 닫지 않는다. 이슈 키를 알려 준다.
- 보고: 머지 커밋, push 범위, 삭제한 브랜치, 이슈 상태.

## 하지 않을 것
- `--admin`으로 리뷰·CI 건너뛰기, `git branch -D`, squash·rebase 머지.
- 배포·통합 브랜치 삭제.
