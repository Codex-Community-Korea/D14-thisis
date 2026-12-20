# BOTTOM DEAL

**손님이 한눈을 팔면 밑장을 빼세요. 손님이 속이면 테이블을 내리치세요.**

하룻밤 동안 VIP 별실의 딜러가 되어 세 손님을 상대하는 1인칭 블랙잭 게임입니다. 손님마다 정해진 판수 안에 목표액을 채우면 카지노 빚을 전액 탕감받습니다.

[**Unity 프로젝트 다운로드**](https://github.com/Codex-Community-Korea/D14-thisis/archive/refs/heads/main.zip) | [실행 방법](#1-unity에서-실행하기) | [연습 따라 하기](#2-진우와-연습하기) | [조작표](#3-첫-판-플레이하기) | [손님별 목표](#4-세-손님-이기기)

![진우와의 첫 판. 왼쪽에 남은 시간과 합계, 오른쪽에 자금과 의심, 아래에 다섯 조작 버튼이 보입니다.](docs/guide/table.png)

**D조 D14 thisis** | Campus War: AI Game Build | 2026년 12월 20일 | 서울대학교 39동

## 1. Unity에서 실행하기

1. [프로젝트 ZIP](https://github.com/Codex-Community-Korea/D14-thisis/archive/refs/heads/main.zip)을 내려받아 압축을 풉니다.
2. Unity Hub에서 **Unity 6.7.1 LTS** (`6000.7.1f1`)를 설치합니다. Unity Hub에 프로젝트를 추가할 때는 압축을 푼 폴더 안의 `BottomDeal/`을 선택하세요. 그 안에 `Assets`, `Packages`, `ProjectSettings`가 나란히 보이면 맞습니다.
3. 패키지 설치와 컴파일이 끝나면 Unity의 **Project** 창에서 `Assets → Scenes → SampleScene`을 더블클릭합니다.
4. 상단 **▶ Play**를 누르고 **Game** 창을 클릭합니다. 타이틀이 뜨면 아래 순서대로 화면마다 <kbd>Enter</kbd>를 한 번씩 누르세요.

**시작하기 → 첫 손님 맞기 → 연습으로 → 연습 시작**

<details>
<summary>소리 조절과 macOS 앱 빌드 방법</summary>

- 타이틀에서 <kbd>Tab</kbd>을 누르거나 **환경설정**을 클릭하세요. 마우스로 막대를 드래그하거나 ↑ ↓로 항목을 고르고 ← →로 음량을 5%씩 조절합니다. Enter 또는 Esc로 닫으면 저장됩니다. **기본값**을 누르면 음소거가 해제되고 음악과 효과음이 모두 100%로 돌아갑니다.
- macOS 앱으로 실행하려면 Unity의 **File → Build Profiles**에서 **macOS**를 활성화합니다. 씬 목록에 `SampleScene`이 있는지 확인하고 **Build**를 눌러 저장할 폴더를 고릅니다. 완료 후 `BottomDeal.app`을 엽니다.

</details>

## 2. 진우와 연습하기

**연습부터 첫 판 정산까지**가 핵심 체험 구간입니다. 아래 화면을 누르면 크게 볼 수 있습니다.

| ① <kbd>Space</kbd> 속임수 적발 | ② <kbd>E</kbd> 밑장 확인 |
| --- | --- |
| [![진우가 반대쪽 소매에 손을 넣고 화면 아래에 Space 안내가 뜬 순간](docs/guide/01-catch.png)](docs/guide/01-catch.png) | [![밑장 5♦가 오른쪽에 보이고 의심이 35%로 오른 화면](docs/guide/02-peek.png)](docs/guide/02-peek.png) |
| **소매 주시**가 뜨면 기다리세요. 진우의 손이 소매로 들어가고 **Space**가 뜰 때 누릅니다. 놓쳐도 연습은 계속됩니다. | 오른쪽에 밑장 **5♦**가 보입니다. 진우가 경계 중이라 확인만 해도 의심이 <strong>0% → 35%</strong>로 오릅니다. |

| ③ <kbd>R</kbd> 진우에게 밑장 주기 | ④ <kbd>1</kbd> 위스키 건네기 |
| --- | --- |
| [![진우의 6♠ 옆에 5♦가 놓여 합계가 11이 되고 의심이 70%가 된 화면](docs/guide/03-deal.png)](docs/guide/03-deal.png) | [![위스키를 건넨 뒤 의심이 45%로 내려가고 본게임 시작 버튼이 뜬 화면](docs/guide/04-whisky.png)](docs/guide/04-whisky.png) |
| 확인한 5♦가 진우의 6♠ 옆에 놓입니다. 합계는 **6 → 11**, 의심은 <strong>35% → 70%</strong>로 바뀝니다. | 숫자 키로 위스키를 쓰면 의심이 <strong>70% → 45%</strong>로 내려갑니다. 진우가 3초 동안 한눈을 팝니다. |

**본게임 시작**이 뜨면 <kbd>Enter</kbd>를 누르세요. 새 덱과 자금 `$1,000`, 의심 0%로 첫 판을 시작합니다. 연습에서 쓴 아이템도 다시 고를 수 있습니다.

## 3. 첫 판 플레이하기

**패 왼쪽의 이름표**를 보세요. 손님 이름이 금색이면 카드를 건네고, 딜러가 민트색이면 같은 키로 내 패를 받습니다. 패를 보지 않고 바로 빼도 됩니다.

| 고를 카드 | 앞면만 확인 | 실제로 한 장 빼기 |
| --- | --- | --- |
| 윗장 | <kbd>Q</kbd> | <kbd>W</kbd> 의심이 최대 8%p 내려갑니다. |
| 밑장 | <kbd>E</kbd> | <kbd>R</kbd> 손님이 보고 있으면 의심이 오릅니다. |

**손님이 15점인데 윗장은 5, 밑장은 8이라면?** 윗장을 주면 손님이 20점에서 멈춥니다. 밑장을 주면 23점으로 21을 넘겨 딜러가 이깁니다. 오른쪽 위에 **빈틈**이 뜨면 의심을 사지 않고 밑장을 뺄 수 있습니다.

- **의심 관리** — 새 패를 확인하거나 밑장을 뺄 때마다 경계 중에는 35%p, 보통에는 12%p 오릅니다. 빈틈에는 오르지 않습니다. 왼쪽의 시간이 다 되면 의심이 15%p 오르고, 100% 미만이면 윗장이 자동으로 나갑니다.
- **속임수 적발** — 내 차례에도 손님의 손을 보세요. 진짜 속임수에 <kbd>Space</kbd>를 누르면 딜러가 테이블을 내리치고 그 판을 끝냅니다. 진우전에서는 일반 승리의 2.5배인 `+$1,000`을 한 번 받습니다. 빈손을 잘못 짚으면 자금을 잃고 의심이 25%p 오릅니다.
- **정산** — 양쪽 모두 16점 이하면 한 장 더 받고 17~21점이면 자동으로 멈춥니다. 먼저 21점을 넘긴 쪽이 집니다. 둘 다 멈추면 높은 쪽이 이기고 동점이면 자금은 그대로입니다. 결과를 확인하고 <kbd>Enter</kbd>로 진행하세요.

화면 아래 버튼으로도 확인, 배분, 적발을 할 수 있습니다. 오른쪽 선반은 마우스를 올려 효과를 보고, **숫자 키나 숫자 패드**로 사용합니다.

### 선반 아이템

손님 한 명을 상대하는 동안 아래 세 가지 중 **하나를 한 번** 쓸 수 있습니다. 다음 판까지 아껴 둬도 됩니다. 새 손님을 만나거나 재도전하면 다시 한 번 쓸 수 있습니다.

| 키 | 아이템 | 효과 |
| --- | --- | --- |
| <kbd>1</kbd> | 서비스 위스키 | 의심을 최대 25%p 낮추고 3초간 빈틈을 만듭니다. |
| <kbd>2</kbd> | 회중시계 | 이번 판에 속임수를 적발할 수 있는 시간을 매번 0.10초 늘립니다. |
| <kbd>3</kbd> | 칩 셔플 | 이번 판에 경계 중 의심 증가량을 35%p에서 12%p로 줄입니다. |

## 4. 세 손님 이기기

손님이 바뀔 때마다 자금 `$1,000`으로 시작합니다. 같은 손님과의 다음 판에는 자금과 의심이 이어집니다.

| 손님 | 최대 판수 | 목표액 | 한 장당 시간 | 어디를 볼까요? |
| --- | ---: | ---: | ---: | --- |
| 진우 | 4판 | `$2,200` | 10초 | 반대쪽 소매로 들어가는 손을 보세요. |
| 백태건 | 5판 | `$3,500` | 8초 | 빈손으로 흉내를 냅니다. 손가락 사이에 카드가 있는지 확인하세요. |
| 노 선생 | 5판 | `$5,000` | 6초 | 카드를 숨기기도 합니다. 손끝과 테이블 위 패의 장수를 함께 보세요. |

마지막 판 정산까지 목표액을 채우면 승리합니다. <strong>의심 100%</strong>면 발각, **자금 0달러**면 파산입니다. 재도전하면 현재 손님부터 다시 시작합니다.

<details>
<summary>손님별 보상과 시연용 바로 가기</summary>

| 손님 | 일반 승리 | 일반 패배 | 진짜 적발 | 오적발 |
| --- | ---: | ---: | ---: | ---: |
| 진우 | `+$400` | `−$200` | `+$1,000` | `−$400` |
| 백태건 | `+$600` | `−$300` | `+$1,500` | `−$600` |
| 노 선생 | `+$800` | `−$400` | `+$2,000` | `−$800` |

시연할 때는 <kbd>F1</kbd> 진우, <kbd>F2</kbd> 백태건, <kbd>F3</kbd> 노 선생 중 한 명을 골라 연습 없이 바로 대결할 수 있습니다. **게임 도중에도 사용할 수 있으며, 누르면 현재 판과 장부의 승리 기록이 초기화됩니다.** 선택한 손님의 첫 판에서 자금 `$1,000`과 의심 0%로 다시 시작합니다. 타이틀의 소리 설정 창을 열었다면 먼저 닫으세요.

</details>

[세부 규칙과 조작](docs/GAMEPLAY.md) | [설계 결정](docs/DECISIONS.md) | [개발과 검증 기록](docs/DEVELOPMENT.md) | [사용 자료와 출처](#제작에-사용한-도구와-자료)

---

## 사전 준비와 당일 구현

- 행사 전에는 기획서와 작업 규칙, 기록 양식을 만들고 개발 환경과 빈 Unity 프로젝트를 시험했습니다.
- 행사 당일에는 세 손님의 규칙, 연습, 패 선택과 속임수 적발, 자금 정산, 선반, 서명과 퇴장을 구현했습니다. 게임 그림에는 Codex 내장 OpenAI 이미지 생성을 썼습니다. 시작음과 판정, 경고 효과음은 직접 합성했습니다.

## Codex 활용 사례

팀은 진짜 적발과 오적발의 결과가 달라야 한다고 정했습니다. Codex로 검사 조건을 고정하고 두 경우의 패, 자금, 의심과 종료 여부를 대조했습니다. 백태건전 검사용 상태에서 `$4,000`과 의심 70%로 시작했을 때 진짜는 `$5,500`으로 즉시 끝났고, 가짜는 `$3,400`과 의심 95%로 같은 판을 이어갔습니다. 이는 조건을 지정한 모의 입력 결과입니다.

Codex로 연습과 본게임 선반의 배치도 검사했습니다. 1920×1080과 982×614에서 상단 숫자 키와 숫자 패드가 각각 같은 세 아이템에 연결되는지 확인했습니다. 실제 기기에서 처음 플레이하는 사람의 조작감과 완주 여부는 별도 확인이 필요합니다.

[개발 기록과 검증 결과](docs/DEVELOPMENT.md)에서 각 검사에 사용한 조건과 실제 화면에서 확인한 범위를 볼 수 있습니다.

## 제작에 사용한 도구와 자료

### 엔진, 패키지와 글꼴

버전은 `BottomDeal/` 아래의 `ProjectSettings/ProjectVersion.txt`, `Packages/manifest.json`과 `Packages/packages-lock.json`을 대조했습니다. 패키지 표기는 개발 환경에서 복원된 각 패키지의 `LICENSE.md` 기준입니다. 아래 표에는 프로젝트에서 직접 선언한 패키지 8개를 정리했습니다. Unity 기본 모듈 39개는 프로젝트의 `manifest.json`에 함께 나옵니다.

| 이름 | 버전 | 출처 URL | 라이선스 | 사용 범위 |
| --- | --- | --- | --- | --- |
| Unity Personal | 6000.7.1f1 | https://unity.com | Unity 이용 약관 | 게임 엔진 |
| Input System | 6.7.0 | https://packages.unity.com/com.unity.inputsystem | Unity Companion License | 키보드 입력과 화면 버튼 클릭 |
| Universal RP | 17.7.0 | https://packages.unity.com/com.unity.render-pipelines.universal | Unity Companion License | PC 렌더링 설정 |
| Unity UI | 2.7.0 | https://packages.unity.com/com.unity.ugui | Unity Companion License | 카드와 조작부, 한글 표시 |
| Cinemachine | 요청 3.1.8, 실제 복원 6.7.0 | https://packages.unity.com/com.unity.cinemachine | Unity Companion License (6.7.0) | 프로젝트 의존성. Unity 6000.7.1f1 클린 복사본에서 6.7.0 복원 확인 |
| Unity Pipeline | 1.2.0 | https://packages.unity.com/com.unity.pipeline | Unity Terms of Service | 에디터 도구 의존성 |
| Version Control | 2.15.0 | https://packages.unity.com/com.unity.collab-proxy | Unity Package Distribution License | 에디터 버전 관리 의존성 |
| Rider Editor | 3.1.2 | https://packages.unity.com/com.unity.ide.rider | MIT | 개발 환경 연동 의존성 |
| Visual Studio Editor | 2.0.29 | https://packages.unity.com/com.unity.ide.visualstudio | MIT | 개발 환경 연동 의존성 |
| Pretendard Regular, Bold | v1.3.9 | https://github.com/orioncactus/pretendard/tree/v1.3.9/packages/pretendard/dist/public/static | SIL OFL 1.1 | 한글 UI와 대사. Kil Hyung-jin의 저작권 고지 및 라이선스는 `BottomDeal/Assets/StreamingAssets/Pretendard-LICENSE.txt`에 포함 |

## 배경음악

Kevin MacLeod (incompetech.com)가 작곡한 아래 네 곡을 [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)으로 사용했습니다. 원본 파일은 그대로 사용했습니다. 게임에서 곡별 재생 음량을 조절하고 반복 재생합니다.

| 곡과 원본 출처 | 사용 장면 |
| --- | --- |
| [I Knew a Guy](https://www.incompetech.com/music/royalty-free/index.html?isrc=USUAN1100199) | 타이틀, VIP 별실 프롤로그, 손님 소개, 목표 달성과 재도전 메뉴, 최종 결재 |
| [Deadly Roulette](https://incompetech.com/music/royalty-free/index.html?Search=Search&isrc=USUAN1600033) | 진우의 연습과 대결 |
| [On the Ground](https://incompetech.com/music/royalty-free/index.html?isrc=USUAN1400030) | 백태건과의 대결 |
| [Darkening Developments](https://incompetech.com/music/royalty-free/index.html?Search=Search&isrc=USUAN1100267) | 노 선생과의 대결 |

퇴장 중 문 쪽으로 몸을 돌릴 때부터 후일담까지는 BOTTOM DEAL 팀이 직접 작곡하고 합성한 <strong>〈첫차〉</strong>가 이어집니다. 타이틀로 돌아가면 I Knew a Guy가 다시 재생됩니다.

## 카드 효과음

패를 확인할 때와 카드를 나눠 줄 때 서로 다른 소리가 납니다. 배분음은 카드를 받는 쪽에 따라 달라집니다. 세 음원은 모두 Freesound에 [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/)으로 공개된 자료입니다.

| 사용 장면 | 원본 | 제작자 | 사용 구간 |
| --- | --- | --- | --- |
| 패 확인 | [Cards Loose shuffle with drawing and placing a single card](https://freesound.org/people/Cultureshock007/sounds/719539/) | Cultureshock007 | 63.679~63.859초 |
| 손님에게 배분 | [slideCard00](https://freesound.org/people/SilverDubloons/sounds/817575/) | SilverDubloons | 0.161~0.321초 |
| 딜러에게 배분 | [Card slide](https://freesound.org/people/BapttX/sounds/843344/) | BapttX | 0.261~0.421초 |

고음질 미리듣기 MP3에서 위 구간을 잘라 저음과 피크를 줄였습니다. 시작 5ms와 끝 18ms에 페이드를 적용하고 확인음은 -30 LUFS, 배분음은 -29 LUFS로 맞췄습니다.

## 선반 효과음

[선반 아이템](docs/GAMEPLAY.md#선반-아이템은-언제-쓸까)을 사용하면 잔이 부딪히는 소리, 태엽을 감는 소리, 칩이 섞이는 소리 중 하나가 납니다. 위스키의 효과는 즉시 적용되고 건배음은 잔이 부딪히는 순간에 맞춰 재생됩니다. 세 음원은 Freesound에 [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/)으로 공개된 자료입니다.

| 아이템 | 원본 | 제작자 | 사용 구간 | 음량 |
| --- | --- | --- | --- | --- |
| 서비스 위스키 | [Glass Ding / Toast with champagne glasses](https://freesound.org/people/Breviceps/sounds/458408/) | Breviceps | 2.678~3.078초 | -26 LUFS |
| 회중시계 | [Antique Pocket Watch Ticking and Winding](https://freesound.org/people/apintofmild/sounds/847217/) | apintofmild | 73.272~74.142초 | -25 LUFS |
| 칩 셔플 | [Handfull of Poker Chips](https://freesound.org/people/Za-Games/sounds/540368/) | Za-Games | 0.000~0.352초 | -25 LUFS |

미리듣기 MP3에서 위 구간을 잘라 저음과 피크를 줄였습니다. 시작 5ms와 끝 18ms에 페이드를 적용하고 음량을 조절했습니다.

## 자체 제작 효과음과 크레딧

시작음, 속임수와 빈손 동작에 공통으로 나는 소리, 적발음과 오적발음, 시간 임박과 의심 상승 경고음, 승리음과 패배음은 팀이 직접 합성했습니다. [게임 음원 크레딧](BottomDeal/Assets/StreamingAssets/Credits.txt)과 [Pretendard 라이선스 원문](BottomDeal/Assets/StreamingAssets/Pretendard-LICENSE.txt)은 프로젝트의 StreamingAssets 폴더에 있습니다.

## 문서

- [게임 규칙과 조작](docs/GAMEPLAY.md) — VIP 별실 입장부터 연습, 세 손님과의 대결, 퇴장과 후일담까지
- [게임 설계 결정](docs/DECISIONS.md) — 손님마다 자금을 새로 받는 이유, 선반과 손님별 단서
- [개발 기록과 검증 결과](docs/DEVELOPMENT.md) — 파산과 재도전, 14라운드 모의 진행과 Mac 실행 범위
