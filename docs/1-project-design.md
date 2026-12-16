<!--
  과제 1 · 개인 프로젝트 설계 문서
  - 평가 순서: 1 게임 화면 → 2 클래스 설계도 → 3 자료구조 → 4 알고리즘
  - ( ) 안의 안내 문장과 빈칸을 채우고, 다 쓰면 안내 문장은 지웁니다.
  - 그림은 images 폴더의 같은 이름 PNG를 바꿔 넣으면 그대로 보입니다.
  - 이런 주석은 미리보기에 보이지 않습니다. 다 쓴 뒤 지워도 됩니다.
-->

# (게임 제목) — 개인 프로젝트 설계 문서

| 항목 | 내용 |
| --- | --- |
| 게임 제목 | Plants vs Zombies |
| 제작자 | 최창규 |
| 장르 | 디펜스 |
| 개발 환경 | Visual Studio 2022 · .NET 9.0 · C# 콘솔 앱 |
| 저장소 주소 | https://github.com/changgyu359/Project-Subject |
| 작성 날짜 | 2026-12-15 |

> **한 줄 소개:** (플레이어가 이 게임에서 반복하는 일과 목표를 한 문장으로)

### 조작법

| 키 | 하는 일 |
| --- | --- |
| wasd or 방향키| 보드 칸 이동 |
| 1~3 | 식물 선택 |
| 스페이스바 or 엔터 | 식물 심기 |
| C | 식물 제거 |
| P | 일시 정지 |

---

## 1. 게임 화면

### 1-1. 화면

![게임 화면](images/game-screen.png)

*그림 1. 메인 게임 장면 · 직접 캡처*

<!-- 플레이어 · 적 · 점수(HUD) 같은 요소가 한 화면에 다 보이는 장면을 고릅니다.
     장면이 더 필요하면 game-screen-2.png처럼 파일을 추가하고 위 줄을 복사합니다 (예: 타이틀, 결과 화면). -->

### 1-2. 화면 요소

<!-- 화면에 보이는 것마다 한 줄씩. '바뀌는 값'은 게임이 기억해야 하는 상태입니다.
     마지막 열의 클래스 이름은 2장 클래스 설계도와 똑같이 씁니다. -->

| 화면 요소 (글자 · 색) | 하는 일 | 바뀌는 값 (상태) | 맡는 클래스 |
| :--- | :--- | :--- | :--- |
| **스테이지 1/3** (흰색 글자) | 현재 진행 중인 스테이지와 전체 스테이지 수를 상단 HUD에 표시 | `GameWorld.StageIndex` (`0` → `1` → `2`) | `HudView`, `GameWorld`, `Stages` |
| **태양 325** (노란색 / 부족 경고 시 빨간색) | 보유 중인 태양 자원을 표시하고, 부족 시 빨간색으로 경고 | `SunBank.Amount` (수집·생산 시 증가, 심기 시 차감), `SunBank.WarnTimer` | `HudView`, `SunBank` |
| **처치 1/6** (하늘색 글자) | 현재 스테이지의 좀비 처치 수와 전체 등장 수를 표시 | `ZombieHorde.Killed` (`0` → `Stage.Total`) | `HudView`, `ZombieHorde`, `StageConfig` |
| **식물 카드 1~4** (`1 완두콩 슈터` 등, 선택 시 노란 배경, 구매 가능 여부에 따라 흰색/회색) | 심을 수 있는 식물 종류와 비용을 보여주고 현재 선택된 슬롯을 강조 | `PlayerController.Selected` (`PlantKind`), `SunBank.Amount`에 따른 구매 가능 여부 | `HudView`, `PlayerController`, `PlantCatalog`, `PlantDef` |
| **9×5 잔디 격자** (짙은 초록 `LawnA` / 연한 초록 `LawnB` 체크무늬) | 식물을 심고 좀비가 이동하는 마당 칸을 구분하여 렌더링 | `Lawn._grid[row, col]` (`Plant?` 배치·제거 상태) | `BoardView`, `BoardLayout`, `Lawn`, `GridMetrics`, `Palette` |
| **커서 테두리 `┌ ┐ └ ┘` 및 반투명 미리보기** (노란색 모서리 / 연초록·붉은색 미리보기) | 현재 선택된 칸 위치를 표시하고, 빈 칸일 경우 심을 식물 미리보기를 출력 | `PlayerCursor.Row`, `PlayerCursor.Col` | `BoardView`, `PlayerCursor`, `PlayerController`, `PlantDef` |
| **완두콩 슈터 `( o o )>`** (연두색 ASCII 아트) | 같은 줄 오른쪽에 좀비가 있으면 일정 간격으로 완두콩을 발사 | `Plant.Timer`, `Plant.Hp`, `Plant.Hurt` (피격 시 분홍색 점멸) | `Peashooter`, `PlantArt`, `BoardView` |
| **해바라기 `-( oo )-`** (노란색 꽃잎 ASCII 아트) | 일정 시간마다 태양(`+25`)을 생산하여 보유 자원에 추가 | `Plant.Timer` (`15f` 주기), `SunBank.Amount` | `Sunflower`, `PlantArt`, `Effects`, `BoardView` |
| **좀비 `(oo)` / `/\|##\|\\`** (연녹색 머리 · 회청색 몸통) | 오른쪽에서 왼쪽 집 방향으로 이동하며, 앞 칸에 식물이 있으면 멈춰서 공격 | `Zombie.X` (좌표 감소), `Zombie.Hp`, `Zombie.Eating`, `Zombie.Phase`, `Zombie.Hurt` | `Zombie` (`NormalZombie` 등), `ZombieHorde`, `ZombieArt`, `BoardView` |
| **하늘 태양 `\\\|/ -O- /\|\\`** (밝은 노란색 ASCII 아트) | 하늘에서 지정된 칸으로 떨어져 착지하며, 커서를 올리면 수집됨 | `SkySun.Y` (낙하 좌표), `SkySun.Landed`, `SkySun.Life` (소멸 타이머) | `SkySun`, `SkySunField`, `SunArt`, `BoardView` |
| **하단 조작 안내문** (`1~4 식물 선택 ...` 회색 / `하늘에서 떨어진...` 노란색) | 플레이어에게 조작 키와 태양 수집 방법을 안내 | 고정 안내 텍스트 (화면 하단 출력) | `HudView` |

