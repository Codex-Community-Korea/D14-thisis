using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace BottomDeal.UI
{
    public sealed partial class DealerTable
    {
        public enum Page { Title, Intro, Table, Cleared, Failed, Ending, Prologue, Departure, Epilogue }
        public Page ScreenPage { get; private set; }
        public int StageIndex { get; private set; }
        public Func<int, int> SeedForStage { get; set; } = _ => Environment.TickCount;

        public Texture2D titleLogo;
        private RectTransform menu, prologue, introduction, fan;
        private RawImage wordmark, hero;
        private Text chapter, heading, description, target, action;
        private Image primary, primaryFace, home, menuPressed, dusk;
        private float pageStart;
        private bool titleVisited, playOpening;
        private bool pressedBeforeReveal, signedOff;

        private void BuildMenu()
        {
            menu = Rect(transform,"Campaign",0,0,1920,1080);
            menu.anchorMin = menu.anchorMax = Vector2.one * .5f;
            menu.anchoredPosition = Vector2.zero;
            menu.gameObject.AddComponent<RectMask2D>();
            float h = 1920f * clubTable.height / clubTable.width;
            var room = Rect(menu,"Private room",0,(1080-h)/2,1920,h).gameObject.AddComponent<RawImage>();
            room.texture = clubTable;
            dusk = Box(menu,"Dusk",0,0,1920,1080,Shade);
            wordmark = Rect(menu,"Club title",600,156,720,480).gameObject.AddComponent<RawImage>();
            wordmark.texture = titleLogo;
            wordmark.raycastTarget = false;
            BuildPrologue();
            BuildIntroduction();
            BuildTutorial();
            BuildLedger();
            BuildEpilogue();

            primary = Box(menu,"Advance",0,0,320,88,Color.clear);
            primaryFace = AdvanceFace(primary.rectTransform,290,60,28,out action,out _);
            home = Box(menu,"Back to title",0,0,202,94,Shade,art.Panel);
            Label(home.transform,"타이틀로",0,0,202,94,30,Paper);
        }

        private void BuildPrologue()
        {
            prologue = Rect(menu,"Prologue",0,0,1920,1080);
            Box(prologue,"Low light",0,0,1900,1080,new Color(.01f,.065f,.075f,.94f),art.ShadowFalloff);
            const TextAnchor left = TextAnchor.MiddleLeft;
            Label(prologue,"VIP 별실",154,172,850,108,78,Gold,true,left);
            string[] lines = {
                "나도 도박꾼이었다. 본전을 찾으려 빌린 돈마저 잃었다.",
                "카지노에 진 빚을 갚으려 VIP 별실의 딜러가 됐다.",
                "세 손님 모두 목표액을 채우면 빚이 사라진다."
            };
            for (int i=0; i<lines.Length; ++i)
                Label(prologue,lines[i],158,335+86*i,1350,68,40,Paper,i==lines.Length-1,left);
        }

        private void BuildIntroduction()
        {
            introduction = Rect(menu,"Meet guest",0,0,1920,1080);
            Box(introduction,"Lamp light",-260,-248,1510,1510,new Color(1,.67f,.32f,.76f),art.Glow);
            Box(introduction,"Shadow",162,0,1758,1080,new Color(.012f,.06f,.065f,.95f),art.ShadowFalloff,180);
            hero = Rect(introduction,"Portrait",62,83,860,860).gameObject.AddComponent<RawImage>();
            fan = Rect(introduction,"Hidden ace",207,290,570,500);
            for (int i=0; i<3; ++i)
            {
                var card = new CardView(this,fan,0,0,306);
                card.Show(art,i==2 ? new Rules.Card(Rules.Suit.Spades,1) : (Rules.Card?)null);
            }
            const TextAnchor left = TextAnchor.MiddleLeft;
            chapter = Label(introduction,"",1000,157,800,54,32,Gold,true,left);
            heading = Label(introduction,"",992,218,800,147,112,Paper,true,left);
            description = Label(introduction,"",1000,396,820,136,36,Paper,false,left);
            description.lineSpacing = 1.22f;
            Box(introduction,"Rule",1000,559,745,2,new Color(1,.85f,.59f,.45f));
            target = Label(introduction,"",1000,584,850,60,32,Gold,true,left);
            itemGuide = Rect(introduction,"Dealing order",1000,646,880,94);
            Label(itemGuide,"손님에게 먼저 주고, 그다음 딜러가 받습니다.\n16점 이하면 한 장 더 받습니다.",0,0,880,94,29,Muted,true,left);
        }

        private void ShowPage(Page page)
        {
            CloseSoundSettings();
            ScreenPage = page;
            pageStart = GameTime;
            menuPressed = null;
            pressedBeforeReveal = signedOff = false;
            pressed = null;
            mutePressed = false;
            itemSound.Stop();
            UpdateAttemptSound(false);
            UpdateWarning(false,false);
            bool morning = page == Page.Epilogue;
            epilogue.gameObject.SetActive(morning);
            if (morning) SetMusic(morningMusic,MorningVolume);
            else SetMusic(backgroundMusic,.2f);
            bool title = page == Page.Title;
            bool opening = page == Page.Prologue;
            bool intro = page == Page.Intro;
            bool failed = page == Page.Failed;
            bool ending = page == Page.Ending;
            bool result = failed || ending || page == Page.Cleared;
            surface.gameObject.SetActive(false);
            menu.gameObject.SetActive(true);
            muteButton.gameObject.SetActive(true);
            settingsButton.gameObject.SetActive(title);
            wordmark.gameObject.SetActive(title);
            prologue.gameObject.SetActive(opening);
            introduction.gameObject.SetActive(intro);
            resultScene.gameObject.SetActive(result);
            home.gameObject.SetActive(failed || intro || opening);
            dusk.color = new Color(.008f,.035f,.05f,title ? .31f : intro ? .43f : opening ? .36f : .69f);
            if (title)
            {
                playOpening = !titleVisited;
                titleVisited = true;
                StageIndex = 0;
                Game = null;
                Array.Clear(clearScores,0,clearScores.Length);
            }
            if (intro)
            {
                hero.texture = guest.idlePortrait;
                hero.enabled = hero.texture != null;
                fan.gameObject.SetActive(!hero.enabled);
                chapter.text = $"손님   {StageIndex+1:00}   /   {guests.Length:00}";
                heading.text = guest.displayName;
                description.text = StageIndex == 0
                    ? "첫 손님은 진우. 반대쪽 소매로 들어가는 손을 보세요.\n손님과 딜러 모두 17~21점이면 자동으로 멈춥니다.\n자기 패가 21점을 넘으면 그 판을 잃습니다."
                    : guest.introduction;
                target.text = $"{guest.rounds}라운드    시작 {Funds(guest.startingFunds)}    목표 {Funds(guest.goal)}    패 선택 {guest.pressure.choiceSeconds:0.#}초";
                itemGuide.gameObject.SetActive(StageIndex==0);
            }
            if (result) ShowLedger(failed,ending);
            primaryFace.color = AdvanceFill;
            action.fontSize = 28;
            action.text = morning ? "전부 읽기" : title ? "시작하기" : opening ? "첫 손님 맞기" :
                intro ? StageIndex == 0 ? "연습으로" : "승부 시작" :
                failed ? "다시 도전" : ending ? "카지노 나가기" : "다음 손님";
            var button = morning ? new Vector2(351,-906) : title ? new Vector2(960,-779) : opening ? new Vector2(375,-840) :
                intro ? new Vector2(1217,-842) : new Vector2(failed ? 843 : 960,-945);
            primary.rectTransform.anchoredPosition = button;
            home.rectTransform.anchoredPosition = button + new Vector2(346,0);
            SamplePage();
        }

        private void Advance(bool sawBalance)
        {
            var previous = ScreenPage;
            switch (ScreenPage)
            {
                case Page.Epilogue:
                    if (GameTime - pageStart < .35f) return;
                    if (!storyComplete || !sawBalance)
                    {
                        pageStart = GameTime - StoryDuration;
                        SamplePage();
                        PlayProgressChime();
                        return;
                    }
                    ShowPage(Page.Title);
                    break;
                case Page.Title:
                    ShowPage(Page.Prologue);
                    break;
                case Page.Prologue: ShowPage(Page.Intro); break;
                case Page.Cleared: StageIndex++; ShowPage(Page.Intro); break;
                case Page.Ending:
                    if (!sawBalance)
                    {
                        signedOff = true;
                        SamplePage();
                        menuPressed = null;
                    }
                    else BeginDeparture();
                    break;
                case Page.Intro:
                case Page.Failed:
                    StartStage(SeedForStage(StageIndex), ScreenPage == Page.Intro && StageIndex == 0);
                    break;
            }
            // Completing the signature reveal alone does not advance the page.
            if (ScreenPage != previous) PlayProgressChime();
        }

        private bool TryDemoShortcut()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) return false;
            for (int i = 0; i < guests.Length && i < 3; i++)
            {
                if (!keyboard[Key.F1 + i].wasPressedThisFrame) continue;
                if (ScreenPage == Page.Departure) RestoreDepartureLedger();
                menuPressed = null;
                // Each jump is a fresh demo run. Skipped guests earn no ledger entries.
                Array.Clear(clearScores, 0, clearScores.Length);
                StageIndex = i;
                StartStage(SeedForStage(i));
                PlayProgressChime();
                return true;
            }
            return false;
        }

        private void UpdateMenu()
        {
            if (ScreenPage == Page.Departure)
            {
                UpdateDeparture();
                return;
            }
            // Inspect the previous frame before sampling this frame's reveal.
            bool sawBalance = ScreenPage == Page.Epilogue ? storyComplete :
                ScreenPage == Page.Ending && balance.gameObject.activeInHierarchy;
            SamplePage();
            var mouse = Mouse.current;
            bool Over(Image item) => mouse != null && item.gameObject.activeSelf &&
                RectTransformUtility.RectangleContainsScreenPoint(item.rectTransform, mouse.position.ReadValue());
            Image hovered = Over(primary) ? primary : Over(home) ? home : null;
            primaryFace.color = hovered == primary ? Color.Lerp(AdvanceFill,Gold,.22f) : AdvanceFill;
            home.color = hovered == home ? Inactive : Shade;
            if (Keyboard.current?.enterKey.wasPressedThisFrame == true)
            {
                bool heldBeforeReveal = menuPressed == primary && pressedBeforeReveal;
                menuPressed = null;
                Advance(sawBalance && !heldBeforeReveal);
                return;
            }
            if (mouse == null) return;
            if (mouse.leftButton.wasPressedThisFrame)
            {
                menuPressed = hovered;
                pressedBeforeReveal = !sawBalance;
            }
            if (!mouse.leftButton.wasReleasedThisFrame) return;
            if (menuPressed != null && menuPressed == hovered)
            {
                if (hovered == home) ShowPage(Page.Title);
                else Advance(sawBalance && !pressedBeforeReveal);
            }
            menuPressed = null;
        }
    }
}
