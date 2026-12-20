using System;
using System.Collections.Generic;
using BottomDeal.Rules;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;

namespace BottomDeal.UI
{
    [RequireComponent(typeof(Canvas), typeof(CanvasScaler))]
    public sealed partial class DealerTable : MonoBehaviour
    {
        public GuestProfile[] guests;
        public GuestProfile guest => guests[StageIndex];
        public Font regular, bold;
        public Stage Game { get; private set; }

        private readonly Dictionary<Move, ControlView> controls = new Dictionary<Move, ControlView>();
        private TableArt art;
        private RectTransform surface;
        private Text score, progress, message, roundResult, roundCount, deckCount;
        private Image scoreBar;
        private CardView top, bottom;
        private Row guestRow, dealerRow;
        private const float DealSeconds = .16f;
        private RectTransform moving;
        private Vector2 destination;
        private float finishTime;
        private Move? pressed;
        private InputAction tableButtons;
        private readonly List<(double time, int order, Key key, bool down, Vector2 point)> tableInputs =
            new List<(double, int, Key, bool, Vector2)>();
        private static readonly (Key key, Move move)[] Keys =
        {
            (Key.Space, Move.Catch), (Key.Q, Move.PeekTop),
            (Key.W, Move.TakeTop), (Key.E, Move.PeekBottom), (Key.R, Move.TakeBottom),
            (Key.Enter, Move.Continue)
        };

        private void Awake()
        {
            GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            art = new TableArt();
            BuildTable();
            BuildCabinet();
            BuildMenu();
            BuildAudio();
            ShowPage(Page.Title);
        }

        private void OnEnable()
        {
            tableButtons = new InputAction(type: InputActionType.PassThrough);
            foreach (var binding in Keys)
                tableButtons.AddBinding("<Keyboard>/" + binding.key);
            for (int i = 1; i <= Supplies.Length; i++)
            {
                tableButtons.AddBinding("<Keyboard>/" + i);
                tableButtons.AddBinding("<Keyboard>/numpad" + i);
            }
            tableButtons.AddBinding("<Mouse>/leftButton");
            tableButtons.performed += QueueTableInput;
            tableButtons.Enable();
        }

        private void OnDisable()
        {
            CancelSoundDrag();
            if (Suspended) ResumeClock();
            tableButtons?.Dispose();
            tableButtons = null;
            tableInputs.Clear();
            pressed = null;
        }

        private void OnDestroy() => art?.Dispose();

        private void QueueTableInput(InputAction.CallbackContext input)
        {
            if (Suspended || ScreenPage != Page.Table || moving != null) return;
            bool down = input.ReadValueAsButton();
            if (input.control is KeyControl key && down && key.device == Keyboard.current)
                tableInputs.Add((input.time, tableInputs.Count, key.keyCode, true, default));
            else if (input.control.device is Mouse mouse && mouse == Mouse.current)
                tableInputs.Add((input.time, tableInputs.Count, Key.None, down, mouse.position.ReadValue()));
        }

        public void StartStage(int seed, bool practice = false)
        {
            CloseSoundSettings();
            ResetSpeech();
            FinishDeal();
            ScreenPage = Page.Table;
            muteButton.gameObject.SetActive(false);
            menu.gameObject.SetActive(false);
            surface.gameObject.SetActive(true);
            tableInputs.Clear();
            pressed = null;
            verdict.Stop();
            cardSounds.Stop();
            itemSound.Stop();
            suspicionRise.Stop();
            previousSuspicion = 0;
            mutePressed = false;
            dealerInterrupted = false;
            UpdateWarning(false,false);
            SetMusic(guest.music,guest.musicVolume);
            Game = new Stage(seed, guest.rounds, guest.goal, guest.points, guest.pressure, practice && StageIndex == 0, guest.startingFunds);
            timeoutUntil = 0;
            Refresh();
        }