### 1-3. 게임 규칙

<!-- 코드로 옮길 수 있게 "언제 → 무엇이 → 어떻게"로 씁니다. 이기는 조건 · 지는 조건은 꼭 넣습니다. -->

- **이기는 조건: 좀비의 처치 수를 달성** 
- **지는 조건: 좀비가 마당을 넘어 레인의 제일 왼쪽까지 도달** 
- 태양을 사용해서 식물을 심을 수 있음, 태양은 일정 주기마다 하늘에서 떨어지며 해바라기를 통해서도 획득 가능
- 식물은 다가오는 좀비들을 공격해서 처치하고 좀비들은 근접한 식물들을 먹어 처치할 수 있음

### 1-4. 장면 흐름

<!-- 타이틀 → 게임 → 결과처럼 장면이 바뀌는 순서와 그 때 누르는 키. -->

```text
(타이틀) --Enter--> (게임) --조건--> (결과) --R--> (게임)
```

---

## 2. 클래스 설계도

### 2-1. 클래스 다이어그램

![클래스 설계도](images/class-diagram.svg)

*그림 2. (게임 제목) 클래스 설계도 · 그린 도구: (draw.io / PowerPoint / 손그림 사진 등)*

<!--
  UML 표기법 (README.md 아래쪽 표 참고)
  - 상자: 위 칸 = 클래스 이름, 가운데 칸 = 필드, 아래 칸 = 메서드
  - + public, - private, # protected
  - 실선 + 빈 삼각형 = 상속, 점선 + 빈 삼각형 = 인터페이스 구현
  - 검은 마름모 = 포함, 실선 화살표 = 연관, 점선 화살표 = 사용 · 생성
  - 모든 클래스를 그리지 않아도 됩니다. 게임 규칙을 맡은 클래스를 중심으로 그립니다.
-->

### 2-2. 클래스 설명

## 1. Root (게임 진입 및 조율)

| 클래스 | 종류 | 가진 것 (필드) | 하는 것 (메서드) | 이렇게 나눈 이유 |
| :--- | :--- | :--- | :--- | :--- |
| **`PvzScene`** | `sealed class` (`IGameScene` 구현) | `_layout`, `_world`, `_player`, `_board`, `_hud` | `Initialize`, `UpdateUi`, `UpdateWorld`, `Render`, `StartStage`, `UpdateEndScreen` | 콘솔 엔진과 게임 도메인 사이의 얇은 어댑터 역할을 맡아 입력·규칙·렌더링 객체의 실행 순서만 조율하기 위함 |

---

## 2. Input (사용자 입력 처리)

| 클래스 | 종류 | 가진 것 (필드) | 하는 것 (메서드) | 이렇게 나눈 이유 |
| :--- | :--- | :--- | :--- | :--- |
| **`PlayerController`** | `sealed class` | `SlotKeys`, `RepeatDelay`, `RepeatInterval`, `_world`, `Selected` | `Reset`, `Update`, `TryPlant`, `Reject` | 키보드 입력 해석과 식물 심기 유효성 검증(빈 칸·태양 잔액)을 `GameWorld` 및 렌더링 로직과 분리하기 위함 |

---

## 3. World (게임 상태 및 도메인 시스템)

