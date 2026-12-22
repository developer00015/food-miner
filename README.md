# Food Miner

**냉장고 속 재료와 소비기한을 관리하고, 요리법을 찾아 주는 앱**

냉장고에 재료를 등록하면 재료마다 요리법 버튼이 생기고, 버튼을 누르면 앱 안에서 바로 검색 결과를 볼 수 있습니다.

<p>
<img src="docs/images/memo.jpg" width="200" alt="장보기 메모">
<img src="docs/images/refrigerator.jpg" width="200" alt="나의 냉장고">
<img src="docs/images/diet.jpg" width="200" alt="오늘의 식단">
<img src="docs/images/recipe.jpg" width="200" alt="요리법 검색">
</p>

| 항목 | 내용 |
| --- | --- |
| 기간 | 2024.03.04 ~ 2024.06.17 |
| 인원 | 5명 |
| 과정 | 2학년 1학기 전공 팀 프로젝트 |
| 담당 역할 | PM, DB 구조, 메모 기능 |
| 기술 | App: C#, .NET 8, .NET MAUI<br>Database: Firebase Realtime Database, FireSharp |
| 주요 결과 | 장보기 메모, 재료와 소비기한 등록, 요리법 검색 기능 구현 |

## 담당 업무

- 메모, 냉장고, 식단 화면이 함께 쓰는 DB 구조와 저장 규칙 정의 ([`MemoClass.cs`](MemoClass.cs), [`RefrigeratorClass.cs`](RefrigeratorClass.cs))
- 메모 등록과 조회, 전체 삭제, 재료 보관 팁이 있는 메모 화면 구현 ([`MainPage.xaml.cs`](MainPage.xaml.cs))
- 통합 과정에서 기존 재료를 덮어쓰던 문제 수정 ([`My_Refrigerator_detail.xaml.cs`](My_Refrigerator_detail.xaml.cs))
- 5명의 업무 분담과 일정 관리, WBS와 위험관리계획서, 상세설계서 등 문서 7종 작성

## 주요 기능

<p><img src="docs/images/demo.gif" width="240" alt="앱 사용 흐름"></p>

- 장보기 메모 등록과 삭제, 재료 보관법과 분리배출 팁 안내
- 냉장고 재료의 이름과 소비기한 등록
- 등록한 재료마다 요리법 검색 버튼 자동 생성

## 시스템 아키텍처

![시스템 아키텍처](docs/images/architecture.png)

## 데이터 구조

```json
{
  "MemoDatabase":         {"0": {"Id": "0", "Memo": "콩나물"}},
  "RefrigeratorDatabase": {"0": {"Id": "0", "Name": "두부", "deadLine": "2024-06-26"}}
}
```

| 경로 | 필드 | 쓰는 화면 |
| --- | --- | --- |
| `MemoDatabase` | 번호, 메모 | 메모 |
| `RefrigeratorDatabase` | 번호, 재료 이름, 소비기한 | 나의 냉장고, 오늘의 식단 |

## 핵심 구현

### 1. 화면 간 저장 규칙 통일

냉장고 화면에서 등록한 재료를 식단 화면에서도 조회할 수 있도록 저장 경로, 번호, 날짜 형식을 통일했습니다.

### 2. 재료 덮어쓰기 문제 해결

저장할 번호를 앱 변수로 관리해, 앱을 다시 켜면 0번부터 저장하면서 기존 재료를 덮어썼습니다. 저장 직전에 DB에서 가장 큰 번호를 읽어 다음 번호를 정하도록 바꿨습니다. 빈 값 검사도 저장 전에 하도록 순서를 고쳤습니다.

## 검증 결과

단위 시험 13개 항목과 통합 시험 3개 시나리오를 모두 통과했습니다.

| 상황 | 결과 |
| --- | --- |
| 메모와 재료를 추가하고 앱을 다시 실행 | 기존 값과 새 값을 모두 유지 |
| 냉장고에 재료 등록 | 식단 화면에 요리법 버튼 생성 |
| 요리법 버튼 선택 | 앱 안에서 해당 재료의 검색 결과 표시 |

Android 기기에서 확인했습니다.

## 실행 방법

1. Visual Studio 2022에 .NET MAUI 워크로드를 설치하고, Firebase에서 Realtime Database를 만듭니다.
2. `MainPage.xaml.cs`, `My_Refrigerator_detail.xaml.cs`, `To_Diet.xaml.cs`의 `AuthSecret`과 `BasePath`를 바꿉니다.
3. `Food_Miner.csproj`를 열고 Android 에뮬레이터나 기기에서 실행합니다.

## 개선할 점

- 두 사람이 동시에 추가하면 같은 번호를 받아 한쪽이 덮어써집니다. Firebase `push` 키나 트랜잭션을 써야 합니다.
- 목록을 한 건씩 읽어 항목 수만큼 요청이 나갑니다. 전체를 한 번에 읽도록 바꿔야 합니다.

동시에 저장할 때 생기는 문제는 이후 [StockShield](https://github.com/stockshield/stockshield)와 [법인카드 정산·지급 시스템](https://github.com/card-settlement-team/corporate-card-settlement)에서 행 잠금과 UNIQUE 제약으로 해결했습니다.
