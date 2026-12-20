# BOTTOM DEAL

손님 몰래 밑장을 빼고, 손님의 속임수는 잡아내는 1인칭 블랙잭 딜러 게임입니다.

**Campus War: AI Game Build** | 2026년 12월 20일 | 서울대학교 39동

| 조 | 팀 번호 | 팀명 |
| --- | --- | --- |
| D조 | D14 | thisis |

## 어느 카드를 주시겠어요?

손님의 합계는 15입니다. 윗장 5를 주면 손님은 20에서 멈춥니다. 밑장 8을 주면 23으로 버스트합니다. 그런데 지금 손님이 덱을 보고 있습니다.

딜러는 손님의 시선을 피해 밑장을 쓸 때를 고릅니다. 그러는 사이 손님도 소매에 손을 넣을 수 있습니다. **내 패를 고르는 순간에도 상대의 손을 살펴야 합니다.**

## 다섯 키로 한 판 진행하기

W와 S로 윗장과 밑장을 확인하고, Q와 E로 어느 장을 뺄지 고릅니다. 손님이 속이는 순간에는 Space로 손목을 잡습니다. 손님과 딜러 모두 17~21이면 자동으로 멈춥니다.

## 진의 소매에서 노선생의 마지막 한 장까지

진의 손목을 한 번 잡아 보는 연습으로 시작합니다. 독아는 빈손으로도 속이는 척하고, 노선생은 이미 받은 패를 한 장 숨기기도 합니다. 손님이 바뀔 때마다 한 장을 고를 시간은 10초에서 8초, 6초로 줄어듭니다.

| 손님 | 최대 라운드 | 목표 점수 | 살펴볼 곳 |
| --- | ---: | ---: | --- |
| 진 | 4 | 1,200점 | 반대쪽 소매로 들어가는 손 |
| 독아 | 5 | 2,500점 | 손가락 사이의 카드와 테이블 위 숫자, 무늬 |
| 노선생 | 5 | 4,000점 | 손에 든 카드와 테이블에 남은 장수 |

## 개발 현황

현재 공개 브랜치에는 소개와 개발 문서만 있습니다. 게임 소스, 실행 파일과 음원은 포함하지 않습니다.

- **Unity 플레이 검사** — 손님이 한눈파는 상태로 본게임의 속임수를 끄고 모의 입력으로 14라운드를 진행했습니다. 세 손님의 목표를 차례로 달성하고 엔딩에서 타이틀로 돌아왔습니다. 진짜와 가짜 동작은 별도로 검사했습니다.
- **화면과 조작** — 진의 연습, 윗장과 밑장 선택, 자동 정산과 재도전을 구현했습니다. 진의 표정과 소매 동작, 독아의 기본 자세에 도트 그림을 적용했습니다. 노선생은 이름으로 표시하며 독아와 노선생의 손동작에는 임시 표시를 씁니다.
- **화면 전환과 신호** — 소개와 결과 화면에서 제목이 움직이고 조명이 바뀌어도 버튼은 제자리에 있습니다. 대결 중에는 손님의 시선이 바뀌면 밑줄이 나타나고, 의심이 오르거나 내리면 [변화량이 잠깐 표시됩니다](docs/GAMEPLAY.md#빈틈을-기다릴까-지금-나눠-줄까).
- **Mac 실행** — 세 손님과 배경음악 4곡, 효과음 9개를 담은 Apple Silicon용 로컬 앱에서 한글 타이틀까지 확인했습니다. 화면 전환을 개선한 버전도 같은 지점까지 실행했습니다. Mac에서의 직접 조작과 완주, 실제 청취는 아직 확인하지 않았습니다.

## 배경음악

Kevin MacLeod (incompetech.com)가 작곡한 아래 네 곡을 [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)으로 사용했습니다. 원본 파일은 편집하지 않았습니다. 게임 안에서 곡별로 음량을 낮추고 반복 재생합니다.

| 곡과 원본 출처 | 사용 장면 |
| --- | --- |
| [I Knew a Guy](https://www.incompetech.com/music/royalty-free/index.html?isrc=USUAN1100199) | 타이틀, 손님 소개, 목표 달성과 재도전 메뉴, 엔딩 |
| [Deadly Roulette](https://incompetech.com/music/royalty-free/index.html?Search=Search&isrc=USUAN1600033) | 진의 손목 잡기 연습과 대결 |
| [On the Ground](https://incompetech.com/music/royalty-free/index.html?isrc=USUAN1400030) | 독아와의 대결 |
| [Darkening Developments](https://incompetech.com/music/royalty-free/index.html?Search=Search&isrc=USUAN1100267) | 노선생과의 대결 |

## 카드 효과음

패를 확인할 때와 카드를 나눠 줄 때 서로 다른 소리가 납니다. 배분음은 카드를 받는 쪽에 따라 달라집니다. 세 음원은 모두 Freesound에 [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/)으로 공개된 자료입니다.

| 사용 장면 | 원본 | 제작자 | 사용 구간 |
| --- | --- | --- | --- |
| 패 확인 | [Cards Loose shuffle with drawing and placing a single card](https://freesound.org/people/Cultureshock007/sounds/719539/) | Cultureshock007 | 63.679~63.859초 |
| 손님에게 배분 | [slideCard00](https://freesound.org/people/SilverDubloons/sounds/817575/) | SilverDubloons | 0.161~0.321초 |
| 딜러에게 배분 | [Card slide](https://freesound.org/people/BapttX/sounds/843344/) | BapttX | 0.261~0.421초 |

고음질 미리듣기 MP3에서 위 구간을 잘라 저음과 피크를 줄였습니다. 시작 5ms와 끝 18ms에 페이드를 적용하고 확인음은 -30 LUFS, 배분음은 -29 LUFS로 맞췄습니다.

## 문서

- [게임 규칙과 조작](docs/GAMEPLAY.md) — 진의 연습부터 세 손님의 대결과 재도전까지
- [게임 설계 결정](docs/DECISIONS.md) — 다섯 키를 고른 이유, 손님별 단서와 도트 그림
- [개발 기록과 검증 결과](docs/DEVELOPMENT.md) — 같은 덱에서 갈린 두 결말, 14라운드 모의 진행과 Mac 실행 범위