| 클래스 | 종류 | 가진 것 (필드) | 하는 것 (메서드) | 이렇게 나눈 이유 |
| :--- | :--- | :--- | :--- | :--- |
| **`GameWorld`** | `sealed class` | `Juice`, `Rng`, `Fx`, `Lawn`, `Cursor`, `Sun`, `Horde`, `Peas`, `SkySuns`, `Blasts`, `Banner`, `State`, `StageIndex`, `Stage`, `Time`, `EndTimer`, `IsLastStage` | `StartStage`, `Update`, `Explode`, `SpawnDueZombies`, `UpdatePlants`, `UpdateZombies`, `UpdateBlasts`, `CheckStageComplete` | 한 판의 모든 게임 상태와 하위 매니저들을 소유하고 프레임 갱신 순서를 통제하는 핵심 도메인 허브 역할 |
| **`Lawn`** | `sealed class` | `_grid` (`Plant?[5, 9]`) | `this[row, col]`, `IsEmpty`, `Place`, `Remove`, `Clear`, `Plants` | 9×5 격자 배열의 식물 배치·조회·삭제 책임만 캡슐화하여 2차원 배열 직접 접근을 막기 위함 |
| **`ZombieHorde`** | `sealed class` | `_zombies`, `_fx`, `Items`, `Count`, `Killed` | `Clear`, `Add`, `Kill`, `HasTargetFor`, `FirstHitBy`, `KillInArea`, `UpdateAll` | 마당 위 좀비 컬렉션의 일괄 갱신, 피격 판정 탐색, 3×3 범위 처치, 처치 수 집계를 전담하기 위함 |
| **`PeaField`** | `sealed class` | `_peas`, `Items` | `Clear`, `Fire`, `Update` | 발사된 완두콩 투사체들의 이동, 화면 이탈 제거, 좀비 충돌 처리를 일괄 관리하기 위함 |
| **`SkySunField`** | `sealed class` | `_suns`, `_rng`, `_bank`, `_cursor`, `_fx`, `_timer`, `Items` | `Reset`, `Update`, `TrySpawn` | 하늘 태양의 주기적 생성, 낙하 갱신, 커서 위치 기반 자동 수집 로직을 독립된 시스템으로 분리하기 위함 |
| **`SpawnSchedule`** | `sealed class` | `_entries`, `_bag`, `_rng`, `_cfg`, `_next`, `IsExhausted` | `Build`, `TryTakeDue`, `NextRow`, `RollKind` | 스테이지 시드 기반 좀비 등장 시간표 생성과 셔플 백(가방) 방식의 줄 배정을 전담하기 위함 |
| **`SunBank`** | `sealed class` | `Amount`, `WarnTimer`, `IsWarning` | `Reset`, `CanAfford`, `Add`, `Spend`, `Warn`, `Tick` | 보유 태양 자원의 증감 계산과 잔액 부족 경고 타이머 상태를 안전하게 캡슐화하기 위함 |
| **`PlayerCursor`** | `sealed class` | `Row`, `Col` | `Reset`, `MoveLeft`, `MoveRight`, `MoveUp`, `MoveDown` | 마당 경계(`0~4`, `0~8`)를 벗어나지 않도록 커서 좌표 이동 규칙만 전담하기 위함 |
| **`Banner`** | `sealed class` | `Text`, `Color`, `Timer`, `IsVisible` | `Show`, `Tick` | 스테이지 시작·마지막 웨이브 등 중앙 알림 문구와 노출 잔여 시간을 독립적으로 관리하기 위함 |
| **`Effects`** | `sealed class` | `_juice`, `_layout` | `Warn`, `PlantPlaced`, `Explosion`, `ZombieKilled`, `PlantEaten`, `PeaHit`, `SunflowerSun`, `SkySunCollected`, `FinalWaveWarning`, `GameOver`, `StageCleared` | 게임 로직 곳곳에 흩어지기 쉬운 파티클·플로팅 텍스트·화면 흔들림 연출 호출을 한곳에 모으기 위함 |

---

## 4. Entities (게임 월드 내 개별 객체)

| 클래스 | 종류 | 가진 것 (필드) | 하는 것 (메서드) | 이렇게 나눈 이유 |
| :--- | :--- | :--- | :--- | :--- |
| **`Plant`** | `abstract class` | `Timer`, `Hp`, `MaxHp`, `Hurt`, `HpRatio`, `IsDead`, `Sprite` | `TakeBite`, `Update`, `Act` (추상) | 모든 식물의 공통 체력·피격 깜빡임·갱신 주기를 정의하고 고유 행동은 하위 클래스가 구현하게 하기 위함 |
| **`Peashooter`** | `sealed class` (`Plant` 상속) | `Sprite` | `Act` | 같은 줄 전방에 좀비가 감지될 때만 완두콩을 발사하는 공격형 식물 행동을 구현하기 위함 |
| **`Sunflower`** | `sealed class` (`Plant` 상속) | `Sprite` | `Act` | 일정 주기마다 태양 자원을 생산하고 연출을 호출하는 자원형 식물 행동을 구현하기 위함 |
| **`Wallnut`** | `sealed class` (`Plant` 상속) | `Sprite` | `Act` | 별도 공격 없이 높은 체력으로 버티며, 체력 비율(66%/33%)에 따라 외형 스프라이트를 바꾸기 위함 |
| **`Zombie`** | `abstract class` | `Row`, `X`, `Hp`, `MaxHp`, `Speed`, `Hurt`, `Phase`, `Eating`, `Armor`, `HasArmor`, `IsDead` | `TakeHit`, `Update` | 좀비의 공통 이동, 방어구 파손 판정, 앞 칸 식물 갉아먹기 및 집 도달 체크 로직을 통합하기 위함 |
| **`NormalZombie`** | `sealed class` (`Zombie` 상속) | 기본 `MaxHp = 270f` | 생성자 (`NormalZombie`) | 방어구 없는 기본형 좀비의 스탯을 정의하기 위함 |
| **`ConeZombie`** | `sealed class` (`Zombie` 상속) | `Cone` (`ZombieArmor`), `MaxHp = 640f` | `Armor` 오버라이드 | 고깔 방어구 외형과 추가 내구도를 가진 변종 좀비를 다형성으로 확장하기 위함 |
| **`BucketZombie`** | `sealed class` (`Zombie` 상속) | `Bucket` (`ZombieArmor`), `MaxHp = 1370f` | `Armor` 오버라이드 | 양동이 방어구 외형과 높은 내구도를 가진 중장갑 좀비를 다형성으로 확장하기 위함 |
| **`ZombieFactory`** | `static class` | 없음 | `Create` | `ZombieKind`에 따른 객체 생성과 난수(속도·애니메이션 위상) 추출 순서를 일관되게 캡슐화하기 위함 |
| **`ZombieArmor`** | `readonly record struct` | `Head`, `Color` | 없음 (값 객체) | 방어구의 머리 문자열과 색상을 불변 값 타입으로 묶어 좀비와 아트 렌더러 간에 가볍게 전달하기 위함 |
| **`Pea`** | `sealed class` | `Row`, `X`, `IsOutOfBounds` | `Advance`, `Hits` | 개별 완두콩의 전진 이동과 좀비 히트박스 충돌 판정을 캡슐화하기 위함 |
| **`Blast`** | `sealed class` | `Row`, `Col`, `Life`, `IsExpired`, `Remaining` | `Update` | 체리폭탄 폭발 후 3×3 영역 시각 효과의 지속 시간과 진행도를 관리하기 위함 |
| **`SkySun`** | `sealed class` | `Row`, `Col`, `Y`, `Life`, `Landed` | `Update` | 하늘 태양 한 개의 낙하 좌표와 착지 후 소멸 카운트다운 상태를 캡슐화하기 위함 |
| **`SpawnEntry`** | `readonly record struct` | `Time`, `Kind`, `Row`, `Final` | 없음 (값 객체) | 예약된 좀비 1마리의 등장 시각·종류·줄·마지막 웨이브 여부를 담는 불변 데이터 레코드 |

