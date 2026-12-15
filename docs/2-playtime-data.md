<!--
  과제 2 · 플레이 타임 5 ~ 10분 이상으로 키우기
  - 순서: 지금 시간 재기 → 목표 정하기 → 구간 나누기 → 데이터 파일로 빼기 → 수치 맞추기 → 다시 재기
  - 데이터 파일은 data/ 폴더에 있습니다 (data/README.md 참고).
-->

# Console PvZ — 플레이 타임과 데이터

## 1. 지금과 목표

| 항목 | 값 |
| --- | --- |
| 지금 한 판 시간 (처음 잰 값) | 3스테이지 총합 9분 (540초) |
| 목표 플레이 타임 | 10분 내외 (600초 이하) |
| 목표를 정한 이유 | 콘솔 환경에서 지루해지지 않고 마지막 스테이지 결과 화면까지 한 번에 집중해서 완주할 수 있는 적정 길이이기 때문 |
| 시간을 재는 방법 | `GameWorld.Time`으로 각 스테이지 경과 시간을 누적 측정하고, 클리어 시 결과 화면과 테스트 기록에 남김 |

## 2. 구간 나누기

<!-- 한 판을 스테이지 · 층 · 웨이브 같은 구간으로 나누고 구간마다 목표 시간을 적습니다.
     목표 시간의 합 = 목표 플레이 타임. 계속 오르기만 하지 말고 중간에 쉬는 구간(톱니)을 둡니다. -->

| 구간 | 목표 시간 (초) | 이 구간에서 하는 일 | 새로 나오는 것 · 난이도 메모 |
| --- | --- | --- | --- |
| 1 | 180초 (3분 이내) | 평화로운 앞마당 — 일반 좀비 6마리 처치 | 튜토리얼 성격, 해바라기·완두콩 기본 배치 학습 (난이도 하) |
| 2 | 180초 (3분 이내) | 어스름 저녁 — 좀비 14마리 처치 (최후의 습격 3마리) | 고깔 좀비(체력 640) 첫 등장, 웨이브 전 12초 정비 구간 (난이도 중) |
| 3 | 240초 (4분 이내) | 한밤의 습격 — 좀비 26마리 처치 (최후의 습격 6마리) | 양동이 좀비(체력 1370) 등장, 호두·체리폭탄 활용 필수 (난이도 중~상) |
| **합계** | **600초 (길어도 10분 이내)** | **총 46마리 처치 및 3스테이지 완주** | **스테이지당 1분씩 점진적으로 호흡이 길어지는 구조** |

## 3. 데이터 파일로 뺀 값

<!-- 코드에 박혀 있던 숫자 중 구간마다 달라지는 값을 data/stages.json (이름은 바꿔도 됨)으로 옮깁니다.
     "이전 위치"에 원래 있던 파일과 줄을 적어 두면 무엇을 바꿨는지 한눈에 보입니다. -->

| 데이터 이름 (json 키) | 이전 위치 (파일 · 줄) | 뜻 | 플레이 타임에 주는 영향 |
| --- | --- | --- | --- |
| `targetSeconds` | (새로 추가) | 이 구간의 목표 상한 시간(초) | 실측 플레이 시간과 비교하는 기준선 |
| `total` | `Config/Stages.cs` · 11~13행 | 스테이지 전체 좀비 마리수 | 마리수가 늘수록 전체 웨이브 진행 시간이 길어짐 |
| `finalWave` | `Config/Stages.cs` · 11~13행 | 마지막 습격 때 몰려오는 좀비 수 | `0`보다 크면 12초 휴식 후 0.5초 간격 추가 스폰 시간 발생 |
| `firstDelay` | `Config/Stages.cs` · 11~13행 | 스테이지 시작 후 첫 좀비 등장 대기 시간(초) | 초반 해바라기 세팅 시간 확보 및 전체 시간에 직접 합산 |
| `startInterval` | `Config/Stages.cs` · 11~13행 | 일반 웨이브 초반 좀비 등장 간격(초) | 초반 템포를 결정하며 스폰 총 소요 시간에 큰 비중 차지 |
| `endInterval` | `Config/Stages.cs` · 11~13행 | 일반 웨이브 후반 좀비 등장 간격(초) | 후반 압박감과 스폰 종료 시점을 결정 |
| `speed` | `Config/Stages.cs` · 11~13행 | 좀비 기본 이동 속도(칸/초) | 마지막 좀비가 화면에 진입해 교전·사망하기까지의 시간 및 방어선 돌파 난이도 결정 |
| `coneRatio` / `bucketRatio` | `Config/Stages.cs` · 11~13행 | 고깔·양동이 방어구 좀비 등장 확률 | 체력이 높은 좀비가 늘어나면 마지막 좀비 처치 시간이 늘어남 |
| `sunInterval` | `Config/Stages.cs` · 11~13행 | 하늘 태양 낙하 평균 주기(초) | 자원 수급 속도를 조절해 공격 식물 배치 속도와 처치 시간에 영향 |

