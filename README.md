# Lilly Battle Log Safety

RimWorld 1.7용 Harmony 패치 모드.

## 기능

1. **전투 기록의 누락된 Pawn 참조 무시**
   - `BattleLogEntry_MeleeCombat`, `BattleLogEntry_RangedFire`, `BattleLogEntry_RangedImpact`가 현재 Scribe 부모인 상태에서 `Pawn` 참조를 해석할 때만 처리한다.
   - 참조 대상이 없으면 해당 참조를 `null`로 처리하고 `LoadedObjectDirectory`의 누락 참조 경고를 생략한다.
   - 존재하는 참조는 바닐라 해석 과정을 그대로 사용한다. 다른 종류의 참조 및 다른 저장 데이터의 Pawn 참조에는 개입하지 않는다.
   - 기본값: 켬.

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

이 패치는 근접전, 원거리 발사, 원거리 충격 전투 로그에 대한 누락된 Pawn 참조를 `null`로 대체한다. 해당 기록은 일부 이름/대상 정보를 표시하지 못할 수 있다. 이 기능은 세이브의 전투 기록을 복구하거나 삭제하는 기능이 아니라, 해당 참조 때문에 발생하는 경고를 제한적으로 무시하는 호환성 패치다.

`BattleLog.Add` 차단은 모든 종류의 새 전투 로그 추가를 막는다. 기존 기록은 유지된다.