---

## 5. Config (식물 카드 정의 및 스테이지 데이터)

| 클래스 | 종류 | 가진 것 (필드) | 하는 것 (메서드) | 이렇게 나눈 이유 |
| :--- | :--- | :--- | :--- | :--- |
| **`PlantDef`** | `abstract class` | `Kind`, `Name`, `Cost`, `Hp`, `Preview` | `PlaceAt` (추상) | 상단 카드 UI 데이터(이름·비용·미리보기)와 마당 배치 동작을 하나로 묶어 `switch` 분기를 제거하기 위함 |
| **`StandingPlantDef`** | `abstract class` (`PlantDef` 상속) | 없음 | `CreatePlant` (추상), `PlaceAt` | 칸에 설치되어 남는 식물들의 공통 배치 절차(`Lawn.Place` + 이펙트)를 템플릿 메서드로 묶기 위함 |
| **`PeashooterDef`** | `sealed class` (`StandingPlantDef` 상속) | `Preview` | `CreatePlant` | 완두콩 슈터 카드 정보(100 태양)와 `Peashooter` 인스턴스 생성 규칙을 캡슐화하기 위함 |
| **`SunflowerDef`** | `sealed class` (`StandingPlantDef` 상속) | `Preview` | `CreatePlant` | 해바라기 카드 정보(50 태양)와 `Sunflower` 인스턴스 생성 규칙을 캡슐화하기 위함 |
| **`WallnutDef`** | `sealed class` (`StandingPlantDef` 상속) | `Preview` | `CreatePlant` | 호두 카드 정보(50 태양)와 `Wallnut` 인스턴스 생성 규칙을 캡슐화하기 위함 |
| **`CherryBombDef`** | `sealed class` (`PlantDef` 상속) | `Preview` | `PlaceAt` | 칸에 남지 않고 즉시 3×3 폭발(`world.Explode`)을 일으키는 일회성 식물 특성을 다형성으로 처리하기 위함 |
| **`PlantCatalog`** | `static class` | `All` (`PlantDef[]`) | `Get` | 슬롯 순서(1~4번 키)와 `PlantKind` 열거형으로 식물 정의를 빠르게 조회하는 단일 목록을 제공하기 위함 |
| **`StageConfig`** | `sealed record` | `Name`, `Total`, `FinalWave`, `FirstDelay`, `StartInterval`, `EndInterval`, `Speed`, `ConeRatio`, `BucketRatio`, `SunInterval` | 없음 (불변 레코드) | 각 스테이지의 난이도 파라미터를 한 줄의 불변 데이터 레코드로 선언적으로 정의하기 위함 |
| **`Stages`** | `static class` | `All` (`StageConfig[]`), `Count` | 없음 | 전체 스테이지(1~3단계) 구성표를 중앙에서 관리하고 조회하기 위함 |

---

## 6. View (화면 배치 및 콘솔 렌더링)

| 클래스 | 종류 | 가진 것 (필드) | 하는 것 (메서드) | 이렇게 나눈 이유 |
| :--- | :--- | :--- | :--- | :--- |
| **`BoardLayout`** | `sealed class` | `Bx`, `Ox`, `Oy` | `UpdateOrigin`, `ApplyShake`, `ToJuice` | 터미널 가로 중앙 정렬, 카메라 흔들림 오프셋, 격자↔파티클 좌표 변환을 공통으로 제공하기 위함 |
| **`BoardView`** | `sealed class` | `_layout`, `_world`, `_flash` | `Render`, `BgAt`, `CellBg`, `CellX`, `CellY`, `DrawSprite`, `DrawLawn`, `DrawPlants`, `DrawZombies`, `DrawPeas`, `DrawBlasts`, `DrawSkySuns`, `DrawCursor` | 9×5 마당과 그 위의 모든 엔티티·커서·이펙트를 콘솔 버퍼에 그리는 책임을 전담하기 위함 |
| **`HudView`** | `sealed class` | `_layout`, `_world` | `Render`, `DrawHud`, `DrawCard`, `DrawFooter`, `DrawBox`, `DrawBannerAndOverlays` | 상단 상태바, 식물 선택 카드, 하단 조작 안내, 중앙 배너 및 승패 오버레이 출력을 전담하기 위함 |
| **`Canvas`** | `static class` | 없음 | `Fill`, `Mix` | 사각형 배경 채우기와 RGB 색상 보간 등 여러 View에서 재사용되는 저수준 그리기 유틸리티를 모으기 위함 |
| **`Palette`** | `static class` | `LawnA`, `LawnB`, `HudBg`, `Pea`, `PlantHurt`, `PlantPuff`, `ZombieGore`, `PlantGore`, `Fire`, `OverlayBg` | 없음 | 게임 전반의 UI·엔티티·이펙트 RGB 색상 팔레트를 한곳에서 일관되게 관리하기 위함 |

---

## 7. Art (ASCII 스프라이트 데이터 및 조합)