        private void Update()
        {
            if (Suspended)
            {
                // Discard the frame that restored focus, including its click and elapsed time.
                if (!lostFocus && !appPaused) ResumeClock();
                return;
            }
            if (ScreenPage == Page.Title && UpdateSoundSettings()) return;
            if (TryDemoShortcut()) return;
            UpdateMuteButton(Mouse.current);
            if (ScreenPage != Page.Table)
            {
                UpdateMenu();
                return;
            }
            SampleCabinetEffect();
            if (moving != null)
            {
                float remaining = finishTime - GameTime;
                SampleDeal(1f - Mathf.Clamp01(remaining / DealSeconds));
                // Inputs stay locked for this frame, but only the 160 ms deal pauses the clock.
                if (remaining < 0f)
                {
                    if (!AdvanceTableClock(Mathf.Min(-remaining, Time.unscaledDeltaTime))) return;
                    UpdatePressure();
                    SampleSpeech();
                }
                else
                {
                    SampleRestingGuest();
                    SampleReadout();
                }
                return;
            }

            if (!ProcessTableInputs(Time.unscaledTimeAsDouble, Time.unscaledDeltaTime)) return;

            UpdatePressure();
            SampleSpeech();
            var mouse = Mouse.current;
            HoverItem(mouse);
            Move? hovered = mouse == null ? null : TableControlAt(mouse.position.ReadValue());
            foreach (var pair in controls)
            {
                var view = pair.Value;
                if (!view.Root.gameObject.activeSelf) continue;
                view.Background.color = hovered == pair.Key ? Color.Lerp(view.Base, Color.white, .18f) : view.Base;
            }
        }

        private bool ProcessTableInputs(double end, float elapsed)
        {
            bool allowContinue = !Game.Caught || Game.CutIn <= 0;
            if (!allowContinue) pressed = null;
            // Process presses before the deadlines later in the same frame.
            double cursor = end - elapsed;
            tableInputs.Sort((a, b) => a.time == b.time ? a.order.CompareTo(b.order) : a.time.CompareTo(b.time));
            bool advance = true;
            foreach (var input in tableInputs)
            {
                double time = Math.Clamp(input.time, cursor, end);
                advance = AdvanceTableClock((float)(time - cursor));
                if (!advance) break;
                cursor = time;
                if (ApplyTableInput(input.key, input.down, input.point, allowContinue)) break;
            }
            tableInputs.Clear();

            // A deal or page transition owns the rest of this frame.
            return advance && ScreenPage == Page.Table && moving == null &&
                AdvanceTableClock((float)(end - cursor));
        }

        private bool AdvanceTableClock(float elapsed)
        {
            bool guestTurn = Game.Round.CurrentTurn == Turn.Guest;
            int timeouts = Game.Timeouts;
            int count = Game.Deck.Count;
            if (Game.Tick(elapsed)) Refresh();
            if (Game.Timeouts == timeouts) return true;

            pressed = null;
            timeoutUntil = GameTime + 1.3f;
            if (count != Game.Deck.Count) AnimateCard(guestTurn);
            return false;
        }

        private Move? TableControlAt(Vector2 point)
        {
            Move? hovered = null;
            foreach (var pair in controls)
            {
                var view = pair.Value;
                if (view.Root.gameObject.activeSelf && view.Enabled &&
                    RectTransformUtility.RectangleContainsScreenPoint(view.Root, point))
                    hovered = pair.Key;
            }
            return hovered;
        }

        private bool ApplyTableInput(Key key, bool down, Vector2 point, bool allowContinue)
        {
            if (key == Key.None)
            {
                Move? hovered = TableControlAt(point);
                if (hovered == Move.Continue && !allowContinue) hovered = null;
                if (down)
                {
                    pressed = hovered;
                    return false;
                }

                bool clicked = pressed.HasValue && pressed == hovered;
                pressed = null;
                if (clicked) Act(hovered.Value);
                return clicked;
            }

            // No EventSystem submit binding. A focused button cannot also consume Space.
            foreach (var binding in Keys)
            {
                if (key != binding.key || !controls[binding.move].Enabled ||
                    (binding.move == Move.Continue && !allowContinue)) continue;
                pressed = null;
                Act(binding.move);
                return true;
            }

            if (Game.CanChooseItem)
            {
                for (int i = 0; i < Supplies.Length; i++)
                {
                    if (key != Key.Digit1 + i && key != Key.Numpad1 + i) continue;
                    UseItem(Supplies[i]);
                    return true;
                }
            }
            return false;
        }

        // Input timestamps stay in Unity's real-time domain. Presentation clocks
        // exclude time away from the window, even when the OS suspends updates.
        private bool lostFocus, appPaused, audioWasPaused;
        private double? suspendedAt;
        private double suspendedDuration;
        internal bool Suspended => suspendedAt.HasValue;
        private float GameTime => (float)((suspendedAt ?? Time.unscaledTimeAsDouble) - suspendedDuration);

