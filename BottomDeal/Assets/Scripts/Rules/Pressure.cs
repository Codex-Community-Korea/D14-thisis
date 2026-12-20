using System;

namespace BottomDeal.Rules
{
    public enum Gaze { Alert, Normal, Gap }
    public enum Trick { Sleeve, Switch, Hide }
    public enum Lesson { None, Ready, Watch, Reach, Caught, Missed, Peek, Deal, Item, Complete }

    [Serializable]
    public sealed class PressureSettings
    {
        public float choiceSeconds = 10, gazeSeconds = 3, firstDelay = 2, delayRange = 4;
        public float catchSeconds = 1.6f, slowSeconds = 1.5f, cutInSeconds = .9f;
        public int alertPercent = 25, normalPercent = 30;
        public int alertRisk = 35, normalRisk = 12, honestReduction = 8, timeoutRisk = 15, falseRisk = 25;
        public int maxAttempts = 1, fakePercent, switchPercent, hidePercent;
        public int whiskyReduction = 25, shuffleRisk = 12;
        public float whiskySeconds = 3f, timeBankSeconds = .1f;

        internal void Validate()
        {
            if (choiceSeconds <= 0 || gazeSeconds <= 0 || firstDelay <= 0 || delayRange < 0 ||
                catchSeconds <= 0 || slowSeconds <= 0 || cutInSeconds <= 0 ||
                alertPercent < 0 || normalPercent < 0 || alertPercent + normalPercent > 100 ||
                fakePercent < 0 || fakePercent > 100 || switchPercent < 0 || switchPercent > 100 ||
                hidePercent < 0 || hidePercent > 100 - switchPercent || maxAttempts < 0 ||
                whiskyReduction < 0 || shuffleRisk < 0 || whiskySeconds <= 0 || timeBankSeconds < 0)
                throw new ArgumentOutOfRangeException(nameof(PressureSettings));
        }
    }

    public readonly struct ExchangePlan
    {
        public readonly Trick Kind;
        public readonly int Index;
        public readonly Card Card;

        internal ExchangePlan(Trick kind, int index, Card card)
        {
            Kind = kind;
            Index = index;
            Card = card;
        }
    }

    public sealed partial class Stage
    {
        private readonly PressureSettings rules;
        private readonly Random random;
        // Keep sub-frame precision between ticks. Only the UI and settings use float seconds.
        private double choiceLeft, gazeLeft, attemptLeft, lessonLeft, slowLeft, cutInLeft;
        private double? suspendedDealerLeft;
        private float nextAttempt { get => (float)attemptLeft; set => attemptLeft = value; }
        private bool toasting;
        private int attempts;
        private bool fake;

        public Lesson Practice { get; private set; }
        public bool PracticingDeal => Practice is Lesson.Peek or Lesson.Deal or Lesson.Item or Lesson.Complete;
        public float Seconds { get => (float)choiceLeft; private set => choiceLeft = value; }
        public float? SuspendedDealerSeconds => (float?)suspendedDealerLeft;
        public float Slow { get => (float)slowLeft; private set => slowLeft = value; }
        public int ChangedCard { get; private set; }
        public float CutIn { get => (float)cutInLeft; private set => cutInLeft = value; }
        public int CatchDelta { get; private set; }
        public bool Caught => Round.Result == Outcome.Caught;
        public Gaze Look { get; private set; }
        public int Risk => Look == Gaze.Alert
            ? (RoundItem == ActiveItem.Shuffle ? rules.shuffleRisk : rules.alertRisk)
            : Look == Gaze.Normal ? rules.normalRisk : 0;
        public float CatchSeconds => rules.catchSeconds +
            (RoundItem == ActiveItem.TimeBank ? rules.timeBankSeconds : 0f);
        public float WhiskyLeft => toasting && RoundItem == ActiveItem.Whisky ? (float)gazeLeft : 0;
        public int Suspicion { get; private set; }
        public ExchangePlan? Attempt { get; private set; }
        public bool Fake => Attempt.HasValue && fake;
        public float Window => Practice == Lesson.Reach ? (float)lessonLeft : Attempt.HasValue ? nextAttempt : 0;
        public int Timeouts { get; private set; }

        private void StartClock()
        {
            Seconds = rules.choiceSeconds;
            suspendedDealerLeft = null;
            Slow = CutIn = 0;
            attempts = 0;
            Attempt = null;
            NextGaze();
            Schedule();
        }

        private void NextGaze()
        {
            toasting = false;
            gazeLeft = rules.gazeSeconds;
            int roll = random.Next(100);
            Look = roll < rules.alertPercent ? Gaze.Alert :
                roll < rules.alertPercent + rules.normalPercent ? Gaze.Normal : Gaze.Gap;
        }

        private void ChangeSuspicion(int amount)
        {
            Suspicion = Math.Clamp(Suspicion + amount, 0, 100);
            if (Exposed) Attempt = null;
        }

