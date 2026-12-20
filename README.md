# BOTTOM DEAL

손님 몰래 밑장을 빼고, 손님의 속임수는 잡아내는 1인칭 블랙잭 딜러 게임입니다.

**Campus War: AI Game Build** | 2026년 12월 20일 | 서울대학교 39동

| 조 | 팀 번호 | 팀명 |
| --- | --- | --- |
| D조 | D14 | thisis |

카지노에서 빌린 돈까지 잃은 당신은 VIP 별실의 딜러가 됐습니다. 오늘 밤 진우, 백태건, 노 선생을 모두 이기면 빚을 전액 탕감받습니다.

## 어느 카드를 주시겠어요?

손님의 합계는 15입니다. 윗장 5를 주면 손님은 20에서 멈춥니다. 밑장 8을 주면 23으로 버스트합니다. 그런데 지금 손님이 덱을 보고 있습니다.

딜러는 손님의 시선을 피해 밑장을 쓸 때를 고릅니다. 그러는 사이 손님도 소매에 손을 넣을 수 있습니다. **내 패를 고르는 순간에도 상대의 손을 살펴야 합니다.**

## 패를 고르고 손목을 잡는 다섯 키

W와 S로 윗장과 밑장을 확인하고, Q와 E로 어느 장을 뺄지 고릅니다. 손님과 딜러 모두 17~21이면 자동으로 멈춥니다.

본게임에서 **Space로 진짜 속임수를 잡으면 그 판이 바로 끝납니다.** 패의 합계와 관계없이 [일반 승리 금액의 2.5배](docs/GAMEPLAY.md#테이블-자금은-어떻게-바뀔까)를 한 번 받습니다. 빈손에 속으면 자금을 잃고 의심이 오릅니다.

본게임에서는 **손님당 한 번** [오른쪽 선반의 아이템](docs/GAMEPLAY.md#선반-아이템은-언제-쓸까)을 쓸 수 있습니다. 마우스를 올려 효과를 확인하고 **키보드 상단 숫자 키나 숫자 패드**에서 1(위스키), 2(회중시계), 3(칩 셔플) 중 하나를 누르세요. 소품을 클릭해도 아이템은 발동하지 않습니다.

## 진우의 소매에서 노 선생의 마지막 한 장까지

진우의 손목을 한 번 잡아 보는 연습으로 시작합니다. 백태건은 빈손으로도 속이는 척하고, 노 선생은 이미 받은 패를 한 장 숨기기도 합니다. 손님이 바뀔 때마다 한 장을 고를 시간은 10초에서 8초, 6초로 줄어듭니다.

손님마다 **`$1,000`**으로 시작합니다. 같은 손님과 겨루는 동안에는 다음 판으로 자금을 넘깁니다. 정산 직후 목표액 이상이면 승리하고, [테이블 자금이 `$0`이 되면 즉시 파산합니다](docs/GAMEPLAY.md#테이블-자금은-어떻게-바뀔까).

| 손님 | 최대 라운드 | 목표액 | 살펴볼 곳 |
| --- | ---: | ---: | --- |
| 진우 | 4 | `$2,200` | 반대쪽 소매로 들어가는 손 |
| 백태건 | 5 | `$3,500` | 손가락 사이의 카드와 테이블 위 숫자, 무늬 |
| 노 선생 | 5 | `$5,000` | 손에 든 카드와 테이블에 남은 장수 |

## 개발 현황

현재 공개 브랜치에는 소개와 개발 문서만 있습니다. 게임 소스, 실행 파일과 음원은 포함하지 않습니다.

- **타이틀과 선반** — 스페이드 로고가 나타나는 동안에도 Enter나 **시작하기**로 바로 입장할 수 있습니다. [로고와 선반 조작](docs/DEVELOPMENT.md#새-로고와-선반-조작-검사)은 두 해상도에서 가상 입력으로 확인했습니다.
- **14라운드 진행** — 선반 조작을 바꾸기 전, 손님의 시선을 빈틈으로 고정하고 본게임의 속임수를 끈 뒤 모의 입력으로 14라운드를 진행했습니다. 세 손님과의 대결을 차례로 `$2,200`, `$4,000`, `$5,000`으로 마쳤습니다. [파산과 재도전, 탕감 문서 확인과 퇴장](docs/DEVELOPMENT.md#달러-자금과-파산-검사)도 검사했습니다.
- **손동작** — 세 손님의 시선과 손동작을 도트로 그렸습니다. 백태건이 빈손으로 속이는지 알아보려면 손가락 사이로 카드 귀퉁이가 보이는지 살펴보세요. 시선이 바뀌면 상태 이름 아래에 밑줄이 생기고, 의심이 바뀌면 [변화량](docs/GAMEPLAY.md#빈틈을-기다릴까-지금-나눠-줄까)이 잠시 표시됩니다. [진짜와 가짜 동작을 비교한 기록](docs/DEVELOPMENT.md#손끝의-카드와-탕감-문서-검사)도 정리했습니다.
- **별실과 퇴장** — 도트로 그린 별실에서 마지막 손님까지 이기면 회장 결재란에 서명이 남습니다. 딜러가 탕감 문서를 접어 챙기면 황동 양문이 열리고 새벽 거리가 보입니다.
- **Mac 실행** — [Apple Silicon용 앱](docs/DEVELOPMENT.md#mac-앱에서-확인한-장면)에서 1920×1080 타이틀과 입력 초기화를 확인했습니다. 이후 상단 숫자 키를 추가한 앱도 빌드하고 실행했습니다. 실제 키보드 조작과 완주, 스피커 청취는 아직 확인하지 않았습니다.

## 배경음악

Kevin MacLeod (incompetech.com)가 작곡한 아래 네 곡을 [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)으로 사용했습니다. 원본 파일은 편집하지 않았습니다. 게임 안에서 곡별로 음량을 낮추고 반복 재생합니다.

| 곡과 원본 출처 | 사용 장면 |
| --- | --- |
| [I Knew a Guy](https://www.incompetech.com/music/royalty-free/index.html?isrc=USUAN1100199) | 타이틀, VIP 별실 프롤로그, 손님 소개, 목표 달성과 재도전 메뉴, 엔딩 |
| [Deadly Roulette](https://incompetech.com/music/royalty-free/index.html?Search=Search&isrc=USUAN1600033) | 진우의 손목 잡기 연습과 대결 |
| [On the Ground](https://incompetech.com/music/royalty-free/index.html?isrc=USUAN1400030) | 백태건과의 대결 |
| [Darkening Developments](https://incompetech.com/music/royalty-free/index.html?Search=Search&isrc=USUAN1100267) | 노 선생과의 대결 |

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

## 문서

- [게임 규칙과 조작](docs/GAMEPLAY.md) — VIP 별실 입장부터 연습, 세 손님과의 대결, 퇴장까지
- [게임 설계 결정](docs/DECISIONS.md) — 손님마다 자금을 새로 받는 이유, 선반과 손님별 단서
- [개발 기록과 검증 결과](docs/DEVELOPMENT.md) — 파산과 재도전, 14라운드 모의 진행과 Mac 실행 범위
