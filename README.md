# 절차적 프로그래밍과 객체지향 프로그래밍 비교

## 1. 탐구 주제

C#을 활용한 절차적 프로그래밍과 객체지향 프로그래밍의 유지보수성 및 확장성 비교 분석

## 2. 탐구 목적

동일한 RPG 전투 시스템을 절차적 프로그래밍과 객체지향 프로그래밍으로 각각 구현하고, 기능을 추가하거나 수정하는 과정에서 두 방식의 차이를 비교·분석한다.

## 3. 개발 환경

- 프로그래밍 언어: C#
- 개발 환경: Visual Studio Code
- 실행 환경: .NET 8 SDK
- 버전 관리: Git, GitHub

### VS Code에서 실행하기

저장소 최상위 폴더를 열고 `Ctrl+Shift+P`에서 `Tasks: Run Task`를 실행한다. `절차적 RPG 실행` 또는 `객체지향 RPG 실행`을 선택하고 터미널에 직업, 몬스터, 행동의 번호를 차례로 입력한다.

같은 전투를 비교하려면 두 프로그램을 같은 .NET 환경에서 실행하고 동일한 난수 시드와 행동을 입력한다. 터미널에서 아래 명령을 하나씩 실행하면 시드가 14로 고정된다. 끝의 `-- 14`를 생략하면 매번 새 난수를 사용한다.

```shell
dotnet run --project ProgrammingComparison/ProceduralRPG -- 14
dotnet run --project ProgrammingComparison/ObjectOrientedRPG -- 14
```

시드 14로 궁수(`3`)와 오크(`2`)를 선택한 뒤 공격(`1`)을 6번 선택한다. .NET 8에서 두 버전 모두 네 번째 공격의 첫 화살이 약화와 치명타를 함께 적용받아 12의 피해를 준다. 여섯 번째 공격의 첫 화살로 오크를 쓰러뜨리며 궁수 체력은 28이 남는다.

## 4. 탐구 방법

1. 두 프로그램의 공통 기능 및 전투 규칙 설정
2. 절차적 프로그래밍 방식으로 구현
3. 객체지향 프로그래밍 방식으로 구현
4. 동일한 기능을 단계적으로 추가
5. 코드 변경량 및 구조적 차이 분석
6. 실험 결과 도출

## 5. 비교 항목

- 전체 코드 줄 수
- 추가 및 삭제된 코드 줄 수
- 코드 중복 정도
- 코드 수정 범위
- 재사용성
- 유지보수성
- 확장성

## 6. 실험 조건

프로그래밍 언어, 실행 환경, 구현 기능 및 전투 규칙을 동일하게 유지하고 프로그램의 설계 방식에 따른 차이를 비교한다.

### 직업과 몬스터

| 직업 | 최대 체력 | 한 턴의 기본 공격 |
|---|---:|---|
| 전사 | 100 | 검으로 15 |
| 마법사 | 80 | 화염구로 20 |
| 궁수 | 90 | 화살당 9, 최대 2발. 첫 화살로 처치하면 공격 종료 |

| 몬스터 | 최대 체력 | 공격 규칙 | 세 번째 공격마다 부여하는 상태이상 |
|---|---:|---|---|
| 고블린 | 80 | 단검으로 8 | 중독으로 3턴 동안 매 턴 피해 3 |
| 오크 | 100 | 기본 10, 남은 체력이 50 이하면 14 | 약화로 2턴 동안 공격력이 2/3로 감소. 소수점 이하 버림 |
| 드래곤 | 120 | 발톱으로 12, 세 번째 공격마다 화염으로 20 | 화상으로 2턴 동안 매 턴 피해 6 |

### 한 턴의 처리 순서