        private void OnApplicationFocus(bool focused)
        {
            lostFocus = !focused;
            if (lostFocus) SuspendClock();
        }

        private void OnApplicationPause(bool paused)
        {
            appPaused = paused;
            if (paused) SuspendClock();
        }

        private void SuspendClock()
        {
            if (Suspended) return;
            suspendedAt = Time.unscaledTimeAsDouble;
            audioWasPaused = AudioListener.pause;
            AudioListener.pause = true;
            CancelSoundDrag();
            tableInputs.Clear();
            pressed = null;
            mutePressed = false;
            menuPressed = null;
        }

        private void ResumeClock()
        {
            suspendedDuration += Time.unscaledTimeAsDouble - suspendedAt.Value;
            suspendedAt = null;
            AudioListener.pause = audioWasPaused;
        }

        private void Act(Move move)
        {
            if (Game.CutIn > 0) return;
            if (Game.Over)
            {
                if (move == Move.Continue)
                {
                    ShowPage(!Game.Cleared ? Page.Failed :
                        StageIndex == guests.Length - 1 ? Page.Ending : Page.Cleared);
                    PlayProgressChime();
                }
                return;
            }
            bool toGuest = Game.Round.CurrentTurn == Turn.Guest;
            int before = Game.Suspicion;
            if (!Game.TryMove(move)) return;
            if (Game.Practice == Lesson.None && Game.Suspicion > before &&
                (move == Move.PeekTop || move == Move.PeekBottom || move == Move.TakeBottom) &&
                ++riskCount % 3 == 0) riskLine = true;
            if (!Game.Exposed && !cardSounds.mute && (move == Move.PeekTop || move == Move.PeekBottom))
                cardSounds.PlayOneShot(peekSound);
            if (move == Move.Continue)
            {
                timeoutUntil = 0;
                PlayProgressChime();
            }
            if (move == Move.Catch && !Game.Exposed && !Game.Bankrupt)
                PlayVerdict(Game.Practice == Lesson.Caught || Game.Caught ? caughtSound : mistakeSound);
            Refresh();
            if (Game.Exposed) return;
            if (move != Move.TakeTop && move != Move.TakeBottom) return;
            AnimateCard(toGuest, move == Move.TakeBottom);
        }

        private static string Funds(int value) => "$" + value.ToString("N0", System.Globalization.CultureInfo.InvariantCulture);
        private static string Change(int delta) => (delta < 0 ? "-" : delta > 0 ? "+" : "") + Funds(Mathf.Abs(delta));

        private string LessonEffect() => Game.Item switch
        {
            ActiveItem.Whisky => $"위스키로 의심이 {Game.Suspicion}%로 줄고 {guest.pressure.whiskySeconds:0.#}초간 빈틈이 생겨요.",
            ActiveItem.TimeBank => $"회중시계로 이번 판 적발 시간이 {Game.CatchSeconds:0.00}초로 늘었어요.",
            _ => $"칩 셔플로 이번 판 경계 중 의심 증가량이 {Game.Risk}%p로 줄었어요."
        };

