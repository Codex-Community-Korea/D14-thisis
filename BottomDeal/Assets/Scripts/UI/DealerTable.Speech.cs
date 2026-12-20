using BottomDeal.Rules;
using UnityEngine;
using UnityEngine.UI;

namespace BottomDeal.UI
{
    public sealed partial class DealerTable
    {
        private static readonly string[,] GuestLines =
        {
            { "이 헤드폰이요? 국내에 아직 안 나왔어요.", "카드 줘. 손은 빠르다며.", "오늘은 자네가 카드를 주는군." },
            { "잠깐, 그걸 봤어요?", "눈썰미는 있네.", "그 짧은 틈을 보았군." },
            { "방금 손이 좀 이상했는데요?", "손이 너무 바쁘네.", "자네 손을 좀 더 봐야겠군." },
            { "와, 그 패로 이겨요?", "한 판 따고 끝인 줄 알아?", "허허, 손끝이 참 조용하군." },
            { "봤죠? 방금 그거 계산한 거예요.", "봤냐? 다음 패 줘.", "이번 판은 내가 가져가겠네." },
            { "아까부터 계속 이상했어요.", "됐다. 손 떼.", "자네, 거기까지 하게." }
        };

        private RectTransform speech;
        private Text speechText;
        private int greeted, speechRound, riskCount;
        private bool spokenResult, riskLine;
        private float speechUntil;

        private void ResetSpeech()
        {
            if (Game == null) greeted = 0;
            speechRound = riskCount = 0;
            speechUntil = 0;
            spokenResult = riskLine = false;
            if (speech != null) speech.gameObject.SetActive(false);
        }

        private void SampleSpeech()
        {
            if (Game.Practice != Lesson.None) return;
            if (speechRound != Game.Number)
            {
                speechRound = Game.Number;
                speechUntil = 0;
                spokenResult = false;
            }
            bool result = Game.Round.Result.HasValue || Game.Over;
            bool busy = Game.Attempt.HasValue || Game.CutIn > 0 || (!result && Game.Slow > 0);
            int line = -1;
            if (busy) speechUntil = 0;
            else if (result)
            {
                if (!spokenResult)
                {
                    spokenResult = true;
                    speechUntil = 0;
                    riskLine = false;
                    line = Game.Exposed ? 5 : Game.Caught ? 1 :
                        Game.Round.Result == Outcome.DealerWin ? 3 :
                        Game.Round.Result == Outcome.DealerLoss ? 4 : -1;
                }
            }
            else if (Game.Number == 1 && (greeted & (1 << StageIndex)) == 0)
            {
                greeted |= 1 << StageIndex;
                line = 0;
            }
            else if (riskLine)
            {
                riskLine = false;
                line = 2;
            }
            if (line >= 0)
            {
                if (speech == null)
                {
                    speech = Rect(surface,"Guest speech",106,220,580,74);
                    Box(speech,"Tail",553,26,22,22,Paper,null,45);
                    Box(speech,"Bubble",0,0,570,74,Paper,art.Panel);
                    speechText = Label(speech,"",16,0,538,74,28,Ink);
                    speechText.resizeTextForBestFit = true;
                    speechText.resizeTextMinSize = 23;
                    speechText.resizeTextMaxSize = 28;
                }
                speechText.text = GuestLines[line,StageIndex];
                speechUntil = Time.unscaledTime + 2.5f;
            }
            if (speech != null) speech.gameObject.SetActive(Time.unscaledTime < speechUntil);
        }
    }
}