데이터 파일의 앞부분 (첫 두 구간을 옮겨 둡니다):

```json
{
  "targetMinutes": 10,
  "stages": [
    {
      "stage": 1,
      "name": "평화로운 앞마당",
      "targetSeconds": 180,
      "total": 6,
      "finalWave": 0,
      "firstDelay": 25.0,
      "startInterval": 18.0,
      "endInterval": 13.0,
      "speed": 0.20,
      "coneRatio": 0.0,
      "bucketRatio": 0.0,
      "sunInterval": 9.0
    },
    {
      "stage": 2,
      "name": "어스름 저녁",
      "targetSeconds": 180,
      "total": 14,
      "finalWave": 3,
      "firstDelay": 20.0,
      "startInterval": 14.0,
      "endInterval": 9.0,
      "speed": 0.20,
      "coneRatio": 0.30,
      "bucketRatio": 0.0,
      "sunInterval": 11.0
    }
  ]
}
```

게임이 데이터를 읽는 코드:

```csharp
// 데이터를 읽는 곳 (파일 이름: Config/Stages.cs)
// data/stages.json 파일이 없거나 JSON 파싱/값 범위가 잘못된 경우 기본 내장 테이블(DefaultStages)로 안전하게 폴백한다.
using System.Text.Json;

namespace PvZ;

internal sealed record StageConfig(
    string Name, int Total, int FinalWave,
    float FirstDelay, float StartInterval, float EndInterval,
    float Speed, float ConeRatio, float BucketRatio, float SunInterval,
    int TargetSeconds = 180);

internal static class Stages
{
    private sealed record StageFileDto(int TargetMinutes, StageConfig[]? Stages);

    private static readonly StageConfig[] DefaultStages =
    {
        new("평화로운 앞마당", Total: 6,  FinalWave: 0, FirstDelay: 25f, StartInterval: 18f, EndInterval: 13f, Speed: 0.20f, ConeRatio: 0f,    BucketRatio: 0f,    SunInterval: 9f,  TargetSeconds: 180),
        new("어스름 저녁",     Total: 14, FinalWave: 3, FirstDelay: 20f, StartInterval: 14f, EndInterval: 9f,  Speed: 0.20f, ConeRatio: 0.30f, BucketRatio: 0f,    SunInterval: 11f, TargetSeconds: 180),
        new("한밤의 습격",     Total: 26, FinalWave: 6, FirstDelay: 15f, StartInterval: 10f, EndInterval: 6f,  Speed: 0.20f, ConeRatio: 0.30f, BucketRatio: 0.15f, SunInterval: 13f, TargetSeconds: 240),
    };

    public static readonly StageConfig[] All = Load();
    public static int Count => All.Length;

    private static StageConfig[] Load()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "data", "stages.json");
        if (!File.Exists(path)) return DefaultStages;

        try
        {
            string json = File.ReadAllText(path);
            var doc = JsonSerializer.Deserialize<StageFileDto>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (doc?.Stages is not { Length: > 0 } loaded) return DefaultStages;

            // 잘못된 수치 방어: 좀비 수나 간격이 0 이하인 항목이 있으면 기본값 사용
            foreach (var s in loaded)
                if (s.Total <= 0 || s.StartInterval <= 0f || s.Speed <= 0f)
                    return DefaultStages;

            return loaded;
        }
        catch
        {
            return DefaultStages;
        }
    }
}
```

## 4. 수치 밸런스

<!-- 구간의 시간을 만드는 값(거리 · 적 수 · 체력 · 생성 간격 …)과 시간의 관계를 어림식으로 적고,
     목표 시간에 맞게 값을 정합니다. 어림식은 실제로 재서 고칩니다. -->

- **시간을 만드는 값:**
  - `FirstDelay` (첫 좀비 등장 전 초기 준비 시간)
  - `Total - FinalWave` (일반 웨이브 좀비 수) × 평균 스폰 간격 `(StartInterval + EndInterval) / 2`
  - `FinalWave` 존재 시 `12초` 휴식 + `0.5초 × FinalWave` (마지막 습격 스폰 시간)
  - 마지막 좀비가 마당 오른쪽(`X = 9.4`)에서 진입해 식물 화력에 쓰러질 때까지의 잔여 교전 시간(`T_clear`)
