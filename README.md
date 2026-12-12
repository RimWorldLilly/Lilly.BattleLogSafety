# Lilly Battle Log Safety

RimWorld 1.7용 Harmony 패치 모드.

## 기능

1. **모든 BattleLogEntry 계열의 누락된 Pawn 참조 무시**
   - 특정 전투로그 클래스 목록에 의존하지 않고 현재 Scribe 부모의 런타임 클래스 이름이 `BattleLogEntry_`로 시작하는지 확인한다.
   - 따라서 바닐라 및 같은 명명 규칙을 따르는 모드 추가 BattleLogEntry 클래스도 자동으로 처리한다.
   - 참조 대상 Pawn이 실제로 없을 때만 해당 참조를 `null`로 처리하고 누락 참조 경고를 생략한다.
   - 참조가 존재하면 바닐라 해석 과정을 그대로 사용한다. 전투로그가 아닌 데이터의 Pawn 참조에는 개입하지 않는다.
   - 기본값: 켬.

   RimWorld 1.7 참조 소스에서 확인한 클래스:
   - `BattleLogEntry_AbilityUsed`
   - `BattleLogEntry_DamageTaken`
   - `BattleLogEntry_Event`
   - `BattleLogEntry_ExplosionImpact`
   - `BattleLogEntry_ItemUsed`
   - `BattleLogEntry_MeleeCombat`
   - `BattleLogEntry_RangedFire`
   - `BattleLogEntry_RangedImpact`
   - `BattleLogEntry_StateTransition`

2. **새 전투 로그 기록 중지**
   - `BattleLog.Add` 호출을 차단하여 새로운 전투 기록이 추가되지 않도록 한다.
   - 기존 세이브의 전투 기록을 삭제하지 않는다.
   - 기본값: 끔.

## 설치

1. 이 저장소를 `RimWorld/Mods/Lilly.BattleLogSafety`에 둔다.
2. `Build.bat`을 실행한다.
3. 생성된 `Assemblies/Lilly.BattleLogSafety.dll`을 확인한다.
4. 게임에서 모드를 활성화한다.

## 빌드 환경

- RimWorld 1.7
- .NET SDK 10
- Harmony 3.0
- `Assembly-CSharp.dll`, `UnityStubs.dll`: RimWorld 게임 루트
- Harmony: Steam Workshop `2009463077/1.7/Assemblies/0Harmony.dll`

모든 경로는 모드 폴더 기준 상대경로로 계산한다. `RimWorldWin64_Data/Managed` 및 `UnityEngine.CoreModule.dll`은 사용하지 않는다.

## 주의

이 패치는 누락된 Pawn 참조를 `null`로 처리하므로 해당 전투 기록의 이름 또는 대상 정보 일부가 표시되지 않을 수 있다. 세이브의 전투 기록을 복구하거나 삭제하는 기능은 아니다.

`BattleLog.Add` 차단은 모든 종류의 새 전투 로그 추가를 막는다. 기존 기록은 유지된다.
