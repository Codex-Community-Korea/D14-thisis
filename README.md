# BOTTOM DEAL

손님 몰래 밑장을 빼고, 손님의 속임수는 잡아내는 1인칭 블랙잭 딜러 게임입니다.

**Campus War: AI Game Build** | 2026년 12월 20일 | 서울대학교 39동

| 조 | 팀 번호 | 팀명 |
| --- | --- | --- |
| D조 | D14 | thisis |

카지노에서 빌린 돈까지 잃은 당신은 VIP 별실의 딜러가 됐습니다. 오늘 밤 진우, 백태건, 노 선생을 모두 이기면 빚을 전액 탕감받습니다.

[실행 방법](#unity에서-소스로-실행하기) | [핵심 체험 구간](#핵심-체험-구간) | [조작법](docs/GAMEPLAY.md) | [자료와 출처](#제작에-사용한-도구와-자료)

## Unity에서 소스로 실행하기

1. 제출 버전을 내려받아 압축을 풀거나 복제합니다. `BottomDeal/` 안에 `Assets`, `Packages`, `ProjectSettings`가 모두 있는지 확인합니다. macOS 앱은 아래 Unity 프로젝트에서 빌드할 수 있습니다.
2. Unity Hub에서 Unity 6.7.1 LTS (`6000.7.1f1`)를 준비합니다. 프로젝트 목록에서 디스크의 프로젝트를 추가할 때 세 폴더를 포함한 `BottomDeal/`을 선택해 엽니다.
3. 패키지 복원과 스크립트 컴파일이 끝나면 Project 창에서 `Assets/Scenes/SampleScene.unity`를 엽니다. 이 버전에서 빌드 설정에 등록된 유일한 씬입니다.
4. Play를 누르고 Game 창에 포커스를 둡니다. **시작하기 → 첫 손님 맞기 → 진우 소개의 연습으로 → 연습 시작** 순서로 진행합니다. 화면마다 Enter를 한 번씩 눌러도 됩니다.

타이틀에서 **환경설정**을 클릭하거나 **Tab**을 누르면 배경음악과 효과음의 음량을 따로 조절할 수 있습니다. 마우스로 막대를 움직이거나 위아래 방향키로 항목을 고른 뒤 좌우 방향키로 5%씩 조절하세요. Enter 또는 Esc로 닫으면 설정이 저장됩니다. **기본값**을 누르면 음소거가 해제되고 두 항목 모두 100%로 돌아갑니다.

## macOS 앱 만들기

Unity 메뉴에서 **File → Build Profiles**를 엽니다. **macOS**를 활성화하고 씬 목록의 `SampleScene`을 확인한 뒤 **Build**를 누릅니다. 저장 경로를 선택하고 빌드가 끝나면 `BottomDeal.app`을 엽니다.

## 핵심 체험 구간

**진우와의 연습부터 본게임 첫 판 정산까지** 진행하면 소매 적발, 밑장 배분과 의심, 아이템을 차례로 체험할 수 있습니다.

1. 진우가 반대쪽 소매에 손을 넣는 순간 **Space**를 누르세요. 적발해도 놓쳐도 다음 연습으로 넘어갑니다.
2. 경계 중 **E**로 밑장을 확인하고 **R**로 그 장을 건네세요. 시간 제한 없이 의심이 0%에서 35%, 70%로 오르는 과정을 볼 수 있습니다.
3. 오른쪽 선반 아이템 중 하나를 써 보세요. 예를 들어 **1**을 누르면 의심이 45%로 내려갑니다. **Enter**로 본게임에 들어가면 새 덱, 자금 `$1,000`, 의심 0%, 1라운드로 시작합니다. 연습에서 쓴 기회도 돌아옵니다.
4. 지금 패를 받을 사람이 누구인지 확인하세요. 손님이 15일 때 윗장 5를 주면 20에서 멈추고, 밑장 8을 주면 23으로 버스트합니다. 밑장이 유리해도 손님이 덱을 보고 있다면 의심을 감수해야 합니다.
5. 내 패를 고를 때도 손님의 손을 살피세요. **진짜 속임수를 잡으면 즉시 그 판이 끝나고 일반 승리액의 2.5배만 한 번 받습니다.** 진우전이라면 `+$1,000`입니다. 정산은 적발 보상 한 번으로 끝납니다.

시연할 때는 타이틀이나 첫 손님 소개에서 **F1 진우, F2 백태건, F3 노 선생**을 눌러 원하는 상대와 바로 시작할 수 있습니다. 건너뛴 손님은 장부에 승리로 기록되지 않습니다.

## 패를 고르고 속임수를 적발하는 다섯 키

패를 고를 때는 키보드나 화면 아래 다섯 버튼을 쓰세요.

**윗장은 Q로 보고 W로 빼세요. 밑장은 E로 보고 R로 빼세요.** 확인을 건너뛰고 바로 빼도 됩니다. 손님 차례에는 카드를 건네고 내 차례에는 같은 키로 카드를 받습니다. 손님과 딜러 모두 17~21이면 자동으로 멈춥니다.

**손님이 속이는 순간 Space를 누르세요.** 적발에 성공하면 딜러가 왼손으로 자기 앞의 테이블을 내리칩니다. 본게임에서는 그 판이 바로 끝납니다. 패의 합계와 관계없이 [일반 승리 금액의 2.5배](docs/GAMEPLAY.md#테이블-자금은-어떻게-바뀔까)를 한 번 받습니다. 빈손에 속으면 자금을 잃고 의심이 오릅니다.

본게임에서는 **손님당 한 번** [오른쪽 선반의 아이템](docs/GAMEPLAY.md#선반-아이템은-언제-쓸까)을 쓸 수 있습니다. 마우스를 올려 효과를 확인하고 **키보드 상단 숫자 키나 숫자 패드**에서 1(위스키), 2(회중시계), 3(칩 셔플) 중 하나를 누르세요. 소품을 클릭해도 아이템은 발동하지 않습니다.

## 세 손님과의 승부

각 승부는 `$1,000`으로 시작합니다. 같은 손님과의 다음 판에는 자금과 의심이 이어집니다. 아래 시간은 한 장을 고르는 제한 시간이며 손실은 보유 자금까지만 적용됩니다.

| 손님 | 최대 판수 | 목표액 | 시간 | 일반 승리 | 일반 패배 | 진짜 적발 | 오적발 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 진우 | 4 | `$2,200` | 10초 | `+$400` | `−$200` | `+$1,000` | `−$400` |
| 백태건 | 5 | `$3,500` | 8초 | `+$600` | `−$300` | `+$1,500` | `−$600` |
| 노 선생 | 5 | `$5,000` | 6초 | `+$800` | `−$400` | `+$2,000` | `−$800` |

진우는 소매에 손을 넣습니다. 백태건부터는 카드 바꿔치기와 빈손 속임수가 등장합니다. 노 선생은 패를 한 장 숨기기도 합니다. 손끝과 테이블 위 카드 장수를 번갈아 확인하세요.

마지막 판이라도 정산 직후 목표액 이상이면 승리합니다. 판을 다 쓰고도 부족하면 목표 미달, 테이블 자금이 `$0`이면 즉시 파산, 의심이 100%면 발각입니다. 두 조건이 겹치면 발각으로 끝납니다. 재도전하면 앞선 손님의 승리 기록은 유지하고 현재 손님만 새 덱과 `$1,000`, 의심 0%로 다시 시작합니다.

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

퇴장 중 문 쪽으로 몸을 돌릴 때부터 후일담까지는 BOTTOM DEAL 팀이 직접 작곡하고 합성한 **〈첫차〉**가 이어집니다. 타이틀로 돌아가면 I Knew a Guy가 다시 재생됩니다.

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
