# 블렌더 + Claude 설정 (각자 PC에서 1회)

스킬(`.claude/skills/blender-*`)은 저장소에 있어서 따로 설치하지 않는다. **Blender MCP만 각자 설치**한다.

## 1. 준비
- Blender: 팀이 정한 버전 (`blender-unity` 스킬 1장)
- Python 3.9 이상: `blender-*` 스킬 도구를 실행할 때 쓴다 (`python --version`으로 확인)
- uv: `winget install --id=astral-sh.uv -e` 후 터미널과 Claude 앱을 새로 연다 (PATH 반영)

## 2. Blender MCP 설치 (커뮤니티 제작: `mcp-for-blender`)
1. 블렌더를 한 번 실행하고 끈다 (사용자 설정 폴더가 생긴다).
2. 애드온 설치: `uvx mcp-for-blender install-addon`
   - "Could not find a Blender user addons directory"가 나오면 1번을 안 한 것이다.
3. 블렌더 → Edit → Preferences → Add-ons → **Interface: MCP for Blender** 체크
4. Claude Code에 등록 (모든 프로젝트, 텔레메트리 끔):
   `claude mcp add blender -s user -e DISABLE_TELEMETRY=true -- uvx mcp-for-blender`
5. 블렌더 3D 화면에서 `N` → **MCP for Blender** 탭 → **Start MCP Server**
6. Claude Code에서 **새 세션**을 연다. "블렌더에 큐브 하나 만들어 줘"로 확인한다.

## 3. 안전 규칙
- MCP는 블렌더 안에서 파이썬을 마음대로 실행한다. **작업 전에 `.blend`를 저장한다.**
- **Allow Remote Connections는 켜지 않는다.** 인증이 없어서 같은 네트워크의 누구나 블렌더를 조작할 수 있다.
- 외부 생성 서비스(Sketchfab, Hyper3D, Meshy 등)는 켜지 않는다. 필요하면 팀과 상의한다 (유료, 자료가 외부로 나감).
- 블렌더 작업을 안 할 때는 MCP 서버를 꺼 둔다 (Claude가 블렌더를 건드리지 못하게).
- 한 번에 MCP 서버 하나만 켠다.