| 클래스 | 종류 | 가진 것 (필드) | 하는 것 (메서드) | 이렇게 나눈 이유 |
| :--- | :--- | :--- | :--- | :--- |
| **`Seg`** | `readonly record struct` | `T` (문자열), `C` (RGB 색) | 없음 (값 객체) | ASCII 스프라이트의 한 줄 텍스트와 전경색을 묶어 표현하는 최소 렌더링 데이터 단위 |
| **`PlantArt`** | `static class` | `Peashooter`, `Sunflower`, `CherryBomb`, `WalnutFull`, `WalnutCracked`, `WalnutBroken` | 없음 | 식물별 정적 ASCII 스프라이트 배열을 렌더링 로직(`BoardView`)과 분리해 보관하기 위함 |
| **`ZombieArt`** | `static class` | `Skin`, `BodyColor`, `LegColor` | `Compose` | 좀비의 방어구 보유 여부·식사 상태·걷기 애니메이션 프레임에 따라 동적으로 스프라이트를 조립하기 위함 |
| **`SunArt`** | `static class` | `SkySun` | 없음 | 하늘에서 떨어지는 태양의 ASCII 스프라이트 데이터를 분리해 보관하기 위함 |

---

## 8. Core (공통 상수 및 열거형)

| 클래스 | 종류 | 가진 것 (필드) | 하는 것 (메서드) | 이렇게 나눈 이유 |
| :--- | :--- | :--- | :--- | :--- |
| **`Balance`** | `static class` | `StartSun`, `PeaDamage`, `PeaInterval`, `ZombieDps`, `ArmorBreakHp` 등 25개 상수 | 없음 | 게임 밸런스 수치를 코드 로직에서 분리하여 한곳에서 쉽게 튜닝할 수 있게 하기 위함 |
| **`GridMetrics`** | `static class` | `Cols`, `Rows`, `CellW`, `CellH`, `BoardW`, `BoardH`, `HudRows` | 없음 | 마당 격자 크기와 콘솔 셀 비율 상수를 `World`와 `View`가 동일하게 참조하도록 표준화하기 위함 |
| **`PlantKind` / `ZombieKind` / `GameState`** | `enum` | 식물 4종, 좀비 3종, 게임 상태 4종 열거값 | 없음 | 매직 넘버나 문자열 대신 타입 안전한 열거형으로 종류와 게임 진행 상태를 표현하기 위함 |


### 2-3. 관계 설명

| 관계 | 종류 | 설명 |
| :--- | :--- | :--- |
| `PvzScene` → `IGameScene` | 구현 | 콘솔 엔진(`ConsoleEngine`)의 씬 생명주기 인터페이스(`Initialize`, `UpdateUi`, `UpdateWorld`, `Render`)를 구현하여 엔진과 게임을 연결함 |
| `PvzScene` → `GameWorld`, `PlayerController`, `BoardView`, `HudView`, `BoardLayout` | 포함 | 씬이 게임의 핵심 도메인(`GameWorld`), 입력 제어(`PlayerController`), 화면 출력(`BoardView`, `HudView`, `BoardLayout`) 객체를 소유하고 프레임 순서를 조율함 |
| `PlayerController` → `GameWorld` | 연관 | 플레이어의 키 입력을 받아 커서(`Cursor`) 이동, 잔액(`Sun`) 확인, 잔디(`Lawn`) 배치 등 월드 상태를 조작함 |
| `BoardView`, `HudView` → `GameWorld`, `BoardLayout` | 연관 | 게임 월드의 현재 상태(식물·좀비·태양·스테이지·점수)를 읽기 전용으로 조회하고 `BoardLayout`의 좌표 변환을 통해 콘솔에 렌더링함 |
| `GameWorld` → `Lawn`, `ZombieHorde`, `PeaField`, `SkySunField`, `SpawnSchedule`, `SunBank`, `PlayerCursor`, `Banner`, `Effects`, `Blast` | 포함 | 한 판의 게임 규칙을 구성하는 하위 시스템과 상태 컬렉션을 직접 소유하고 `Update(dt)` 주기마다 순서대로 갱신함 |
| `Peashooter`, `Sunflower`, `Wallnut` → `Plant` | 상속 | 마당에 심어지는 식물의 공통 체력(`Hp`), 피격 깜빡임(`Hurt`), 갱신 흐름을 `Plant`에서 물려받고 고유 행동(`Act`)과 외형(`Sprite`)만 각각 구현함 |
| `NormalZombie`, `ConeZombie`, `BucketZombie` → `Zombie` | 상속 | 좀비의 공통 이동, 식물 공격(`Eating`), 집 도달 판정을 `Zombie`에서 물려받고 최대 체력과 방어구(`Armor`) 유무만 다르게 정의함 |
| `StandingPlantDef`, `CherryBombDef` → `PlantDef` | 상속 | 식물 카드의 기본 정보(이름·비용·미리보기)와 마당 적용 인터페이스(`PlaceAt`)를 상속받아, 칸에 남는 식물과 즉시 폭발하는 일회성 식물을 구분함 |
| `PeashooterDef`, `SunflowerDef`, `WallnutDef` → `StandingPlantDef` | 상속 | 칸에 설치되어 유지되는 식물의 공통 배치 절차(`PlaceAt`)를 물려받고, 실제 생성할 식물 인스턴스(`CreatePlant`)만 각각 정의함 |
| `Lawn` → `Plant` / `ZombieHorde` → `Zombie` / `PeaField` → `Pea` / `SkySunField` → `SkySun` | 포함 | 각 필드·컬렉션 관리 클래스가 개별 엔티티 인스턴스들의 생명주기(생성·갱신·제거)를 소유하고 관리함 |
| `ZombieFactory` → `Zombie` / `PlantCatalog` → `PlantDef` | 사용 | 종류 열거형(`ZombieKind`, `PlantKind`)을 기준으로 알맞은 파생 객체를 생성하거나 카드 정의 목록을 조회함 |
| `BoardView`, `Plant`, `ZombieArt`, `SunArt` → `Seg`, `Palette`, `Canvas` | 사용 | 렌더링 계층과 아트 데이터가 공통 스프라이트 단위(`Seg`), 색상표(`Palette`), 그리기 유틸리티(`Canvas`)를 사용해 화면을 출력함 |

