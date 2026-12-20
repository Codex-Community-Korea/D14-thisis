using System;

namespace BottomDeal.Rules
{
    public enum Move { PeekTop, PeekBottom, TakeTop, TakeBottom, Catch, Continue }
    public enum ActiveItem { None, Whisky, TimeBank, Shuffle }

    public sealed partial class Stage
    {
        private readonly int stageSeed;
        public Deck Deck { get; private set; }
        public BlackjackRound Round { get; private set; }
        public int Number { get; private set; }
        public int Score { get; private set; }
        public int Delta { get; private set; }
        public bool TopKnown { get; private set; }
        public bool BottomKnown { get; private set; }
        public bool Bankrupt => Score == 0;
        public bool Exposed => Suspicion >= 100;
        public bool Cleared => !Exposed && Round.Result.HasValue && Score >= goal;
        public bool Over => Bankrupt || Exposed || Cleared || (Round.Result.HasValue && Number >= rounds);

        // The allowance belongs to this guest. Effects expire with the current hand.
        public ActiveItem Item { get; private set; }
        private int itemRound;
        public ActiveItem RoundItem => itemRound == Number && !Over && !Round.Result.HasValue
            ? Item : ActiveItem.None;
        public bool CanChooseItem => Item == ActiveItem.None && (Practice == Lesson.None || Practice == Lesson.Item) &&
            !Over && !Round.Result.HasValue && CutIn <= 0 && Slow <= 0;

        public bool TryUseItem(ActiveItem item)
        {
            if (!CanChooseItem || (item != ActiveItem.Whisky && item != ActiveItem.TimeBank &&
                item != ActiveItem.Shuffle)) return false;
            Item = item;
            itemRound = Number;
            if (item == ActiveItem.Whisky)
            {
                ChangeSuspicion(-rules.whiskyReduction);
                Look = Gaze.Gap;
                toasting = true;
                gazeLeft = rules.whiskySeconds;
            }
            // Preserve elapsed motion time. Never open an ended or unscheduled attempt.
            if (item == ActiveItem.TimeBank && Attempt.HasValue && nextAttempt > 0)
                nextAttempt += rules.timeBankSeconds;
            if (Practice == Lesson.Item) SetLesson(Lesson.Complete, 0);
            return true;
        }

        private readonly int rounds;
        private readonly int goal;
        private readonly int points;

        public Stage(int seed, int rounds, int goal, int points, PressureSettings settings = null, bool practice = false,
            int startingFunds = 1000)
        {
            if (rounds < 1 || goal < 1 || points < 1) throw new ArgumentOutOfRangeException();
            if (startingFunds < 1) throw new ArgumentOutOfRangeException(nameof(startingFunds));
            Score = startingFunds;
            stageSeed = seed;
            // Practice uses a separate hand and never advances the live gaze or trick sequence.
            Deck = new Deck(practice ? 116 : seed);
            random = new Random(seed ^ 0x4ac27);
            rules = settings ?? new PressureSettings();
            rules.Validate();
            Practice = practice ? Lesson.Ready : Lesson.None;
            this.rounds = rounds;
            this.goal = goal;
            this.points = points;
            BeginRound();
        }

        private void BeginRound()
        {
            Number++;
            Delta = CatchDelta = 0;
            TopKnown = BottomKnown = false;
            Round = new BlackjackRound(Deck);
            if (Practice == Lesson.None) StartClock();
            else { Look = Gaze.Alert; Seconds = rules.choiceSeconds; }
        }

        public bool Can(Move move)
        {
            if (Over || CutIn > 0) return false;
            if (Practice != Lesson.None)
                return Practice switch
                {
                    Lesson.Ready or Lesson.Complete => move == Move.Continue,
                    Lesson.Reach => move == Move.Catch,
                    Lesson.Peek => move == Move.PeekBottom,
                    Lesson.Deal => move == Move.TakeBottom,
                    _ => false
                };
            if (Round.Result.HasValue) return move == Move.Continue;
            return move switch
            {
                Move.PeekTop => !TopKnown && Deck.Top.HasValue,
                Move.PeekBottom => !BottomKnown && Deck.Bottom.HasValue,
                Move.TakeTop => Deck.Top.HasValue,
                Move.TakeBottom => Deck.Bottom.HasValue,
                Move.Catch => Slow <= 0,
                _ => false
            };
        }

        public bool TryMove(Move move)
        {
            if (!Can(move)) return false;
            if (Practice != Lesson.None)
            {
                switch (Practice)
                {
                    case Lesson.Ready: SetLesson(Lesson.Watch, rules.firstDelay); break;
                    case Lesson.Reach: SetLesson(Lesson.Caught, rules.cutInSeconds); break;
                    case Lesson.Peek:
                    case Lesson.Deal:
                        // Even unusually high risk settings must leave the practice hand playable.
                        ChangeSuspicion(Math.Min(Risk, 99 - Suspicion));
                        BottomKnown = move == Move.PeekBottom;
                        if (!BottomKnown) Round.Hit(DrawSource.Bottom);
                        SetLesson(BottomKnown ? Lesson.Deal : Lesson.Item, 0);
                        break;
                    case Lesson.Complete:
                        SetLesson(Lesson.None, 0);
                        Deck = new Deck(stageSeed);
                        Number = Suspicion = itemRound = 0;
                        Item = ActiveItem.None;
                        BeginRound();
                        break;
                }
                return true;
            }
            if (move == Move.Catch) { CatchWrist(); return true; }
            if (move == Move.PeekTop || move == Move.PeekBottom ||
                move == Move.TakeBottom)
                ChangeSuspicion(Risk);
            if (Exposed) return true;
            switch (move)
            {
                case Move.Continue: BeginRound(); return true;
                case Move.PeekTop: TopKnown = true; return true;
                case Move.PeekBottom: BottomKnown = true; return true;
                case Move.TakeTop: ChangeSuspicion(-rules.honestReduction); break;
            }
            Choose(move);
            return true;
        }

        private void Choose(Move move)
        {
            if (Attempt.HasValue) Schedule();
            Attempt = null;
            Slow = 0;
            var previous = Round.CurrentTurn;
            switch (move)
            {
                case Move.TakeTop: Round.Hit(DrawSource.Top); TopKnown = false; break;
                case Move.TakeBottom: Round.Hit(DrawSource.Bottom); BottomKnown = false; break;
                default: throw new InvalidOperationException();
            }
            NextChoice(previous);
            if (attempts < rules.maxAttempts && float.IsPositiveInfinity(nextAttempt)) Schedule();
            SettleIfFinished();
        }

        private void SettleIfFinished()
        {
            if (Round.Result.HasValue)
            {
                int before = Score;
                Score = Blackjack.Settle(before, points, Round.Result.Value);
                Delta = Score - before;
            }
        }
    }
}
