# AI 작업 지침

- 작업 전 `README.md`를 먼저 읽는다.
- 대상 게임은 RimWorld 1.7만 지원한다.
- 모드 루트의 `Build.bat`은 반드시 유지한다.
- C# 프로젝트와 소스는 `Source/`에 둔다. 실제 게임 모드 루트는 저장소 루트다.
- `Build.bat` 및 프로젝트 참조에 개인 PC의 드라이브 문자/절대경로를 하드코딩하지 않는다.
- RimWorld 1.7의 `Assembly-CSharp.dll`은 게임 루트에 있다. `_Data/Managed` 경로를 사용하지 않는다.
- Harmony 3.0 참조는 Workshop `2009463077/1.7/Assemblies/0Harmony.dll`을 기준으로 한다.
- `UnityEngine.CoreModule.dll`을 추가하지 않는다.
- 누락된 Pawn 참조 예외는 `BattleLogEntry_MeleeCombat` 또는 `BattleLogEntry_RangedFire`의 Pawn 참조에만 적용한다.
- 기존 참조가 존재하면 바닐라의 참조 해석을 그대로 실행한다.
- 전투 기록 비활성화는 `BattleLog.Add`만 차단하며 기존 기록/세이브 데이터를 삭제하지 않는다.
- 실제 빌드 또는 게임 테스트를 실행하지 않았다면 성공했다고 보고하지 않는다.
- 매 커밋마다 `CHANGELOG.txt`를 갱신한다.