        private void Schedule()
        {
            nextAttempt = attempts >= rules.maxAttempts ? float.PositiveInfinity :
                rules.firstDelay + (float)random.NextDouble() * rules.delayRange;
        }

        private void BeginAttempt()
        {
            int roll = random.Next(100);
            var kind = roll < rules.switchPercent ? Trick.Switch :
                roll < rules.switchPercent + rules.hidePercent ? Trick.Hide : Trick.Sleeve;
            Attempt = Round.Plan(kind);
            // Try again only when a new choice provides a different hand.
            if (!Attempt.HasValue) { nextAttempt = float.PositiveInfinity; return; }
            attempts++;
            fake = random.Next(100) < rules.fakePercent;
            nextAttempt = CatchSeconds;
        }

        private void Miss()
        {
            if (!fake)
            {
                var turn = Round.CurrentTurn;
                Round.Apply(Attempt.Value);
                ChangedCard = Math.Min(Attempt.Value.Index, Round.Guest.Count - 1);
                if (turn != Round.CurrentTurn) NextChoice(turn);
                Slow = rules.slowSeconds;
                SettleIfFinished();
            }
            Attempt = null;
            Schedule();
        }

        // Hiding a card may interrupt a dealer choice for several guest draws.
        private void NextChoice(Turn previous)
        {
            if (previous == Turn.Dealer && Round.CurrentTurn == Turn.Guest)
                suspendedDealerLeft = choiceLeft;
            Seconds = rules.choiceSeconds;
            if (Round.CurrentTurn == Turn.Dealer && suspendedDealerLeft.HasValue)
                choiceLeft = suspendedDealerLeft.Value;
            if (Round.CurrentTurn != Turn.Guest) suspendedDealerLeft = null;
        }

        private void CatchWrist()
        {
            bool caught = Attempt.HasValue && !fake;
            if (Attempt.HasValue)
            {
                Attempt = null;
                Schedule();
            }
            if (caught)
            {
                Round.EndOnCatch();
                suspendedDealerLeft = null;
                SettleIfFinished();
                CatchDelta = Delta;
            }
            else
            {
                int before = Score;
                Score = Math.Max(0, Score - points);
                CatchDelta = Score - before;
                ChangeSuspicion(rules.falseRisk);
            }
            if (!Exposed && !Bankrupt) CutIn = rules.cutInSeconds;
        }

        private void SetLesson(Lesson phase, float seconds)
        {
            Practice = phase;
            lessonLeft = seconds;
        }

        // A float frame interval (e.g. 1f / 50) can still sum to just under the
        // deadline. Treat a residue of at most one microsecond as the same instant.
        private static double Spend(double left, double step)
        {
            double remaining = left - step;
            return remaining <= 0.000001 ? 0 : remaining;
        }

        // Advance to each deadline in order, including when one frame spans two events.
        // Return true only for state transitions which need a full table refresh.
        public bool Tick(float elapsed)
        {
            bool redraw = false;
            double remaining = elapsed;
            while (remaining > 0 && (cutInLeft > 0 || !Over && !Round.Result.HasValue))
            {
                if (Practice == Lesson.Ready || PracticingDeal) break;
                if (Practice != Lesson.None)
                {
                    double part = Math.Min(lessonLeft, remaining);
                    lessonLeft = Spend(lessonLeft, part);
                    remaining = Spend(remaining, part);
                    if (lessonLeft > 0) break;
                    if (Practice == Lesson.Watch) SetLesson(Lesson.Reach, rules.catchSeconds);
                    else if (Practice == Lesson.Reach) SetLesson(Lesson.Missed, rules.cutInSeconds);
                    else SetLesson(Lesson.Peek, 0);
                    redraw = true;
                    continue;
                }
                if (cutInLeft > 0 || slowLeft > 0)
                {
                    double paused = Math.Min(remaining, Math.Max(cutInLeft, slowLeft));
                    remaining = Spend(remaining, paused);
                    cutInLeft = Spend(cutInLeft, paused);
                    slowLeft = Spend(slowLeft, paused);
                    redraw |= cutInLeft == 0 && slowLeft == 0;
                    continue;
                }

                double step = Math.Min(Math.Min(choiceLeft, remaining), Math.Min(attemptLeft, gazeLeft));
                remaining = Spend(remaining, step);
                choiceLeft = Spend(choiceLeft, step);
                gazeLeft = Spend(gazeLeft, step);
                attemptLeft = Spend(attemptLeft, step);
                if (choiceLeft <= 0)
                {
                    Timeouts++;
                    ChangeSuspicion(rules.timeoutRisk);
                    if (!Exposed) Choose(Move.TakeTop);
                    // The UI starts a card animation here, so do not spend the next choice.
                    return true;
                }
                if (gazeLeft <= 0) { NextGaze(); redraw = true; }
                if (attemptLeft <= 0)
                {
                    if (Attempt.HasValue) Miss();
                    else BeginAttempt();
                    redraw = true;
                }
            }
            return redraw;
        }
    }
}