1. 공격, 방어, 회복 중 하나를 선택한다. 잘못된 입력은 턴을 소모하지 않는다.
2. 플레이어가 먼저 행동한다. 회복을 선택하면 체력이 최대치까지 20만큼 오르고 기존 상태이상이 해제된다. 몬스터가 쓰러지면 즉시 승리한다.
3. 기존 중독·화상 피해를 적용하고 상태이상의 남은 턴을 줄인다. 플레이어가 쓰러지면 몬스터의 반격 없이 전투가 끝난다.
4. 몬스터가 한 번 반격한다. 방어하면 직접 피해가 절반으로 줄고 새 상태이상을 막는다. 새로 걸린 효과는 다음 턴부터 적용한다.

### 치명타 확률

플레이어의 실제 타격마다 PRD 방식으로 치명타를 판정한다. 연속 실패 횟수를 `k`라 하면 다음 확률은 `min(1, (k + 1) × C)`이고 보정 상수 `C`는 0.05570404294978186이다. 치명타가 발생하면 피해가 2배가 되고 실패 횟수는 0으로 돌아간다. 궁수는 화살마다 판정한다.

첫 타격의 확률은 약 5.57%이고, 연속으로 충분히 많이 공격했을 때의 평균은 20%다. 전투마다 실패 횟수를 0에서 시작하므로 짧은 전투에서는 20%와 차이가 날 수 있다.

### 단계별 구현 기록

각 링크는 해당 기능을 구현한 커밋이다. 줄 수는 빈 줄과 주석을 포함해 각 프로젝트의 `Program.cs`만 계산했다. [3차 메뉴 줄바꿈 수정](https://github.com/songsw0921-png/CSharp-Programming-Comparison/commit/1848def3fb89763c72a86737b15305a4c11ffaba)은 두 버전에 공통으로 적용했다.

| 단계 | 절차적 | 객체지향 |
|---|---:|---:|
| 1차 기본 전투 | [109줄](https://github.com/songsw0921-png/CSharp-Programming-Comparison/commit/e04e03e3b63c43f9d69f3b738e2f265b682a06da) | [147줄](https://github.com/songsw0921-png/CSharp-Programming-Comparison/commit/b93096c9f72a46f42445c4ba059edf00453f09e5) |
| 2차 직업 선택 | [184줄](https://github.com/songsw0921-png/CSharp-Programming-Comparison/commit/4f1e4d8c7b019f76d5b800d401e8f599dc29a15c) | [230줄](https://github.com/songsw0921-png/CSharp-Programming-Comparison/commit/7ca7389c42d880d0391ba5ecbef92982fa54cd58) |
| 3차 몬스터 선택 | [273줄](https://github.com/songsw0921-png/CSharp-Programming-Comparison/commit/e159d3a588be5aade5f72e7c3ab04aa4228200a8) | [336줄](https://github.com/songsw0921-png/CSharp-Programming-Comparison/commit/76c83f49b069ccbc8fe47a8857edd202d78415ff) |
| 4차 PRD 치명타 | [305줄](https://github.com/songsw0921-png/CSharp-Programming-Comparison/commit/7a587601f7eb21535471e32a448f1de2dff9a0a6) | [367줄](https://github.com/songsw0921-png/CSharp-Programming-Comparison/commit/40832eb022bf7ea84541082063825188454ed5f1) |
| 5차 상태이상 | [389줄](https://github.com/songsw0921-png/CSharp-Programming-Comparison/commit/d55f41e8329b4a40f2499a5f6b307a4437b98cd1) | [484줄](https://github.com/songsw0921-png/CSharp-Programming-Comparison/commit/064de342806d144c7a08681cd0a3119fc75e3f56) |

## 7. 진행 상황

- [x] 탐구 주제 선정
- [x] 공통 요구사항 설정
- [x] 절차적 프로그래밍 구현
- [x] 객체지향 프로그래밍 구현
- [x] 기능 확장 실험
- [ ] 실험 결과 비교 및 분석
- [ ] 최종 탐구 보고서 작성

## 8. 프로젝트 목적 및 활용

고등학교 진로활동으로 두 프로그래밍 방식의 차이를 탐구하는 프로젝트다. 1차 전투 코드를 바탕으로 2차부터 5차까지의 기능을 구현하고, 두 버전의 동작을 비교·검증하는 과정에서 AI의 코드 작성 및 테스트 지원을 받았다.