---

### 2-4. 설계 판단

- **상속(또는 인터페이스)으로 묶은 것과 이유:**
  - **`IGameScene` (인터페이스):** `PvzScene`이 엔진의 실행 루프와 직접 결합하지 않고 정해진 4단계(`Initialize`, `UpdateUi`, `UpdateWorld`, `Render`) 규약만 따르도록 분리하기 위해 사용했습니다.
  - **`Plant` 추상 클래스 (`Peashooter`, `Sunflower`, `Wallnut`):** 모든 식물이 공통으로 가지는 체력 감소(`TakeBite`), 피격 깜빡임 타이머(`Hurt`), 사망 판정(`IsDead`)을 중복 작성하지 않고, `Update` 내부에서 추상 메서드 `Act()`만 호출하게 하여 새로운 식물을 추가할 때 기존 코드를 수정하지 않도록 설계했습니다.
  - **`Zombie` 추상 클래스 (`NormalZombie`, `ConeZombie`, `BucketZombie`):** 이동·식사·집 도달 판정은 모든 좀비가 동일하므로 부모 클래스에 통합하고, 방어구(`Armor`) 프로퍼티와 `ArmorBreakHp` 기준만 오버라이드해 콘·양동이 파괴 연출을 일관되게 처리했습니다.
  - **`PlantDef` → `StandingPlantDef` 계층 (`PeashooterDef`, `SunflowerDef`, `WallnutDef`, `CherryBombDef`):** 카드를 선택해 심을 때 `switch (kind)` 분기문으로 식물을 생성하는 대신, 카드 정의 객체 스스로 `PlaceAt()`을 수행하도록 다형성을 적용했습니다. 특히 칸에 남지 않고 즉시 폭발하는 `CherryBombDef`와 칸에 배치되는 `StandingPlantDef`를 분리해 예외 분기를 없앴습니다.

- **값을 한곳에 모은 것과 이유:**
  - **`Balance` 클래스:** 태양 생산량, 완두콩 발사 주기·피해량, 좀비 공격력, 방어구 파손 체력, 연출 지속 시간 등 게임 밸런스 상수를 한곳에 모아 로직 코드를 뒤지지 않고도 난이도와 손맛을 즉시 튜닝할 수 있게 했습니다.
  - **`GridMetrics` 및 `Palette` 클래스:** 마당 크기(`9×5`), 한 칸의 콘솔 문자 크기(`8×3`), HUD 높이(`3`)와 RGB 색상 값을 분리해 `World`(충돌·좌표 계산)와 `View`(화면 출력)가 동일한 기준 수치를 참조하도록 했습니다.
  - **`Stages` 및 `PlantCatalog` 클래스:** 스테이지별 총 좀비 수·웨이브 간격·방어구 등장 비율(`StageConfig` 레코드 배열)과 식물 카드 데이터(`PlantDef` 배열)를 데이터 표 형태로 분리하여 스테이지나 식물 슬롯을 추가할 때 핵심 게임 루프를 건드리지 않도록 했습니다.

- **처음 설계에서 바꾼 것과 이유:**
  - **거대 단일 씬(`PvzScene`)에서 도메인·입력·뷰 분리:** 리팩토링 전에는 `PvzScene` 한 클래스에 게임 규칙 상수, 입력 처리, 엔티티 갱신, 콘솔 렌더링이 모두 모여 있어 수정 시 부작용이 컸습니다. 이를 조율자(`PvzScene`), 규칙·상태(`GameWorld`), 입력(`PlayerController`), 렌더링(`BoardView`, `HudView`)으로 책임을 분할했습니다.
  - **도메인 컬렉션 매니저 세분화:** `GameWorld`가 모든 리스트와 2차원 배열을 직접 순회하며 충돌·탐색 로직을 처리하던 구조를 `Lawn`(격자), `ZombieHorde`(좀비 탐색·3×3 범위 처치), `PeaField`(투사체 충돌), `SkySunField`(태양 낙하·수집), `SpawnSchedule`(등장 시간표)로 나누어 각 시스템이 자기 책임만 수행하도록 개선했습니다.
  - **연출과 아트 데이터 분리:** 게임 로직 중간에 섞여 있던 파티클·플로팅 텍스트·화면 흔들림 호출을 `Effects` 클래스로 모으고, 문자열 스프라이트와 프레임 조합 로직을 `PlantArt`, `ZombieArt`, `SunArt`로 분리해 로직과 시각 표현이 서로 영향을 주지 않도록 재구성했습니다.

---

## 3. 자료구조



### ① 1차원 배열 (`byte[]`) — 타일맵 충돌 판정 및 맵 데이터 저장 (`TileMap._tiles`)

![자료구조 1](images/ds-1.svg)

*그림 3. 논리적인 2차원 타일 좌표 `(x, y)`를 `y * Width + x` 공식을 통해 연속된 1차원 배열(`byte[]`)의 각 칸에 1:1로 매핑해 저장하는 구조*

- **담는 것:** 맵의 각 좌표 `(x, y)`에 위치한 타일의 종류 ID (`EmptyTile = 0`, `SolidTile = 1` 등 1바이트 정수)
- **쓰는 클래스 · 메서드:** `TileMap` 클래스의 `_tiles` 필드 (`TileMap` 생성자, `Get(int x, int y)`, `Set(int x, int y, byte tileId)`)
- **고른 이유:**
  - `Dictionary<(int, int), byte>`보다 `byte[]`: 해시 계산과 키 객체 할당 없이 단순 산술 연산(`y * Width + x`)만으로 즉시 접근할 수 있어 메모리 사용량이 적고 속도가 훨씬 빠릅니다.
  - 2차원 배열(`byte[,]`)보다 1차원 배열(`byte[]`): C# 런타임에서 다차원 배열의 경계 검사 오버헤드를 줄이고, 메모리에 일렬로 배치되어 CPU 캐시 적중률(Cache Locality)이 높습니다.
