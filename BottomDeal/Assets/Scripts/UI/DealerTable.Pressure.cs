using BottomDeal.Rules;
using UnityEngine;
using UnityEngine.UI;

namespace BottomDeal.UI
{
    public sealed partial class DealerTable
    {
        private RawImage portrait;
        private JinReach jinReach;
        private Image lightWash, suspicionBar, timeBar;
        private Text timerDetail, clock, gaze, suspicion, risk, timerTitle, reaction;
        private RectTransform banner;
        private float timeoutUntil;
        private int tenths;

        private Image Meter(float x, float y, float width, Color color)
        {
            Box(surface,"Track",x,y,width,10,Inactive);
            var bar = Box(surface,"Level",x,y,width,10,color,art.Panel);
            bar.type = Image.Type.Filled;
            bar.fillMethod = Image.FillMethod.Horizontal;
            bar.fillOrigin = 0;
            return bar;
        }

        private void BuildPressure()
        {
            BuildTells();
            StatusPanel("Timer",86,680,326,72);
            StatusIcon("Stopwatch",101,687,Gold,"...###...","....#..#.","..#####..",".#..#..#.","#...#...#","#...#...#","#....#..#",".#.....#.","..#####..");
            timerTitle = Label(surface,"",148,682,116,48,25,Paper,false,TextAnchor.MiddleLeft);
            clock = Label(surface,"",263,682,133,48,35,Gold,true,TextAnchor.MiddleRight);
            clock.resizeTextForBestFit = true;
            clock.resizeTextMinSize = 25;
            clock.resizeTextMaxSize = 35;
            timerDetail = Label(surface,"",60,626,378,48,25,Paper);
            OutlinePile(timerDetail);
            timeBar = Meter(102,733,294,Gold);
            StatusIcon("Eye",1508,184,Mint,"...####...","..#....#..",".#..##..#.","#..####..#",".#..##..#.","..#....#..","...####...");
            suspicion = Label(surface,"",1556,173,137,48,26,Paper,true,TextAnchor.MiddleLeft);
            gaze = Label(surface,"",1693,173,71,48,25,Paper,true);
            suspicionBar = Meter(1773,192,91,Mint);
            risk = Label(surface,"",1510,218,354,44,23,Muted,false,TextAnchor.MiddleLeft);

            const int width = 808, padding = 32;
            banner = Rect(surface,"Response",(1920-width)/2,320,width,106);
            Box(banner,"Ink",0,0,width,106,Navy,art.Panel);
            Box(banner,"Edge",20,0,width-40,3,Gold);
            Box(banner,"Edge",20,103,width-40,3,Gold);
            reaction = Label(banner,"",padding,0,width-2*padding,106,43,Gold);
            reaction.horizontalOverflow = HorizontalWrapMode.Wrap;
            reaction.resizeTextForBestFit = true;
            reaction.resizeTextMinSize = 30;
            reaction.resizeTextMaxSize = 43;
        }

        private void RefreshPressure()
        {
            var lesson = Game.Practice;
            var plan = Game.Attempt;
            bool active = (lesson == Lesson.None || Game.PracticingDeal) && !Game.Over && !Game.Round.Result.HasValue;
            bool alert = active && Game.Look == Gaze.Alert;
            bool gap = active && Game.Look == Gaze.Gap;
            lightWash.color = alert ? new Color(1,.05f,.04f,1) :
                gap ? new Color(.12f,.85f,.87f,.6f) : new Color(1,.55f,.23f,.68f);
            bool success = lesson == Lesson.Caught || Game.CutIn > 0 && Game.Caught;
            if (!Reaching)
            {
                jinReach.StopReach();
                portrait.uvRect = new Rect(0, 0, 1, 1);
                var pose = success ? guest.caughtPortrait :
                    alert ? guest.alertPortrait : gap ? guest.gapPortrait : guest.idlePortrait;
                portrait.texture = pose != null ? pose : guest.idlePortrait;
                portrait.enabled = portrait.texture != null;
            }
            RefreshTells();
            gaze.color = alert ? Coral : gap ? Mint : Paper;
            gaze.text = !active ? "시선" : alert ? "경계" : gap ? "빈틈" : "보통";
            suspicion.text = $"의심 {Game.Suspicion}%";
            float level = Mathf.Clamp01(Game.Suspicion / 100f);
            suspicionBar.fillAmount = level;
            suspicion.color = suspicionBar.color = level < .5f
                ? Color.Lerp(Mint,Gold,level * 2f)
                : Color.Lerp(Gold,new Color32(255,96,82,255),level * 2f - 1f);
            risk.text = active ? $"확인 또는 밑장   +{Game.Risk}%" :
                lesson != Lesson.None ? "연습 기록은 본게임 전 초기화" : "라운드 종료";
            if (plan?.Kind == Trick.Switch && !Game.Fake)
                guestRow.At(plan.Value.Index).Show(art,plan.Value.Card);
            banner.gameObject.SetActive(Game.CutIn > 0 || lesson == Lesson.Caught || lesson == Lesson.Missed);
            reaction.color = success ? Gold : Coral;
            reaction.text = lesson != Lesson.None ? success ? "속임수 적발!" : "놓쳤습니다" :
                success ? $"속임수 적발!     {Change(Game.CatchDelta)}" :
                $"잘못 짚었습니다    {Change(Game.CatchDelta)}    의심 +{guest.pressure.falseRisk}%";
            tenths = -1;
            UpdatePressure();
        }