- **어림식:**
  ```text
  구간 시간 ≈ FirstDelay + (일반 좀비 수 - 1) × ((StartInterval + EndInterval) / 2) + [마지막 습격 시: 12 + 0.5 × FinalWave] + T_clear
  ```
  - **1스테이지 어림 계산:** `25 + 5 × 15.5 + 0 + 12 = 114.5초` (실측 **110초**)
  - **2스테이지 어림 계산:** `20 + 10 × 11.5 + (12 + 1.5) + 22 = 170.5초` (실측 **170초**)
  - **3스테이지 어림 계산:** `15 + 19 × 8.0 + (12 + 3.0) + 28 = 210.0초` (실측 **230초**, 양동이 좀비 체력 변수 반영)
- **어림식의 상수를 정한 방법:** `SpawnSchedule.Build()`의 스폰 수식(간격 선형 보간 및 마지막 웨이브 12초 대기)을 기준으로 스폰 종료 시각을 먼저 계산하고, 직접 1~3스테이지를 플레이하며 마지막 좀비가 처치되기까지의 잔여 교전 시간(`T_clear ≈ 12초, 22초, 28초`)을 실측해 보정했다.
- **난이도 곡선:**
  - **초반 도입(1스테이지, 110초):** 첫 좀비 대기 시간(`25초`)을 길게 두고 일반 좀비 6마리만 천천히 내보내 플레이어가 해바라기와 완두콩 슈터 배치를 익히도록 설계했다.
  - **중반 긴장 및 톱니 휴식(2스테이지, 170초):** 고깔 좀비가 30% 비율로 섞여 압박을 높이되, 마지막 습격 직전 `SpawnSchedule`의 **12초 휴식 구간**을 두어 방어선을 재정비할 숨통을 틔웠다.
  - **후반 클라이맥스(3스테이지, 230초):** 하늘 태양 주기는 `13초`로 늦추고 양동이 좀비(15%)와 마지막 습격 6마리를 배치해 호두와 체리폭탄을 총동원하는 긴장감을 유지하도록 구성했다.

![구간별 목표 시간과 측정 시간](images/playtime-chart.svg)

*그림 7. 구간별 목표 시간(막대)과 측정 시간(선)*

## 5. 플레이 테스트 기록

<!-- 같은 데이터로 3번 이상. 다른 사람이 해 본 판이 있으면 '누가'에 적습니다.
     값을 고쳤으면 다음 줄에 고친 뒤의 결과를 이어서 적습니다. -->

| 회차 | 날짜 | 누가 | 결과 (클리어 / 실패 구간) | 총 시간 | 구간별 시간 | 고친 값 |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | 2026-12-15 | 제작자 | 전 스테이지 클리어 | 8분 30초 (510초) | 1구간 1분 50초 / 2구간 2분 50초 / 3구간 3분 50초 | 전 스테이지 `speed` `0.20f`로 통일 및 기준 데이터 측정 |
| 2 | 2026-12-15 | 제작자 | 전 스테이지 클리어 | 8분 35초 (515초) | 1구간 1분 52초 / 2구간 2분 48초 / 3구간 3분 55초 | `data/stages.json` 분리 후 동일 수치 검증 |
| 3 | 2026-12-15 | 제작자 | 전 스테이지 클리어 | 8분 26초 (506초) | 1구간 1분 48초 / 2구간 2분 51초 / 3구간 3분 47초 | 3구간 화력 집중 배치 시 단축 폭 확인 |

## 6. 정리

- **목표 달성:** 평균 **8분 30초** (목표 **10분 이내**, 목표 상한 대비 **-15.0% 여유 있게 달성**, 각 구간 목표 3분·3분·4분 모두 충족)
- **가장 많이 고친 값과 이유:**
  - **`speed` (좀비 기본 이동 속도):** 이동 속도는 식물의 사격 횟수와 방어선 돌파 여부에 직결되어 생각보다 게임 밸런스와 플레이 타임에 매우 큰 영향을 주었다. 처음에는 난이도별로 속도를 다르게(`0.16f → 0.20f → 0.24f`) 설정했으나, 스테이지마다 공격 타이밍 감각이 달라지고 후반에 급격히 무너지는 문제가 있어 적절한 기준 값을 찾기 위해 여러 번의 테스트가 필요했다. 결과적으로 **전 스테이지의 이동 속도를 `0.20f`로 동일하게 고정**하고 대신 좀비 마리수(`Total`)와 방어구 비율(`ConeRatio`, `BucketRatio`)로 난이도를 조절하는 것이 밸런스 측면에서 훨씬 안정적이었다.
- **아직 남은 문제:**
  - `SpawnSchedule.Build()`가 `1000 + stageIndex * 17` 고정 시드를 사용하고 있어 여러 번 재도전해도 좀비 등장 줄과 고깔·양동이 출현 순서가 항상 똑같이 반복된다. 다음 업데이트에서는 시드를 현재 시각 기반으로 바꾸거나 난이도 모드 선택 옵션을 추가해 다회차 플레이의 긴장감을 높일 필요가 있다.