- **주요 연산과 시간 복잡도:**
  - 특정 좌표 타일 조회 (`Get`): $O(1)$
  - 특정 좌표 타일 변경 (`Set`): $O(1)$
  - 전체 맵 생성 및 초기화 (`new byte[width * height]`): $O(W \times H)$

```csharp
// 내 코드에서 옮긴 핵심 부분 (파일 이름: TileMap.cs / Physics.cs 내 TileMap 클래스)
public sealed class TileMap
{
    public const byte EmptyTile = 0;
    public const byte SolidTile = 1;

    public int Width { get; }
    public int Height { get; }
    private readonly byte[] _tiles;

    public TileMap(int width, int height)
    {
        Width = width;
        Height = height;
        _tiles = new byte[width * height];
    }

    public byte Get(int x, int y)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height)
            return SolidTile; // COLLIDE-1: out-of-bounds is solid
        return _tiles[y * Width + x];
    }

    public void Set(int x, int y, byte tileId)
    {
        if (x >= 0 && x < Width && y >= 0 && y < Height)
            _tiles[y * Width + x] = tileId;
    }
}
```

### ② 집합 (`HashSet<int>`) — 실시간 눌린 키 상태 추적 (`InputState._downKeys`)

![자료구조 2](images/ds-2.svg)

*그림 4. OS에서 반복 발생시키는 키 입력 이벤트를 해시 버킷에 중복 없이 저장하고, 매 프레임 각 게임 행동(`GameAction`)이 눌렸는지 `Contains()`로 즉시 판정하는 구조*

- **담는 것:** 현재 사용자가 누르고 있는 키보드의 Win32 가상 키 코드 (`wVirtualKeyCode`, 예: `VKey.A = 0x41`, `VKey.Space = 0x20`)
- **쓰는 클래스 · 메서드:** `InputState` 클래스의 `_downKeys` 필드 (`Update(float dt)`)
- **고른 이유:**
  - `List<int>`보다 `HashSet<int>`: 키를 꾹 누르고 있으면 운영체제가 `KEY_DOWN` 이벤트를 연속으로 보내는데, `List`는 중복을 막기 위해 매번 `Contains()`로 $O(N)$ 탐색을 해야 하지만 `HashSet`은 중복을 자동으로 차단하면서 추가(`Add`), 삭제(`Remove`), 존재 여부 확인(`Contains`) 모두 평균 $O(1)$에 처리합니다.
- **주요 연산과 시간 복잡도:**
  - 키 눌림 등록 (`_downKeys.Add(vk)`): 평균 $O(1)$
  - 키 뗌 제거 (`_downKeys.Remove(vk)`): 평균 $O(1)$
  - 액션 매핑 키 눌림 여부 확인 (`_downKeys.Contains(vk)`): 평균 $O(1)$
  - 포커스 이탈 시 실제 키 상태 동기화 순회 (`foreach (int vk in _downKeys)`): $O(K)$ *(K: 현재 눌려 있는 키의 개수)*

```csharp
// 내 코드에서 옮긴 핵심 부분 (파일 이름: InputState.cs)
private readonly HashSet<int> _downKeys = new();

public void Update(float dt)
{
    if (GetNumberOfConsoleInputEvents(_inHandle, out uint numEvents) && numEvents > 0)
    {
        uint toRead = Math.Min(numEvents, (uint)_eventBuffer.Length);
        if (ReadConsoleInput(_inHandle, _eventBuffer, toRead, out uint readCount))
        {
            for (int i = 0; i < readCount; i++)
            {
                if (_eventBuffer[i].EventType == KEY_EVENT)
                {
                    var ke = _eventBuffer[i].KeyEvent;
                    if (ke.bKeyDown != 0)
                        _downKeys.Add(ke.wVirtualKeyCode);
                    else
                        _downKeys.Remove(ke.wVirtualKeyCode);
                }
            }
        }
    }

    foreach (GameAction action in Enum.GetValues<GameAction>())
    {
        bool currentlyDown = false;
        foreach (int vk in _bindings[action])
        {
            if (_downKeys.Contains(vk))
            {
                currentlyDown = true;
                break;
            }
        }
        // ... IsDown, WasPressed, WasReleased 상태 갱신
    }
}
```

## 4. 알고리즘

### ① 셔플 백(Shuffle Bag) 기반 좀비 줄 배정 — 한 줄 쏠림 없는 웨이브 생성

![알고리즘 1](images/algo-1.svg)

*그림 5. 빈 가방에 0~4번 줄을 채운 뒤 피셔-예이츠 알고리즘으로 섞어 한 개씩 꺼내는 과정*

- **문제:** 스테이지 시작 시 총 `Total`마리의 좀비 등장 시간표를 만들 때, 단순 무작위(`Random.Next(5)`)로 줄을 고르면 특정 줄에만 좀비가 연속으로 몰려 방어가 불가능해지는 불공정한 배치가 발생한다.
- **단계:**
  1. 가방 리스트(`_bag`)가 비어 있는지 확인하고, 비어 있다면 마당의 5개 줄 번호(`0, 1, 2, 3, 4`)를 차례대로 넣는다.
  2. 가방의 맨 뒤 인덱스(`4`)부터 앞쪽(`1`)까지 거꾸로 순회하면서, 현재 위치(`i`)와 무작위 위치(`0 ~ i`)의 줄 번호를 서로 맞바꾼다(피셔-예이츠 셔플).
  3. 섞인 가방의 맨 끝 원소를 꺼내(`Pop`) 해당 좀비의 등장 줄로 배정하고, 가방이 다시 빌 때까지 3단계를 반복한다.