        private bool Reaching => StageIndex == 0 && (Game.Practice == Lesson.Reach ||
            Game.Attempt?.Kind == Trick.Sleeve && !Game.Fake);

        private void UpdateSleeve()
        {
            // Read the live catch window so peeking and gaze changes cannot restart the reach.
            if (!Reaching) return;
            // Round only the render time: subtracting floats can turn 206 ms into 205.99997 ms.
            float elapsed = Game.CatchSeconds - Game.Window;
            float seconds = Mathf.Round(elapsed * 1_000_000f) / 1_000_000f;
            jinReach.Sample(seconds, guest.reachSheet, guest.sleevePortrait);
        }

        private void UpdatePressure()
        {
            UpdateSleeve();
            SamplePeeks();
            UpdateTells();
            SampleRestingGuest();
            bool practice = Game.Practice != Lesson.None;
            bool ended = Game.Over || Game.Round.Result.HasValue;
            bool paused = Game.Slow > 0 || Game.CutIn > 0;
            timerTitle.text = practice ? Game.Practice switch
            {
                Lesson.Peek => "밑장 확인",
                Lesson.Deal => "밑장 빼기",
                Lesson.Item => "아이템",
                Lesson.Complete => "연습 완료",
                _ => "적발 연습"
            } :
                timeoutUntil > Time.unscaledTime ? "다음 패" :
                ended ? "패 선택" : paused ? "시간 정지" :
                "남은 시간";
            string detail = practice || ended ? "" :
                timeoutUntil > Time.unscaledTime ? $"시간 초과   의심 +{guest.pressure.timeoutRisk}%" :
                Game.WhiskyLeft > 0 ? $"위스키   빈틈 {Mathf.Ceil(Game.WhiskyLeft * 10) / 10:0.0}초" :
                Game.RoundItem == ActiveItem.TimeBank ? $"회중시계   적발 {Game.CatchSeconds:0.00}초" :
                Game.RoundItem == ActiveItem.Shuffle ? $"칩 셔플   경계 +{guest.pressure.shuffleRisk}%" : "";
            timerDetail.text = detail;
            timerDetail.enabled = detail.Length > 0;
            // Round display noise at exact tenths without changing the rule clock.
            int micros = Mathf.RoundToInt(Game.Seconds * 1000000f);
            int value = Game.Seconds > 0 ? Mathf.Max(1, (micros + 99999) / 100000) : 0;
            if (tenths != value)
            {
                tenths = value;
                clock.text = practice ? Game.Practice switch
                {
                    Lesson.Peek => "E",
                    Lesson.Deal => "R",
                    Lesson.Item => "1   2   3",
                    Lesson.Ready or Lesson.Complete => "Enter",
                    Lesson.Watch => "소매 주시",
                    Lesson.Reach => "Space",
                    Lesson.Caught => "성공",
                    Lesson.Missed => "놓침",
                    _ => ""
                } : ended ? "종료" : $"{value / 10}.{value % 10}초";
            }
            timeBar.fillAmount = ended || practice ? 0 : Mathf.Clamp01(Game.Seconds / guest.pressure.choiceSeconds);
            bool urgent = value <= 30;
            timeBar.color = clock.color = paused ? Mint : Gold;
            UpdateCountdown(urgent && !practice && !ended, paused);
            SampleReadout();

            if (Game.Attempt?.Kind == Trick.Switch)
            {
                float progress = 1 - Game.Window / Game.CatchSeconds;
                float pulse = Mathf.Sin(progress * Mathf.PI);
                var card = guestRow.At(Game.Attempt.Value.Index).Root;
                card.anchoredPosition = new Vector2(card.anchoredPosition.x, -64 - 8*pulse);
            }
            SampleChangedCard();
            SampleResponse();
        }
    }
}
