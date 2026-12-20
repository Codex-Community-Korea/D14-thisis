using BottomDeal.Rules;
using UnityEngine;
using UnityEngine.UI;

namespace BottomDeal.UI
{
    public sealed partial class DealerTable
    {
        private RectTransform tutorialExample;
        private Text tutorialExampleTitle, tutorialExampleBody;

        private void BuildTutorial()
        {
            tutorialExample = Box(surface,"Practice comparison",54,400,382,176,Plaque,art.Panel).rectTransform;
            Box(tutorialExample,"Edge",19,18,3,140,Brass);
            tutorialExampleTitle = Label(tutorialExample,"",37,17,322,44,29,Gold,true,TextAnchor.MiddleLeft);
            tutorialExampleBody = Label(tutorialExample,"",37,65,322,93,26,Paper,false,TextAnchor.MiddleLeft);
            tutorialExampleBody.lineSpacing = 1.12f;
            tutorialExample.gameObject.SetActive(false);
        }

        private bool RefreshTutorial()
        {
            var step = Game.Practice;
            bool comparing = step is Lesson.Peek or Lesson.Deal;
            tutorialExample.gameObject.SetActive(comparing);
            if (step == Lesson.None) return false;

            if (comparing)
            {
                bool peek = step == Lesson.Peek;
                tutorialExampleTitle.text = peek ? "윗장 확인  Q" : "윗장 배분  W";
                tutorialExampleBody.text = peek
                    ? "예시: 윗장만 보고 덱에 둡니다.\n경계 중엔 의심이 더 오르고\n빈틈엔 의심이 오르지 않아요."
                    : "예시: 손님 차례에 W를 누르면\n윗장이 손님에게 갑니다.\n윗장을 주면 의심이 낮아져요.";
            }
            if (step is Lesson.Watch or Lesson.Caught or Lesson.Missed)
                controls[Move.Catch].Root.gameObject.SetActive(false);
            if (step == Lesson.Item) RefreshLessonItems();

            message.text = step switch
            {
                Lesson.Ready => "Enter로 연습을 시작하세요.",
                Lesson.Watch => "진우의 반대쪽 소매를 보세요.",
                Lesson.Reach => "지금 Space로 테이블을 쳐서 속임수를 적발하세요.",
                Lesson.Caught => "속임수를 적발했습니다.",
                Lesson.Missed => "속임수를 놓쳤습니다.",
                Lesson.Peek => "E키로 밑장을 확인하세요.\n손님이 볼 때 패를 확인하면 의심이 오릅니다.",
                Lesson.Deal => $"예시: 진우 6점에 밑장 5를 주면 11점입니다.\nR키로 진우에게 밑장을 주세요.  /  밑장 확인 후 의심 {Game.Suspicion}%",
                Lesson.Item => $"<color=#85EED4>진우 합계 {Game.Round.GuestTotal}점</color>   /   의심 {Game.Suspicion}%   /   100%면 발각됩니다.\n키보드 위쪽이나 숫자 패드에서 1, 2, 3 중 하나를 골라 이번 판에 써 보세요.",
                Lesson.Complete => LessonEffect() + $"\n본게임: 새 패, 자금 {Funds(guest.startingFunds)}, 의심 0%, 손님당 아이템 1회",
                _ => ""
            };
            return true;
        }
    }
}