- **쓰는 곳 (클래스 · 메서드):** `SpawnSchedule` · `Build()`, `NextRow()`
- **시간 복잡도:** 줄 수 $R = 5$일 때 한 사이클 섞기는 $O(R)$, 전체 좀비 수 $N$마리 일정 생성은 $O(N)$
- **확인한 방법:** `SpawnSchedule.Build`의 시드(`1000 + stageIndex * 17`)를 고정한 상태에서 스테이지를 반복 시작해 매번 동일한 시간표가 생성되는지와, 5마리 단위 구간마다 0~4번 줄이 빠짐없이 1번씩 등장하는지 확인했다.

```csharp
// 내 코드에서 옮긴 핵심 부분 (파일 이름: SpawnSchedule.cs)
private int NextRow()
{
    if (_bag.Count == 0)
    {
        for (int r = 0; r < GridMetrics.Rows; r++) _bag.Add(r);
        for (int i = _bag.Count - 1; i > 0; i--)
        {
            int j = _rng.Next(i + 1);
            (_bag[i], _bag[j]) = (_bag[j], _bag[i]);
        }
    }
    int row = _bag[^1];
    _bag.RemoveAt(_bag.Count - 1);
    return row;
}
```

### ② 동일 행 최전방 우선 투사체 충돌 판정 — 겹친 좀비 중 앞선 개체 정확히 타격

![알고리즘 2](images/algo-2.svg)

*그림 6. 완두콩 전진 후 같은 줄의 히트박스 범위 내 좀비 중 X 좌표가 가장 작은 좀비를 선택해 타격하는 과정*

- **문제:** 날아가는 완두콩이 여러 좀비와 동시에 겹칠 때, 리스트에 먼저 추가된 좀비가 아니라 화면상 가장 왼쪽(집에 가까운 최전방)에 있는 좀비 1마리만 맞고 완두콩이 사라져야 한다.
- **단계:**
  1. 활성화된 완두콩 목록을 뒤에서 앞으로 순회하며 속도와 경과 시간만큼 오른쪽으로 이동(`X += PeaSpeed * dt`)시키고, 마당 오른쪽 끝을 벗어나면 즉시 제거한다.
  2. 남아 있는 모든 좀비를 확인해 완두콩과 같은 줄(`z.Row == Row`)이면서 히트박스 가로 구간(`z.X + 0.3 ~ z.X + 1.1`) 안에 들어온 좀비를 찾는다.
  3. 조건을 만족하는 좀비가 여러 마리면 `z.X < hit.X` 비교로 가장 왼쪽에 있는 최전방 좀비 1마리를 선택해 피해(`20`)를 입히고 완두콩을 삭제한다.
- **쓰는 곳 (클래스 · 메서드):** `PeaField` · `Update()`, `ZombieHorde` · `FirstHitBy()`, `Pea` · `Hits()`
- **시간 복잡도:** 화면의 완두콩 수 $P$, 활성 좀비 수 $Z$에 대해 매 프레임 $O(P 	imes Z)$
- **확인한 방법:** 이동 속도가 조금씩 다른 좀비 여러 마리를 같은 줄에 등장시켜 서로 겹치게 만든 뒤, 완두콩을 발사해 항상 맨 앞 좀비의 방어구(콘/양동이)가 먼저 부서지고 쓰러지는지 실행 화면에서 검증했다.

```csharp
// 내 코드에서 옮긴 핵심 부분 (파일 이름: ZombieHorde.cs)
public Zombie? FirstHitBy(Pea pea)
{
    Zombie? hit = null;
    foreach (Zombie z in _zombies)
        if (pea.Hits(z) && (hit == null || z.X < hit.X))
            hit = z;
    return hit;
}
```

### 한눈에 정리

| 이름 | 구분 | 쓰는 곳 | 시간 복잡도 | 한 줄 이유 |
| :--- | :--- | :--- | :--- | :--- |
| **2차원 격자 배열 (`Plant?[,]`)** | 자료구조 | `Lawn` | $O(1)$ 조회·배치 | 9×5 마당의 `(row, col)` 좌표로 식물 유무와 대상을 즉시 찾기 위해 |
| **동적 리스트 (`List<T>`)** | 자료구조 | `ZombieHorde`, `PeaField`, `SkySunField` | $O(1)$ 추가 / $O(N)$ 순회 | 매 프레임 생성과 소멸이 반복되는 가변 개수의 좀비·투사체·태양을 관리하기 위해 |
| **셔플 백 (Fisher-Yates)** | 알고리즘 | `SpawnSchedule.NextRow` | $O(1)$ 평균 ($O(R)$ 리필) | 좀비가 특정 줄에만 연속으로 몰리는 현상을 막고 5개 줄에 공평하게 배분하기 위해 |
| **최전방 우선 충돌 탐색** | 알고리즘 | `PeaField.Update`, `ZombieHorde.FirstHitBy` | $O(P 	imes Z)$ | 겹쳐 있는 좀비 중 집에 가장 가까운 앞선 좀비가 먼저 피해를 받도록 판정하기 위해 |


## 5. AI 사용 기록

<!-- 어디에 AI를 썼고, 무엇을 직접 확인했는지. 실제 프롬프트 전문은 prompts/my/에 두고(저장소에는 안 올라감) 여기에는 요약만 씁니다. -->

| 단계 | AI에게 맡긴 일 | 직접 확인 · 고친 것 |
| --- | --- | --- |
| | | |
| | | |

## 6. 참고 자료

- (참고한 글 · 영상 · 문서, 가져온 그림의 출처)