        private void Refresh()
        {
            UpdateAttemptSound(Game.Practice == Lesson.Reach || Game.Attempt.HasValue);
            UpdateSuspicionSound();
            var round = Game.Round;
            bool finished = round.Result.HasValue || Game.Over;
            if (finished && !Game.Caught && soundedRound != round)
            {
                soundedRound = round;
                if (Game.Exposed || Game.Bankrupt || round.Result == Outcome.DealerLoss) PlayVerdict(lossSound);
                else if (round.Result == Outcome.DealerWin) PlayVerdict(winSound);
            }
            bool lesson = Game.Practice != Lesson.None;
            bool giving = round.CurrentTurn == Turn.Guest;
            roundCount.text = Game.Practice switch
            {
                Lesson.None => $"라운드   {Game.Number}  /  {guest.rounds}",
                Lesson.Peek or Lesson.Deal => "연습   2 / 3     의심 관리",
                Lesson.Item or Lesson.Complete => "연습   3 / 3     아이템",
                _ => "연습   1 / 3     속임수 적발"
            };
            score.text = Funds(Game.Score);
            progress.text = $"목표  {Funds(guest.goal)}";
            scoreBar.fillAmount = (float)Game.Score / guest.goal;
            deckCount.text = $"남은 카드   {Game.Deck.Count}장";
            RememberSlots();
            guestRow.Show(this, round.Guest, round.GuestTotal, giving);
            RememberDestinations();
            dealerRow.Show(this, round.Dealer, round.DealerTotal, round.CurrentTurn == Turn.Dealer);
            top.Show(art, Game.TopKnown ? Game.Deck.Top : null);
            bottom.Show(art, Game.BottomKnown ? Game.Deck.Bottom : null);

            bool showingCatch = Game.Caught && Game.CutIn > 0;
            message.gameObject.SetActive(!finished);
            roundResult.gameObject.SetActive(finished && !showingCatch);
            foreach (var pair in controls)
            {
                bool next = pair.Key == Move.Continue;
                var view = pair.Value;
                bool showNext = finished || Game.Practice is Lesson.Ready or Lesson.Complete;
                view.Enabled = next ? showNext && !showingCatch : Game.Can(pair.Key);
                bool visible = !lesson || (Game.PracticingDeal ? view.Enabled : pair.Key == Move.Catch);
                view.Root.anchoredPosition = lesson ? new Vector2(960,view.Home.y) : view.Home;
                view.Root.gameObject.SetActive(next ? view.Enabled : !showNext && visible);
                view.Base = view.Enabled ? view.Normal : Inactive;
                view.Background.color = view.Base;
                view.Caption.color = view.Enabled ? view.Ink : DisabledInk;
                view.Key.color = next ? Gold : view.Caption.color;
            }
            controls[Move.Continue].Caption.text = Game.Practice == Lesson.Complete ? "본게임 시작" :
                lesson ? "연습 시작" : Game.Over ? "결과 확인" : "다음 라운드";
            lessonItems.gameObject.SetActive(Game.Practice == Lesson.Item);
            message.color = giving ? Gold : Mint;
            RefreshPressure();
            RefreshCabinet();
            if (Game.Exposed)
            {
                roundResult.color = Coral;
                roundResult.text = StageIndex == 2 ? $"{guest.displayName}에게 속임수를 들켰습니다    /    의심 100%" :
                    "게임 오버    /    의심이 100%에 도달했습니다";
                return;
            }
            if (Game.Bankrupt)
            {
                roundResult.color = Coral;
                string loss = round.Result.HasValue ? $"딜러 패배   {Change(Game.Delta)}" :
                    $"잘못 짚었습니다   {Change(Game.CatchDelta)}";
                roundResult.text = $"파산    /    {loss}    /    남은 자금 $0";
                return;
            }
            if (RefreshTutorial()) return;
            if (!finished)
            {
                message.text = giving ? $"{guest.displayName}에게 카드를 주세요" :
                    "딜러 차례입니다. 한 장 더 받으세요";
                if (Game.Slow > 0) message.text = "패가 바뀌었습니다    /    " + message.text;
                return;
            }

            if (Game.Caught)
            {
                string result = Game.Cleared ? "목표 달성" : Game.Over ? "목표 미달" : "라운드 종료";
                roundResult.text = showingCatch ? "" : $"속임수 적발   {Change(Game.CatchDelta)}    /    {result}";
                roundResult.color = Game.Over && !Game.Cleared ? Coral : Gold;
                return;
            }
            bool missedGoal = Game.Over && !Game.Cleared;
            string stage = Game.Cleared ? "목표 달성    /    " : missedGoal ? "이번 판    " : "";
            string summary = missedGoal ? $"\n최종 목표 미달    {Funds(Game.Score)} / {Funds(guest.goal)}" : "";
            roundResult.color = round.Result == Outcome.DealerLoss || Game.Over && !Game.Cleared ? Coral : Gold;
            if (round.Result == Outcome.DealerLoss)
            {
                string loss = Blackjack.IsBust(round.DealerTotal)
                    ? $"딜러 합계 {round.DealerTotal}점으로 21점 초과"
                    : $"17점부터 자동 멈춤  /  손님 {round.GuestTotal} 대 딜러 {round.DealerTotal}  ({round.GuestTotal - round.DealerTotal}점 차)";
                roundResult.text = $"{stage}{loss}  /  패배 {Change(Game.Delta)}{summary}";
                return;
            }
            string verdict = round.Result == Outcome.DealerWin ? "딜러 승리" : "무승부";
            string reason = Blackjack.IsBust(round.GuestTotal) ? "손님 버스트" : $"{round.GuestTotal} 대 {round.DealerTotal}";
            roundResult.text = $"{stage}{reason}    {verdict}   {Change(Game.Delta)}{summary}";
        }
    }
}
