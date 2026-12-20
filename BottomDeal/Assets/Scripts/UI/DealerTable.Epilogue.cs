using UnityEngine;
using UnityEngine.UI;

namespace BottomDeal.UI
{
    public sealed partial class DealerTable
    {
        public Texture2D morningArt;
        public AudioClip morningMusic;
        private const float MorningVolume = .06f;
        private const float StoryDuration = 9.5f;
        private RectTransform epilogue;
        private RawImage morning;
        private Text firstBus;
        private readonly Text[] paragraphs = new Text[4];
        private bool storyComplete;

        private void BuildEpilogue()
        {
            epilogue = Rect(menu,"First bus",0,0,1920,1080);
            morning = Rect(epilogue,"Outside the club",0,0,1920,1080).gameObject.AddComponent<RawImage>();
            morning.texture = morningArt;
            morning.raycastTarget = false;
            const TextAnchor left = TextAnchor.MiddleLeft;
            firstBus = Label(epilogue,"첫차",128,116,710,110,80,Gold,true,left);
            string[] story = {
                "노 선생이 펜을 내려놓으며 물었다.\n“이제 자네 돈으로 한 판 어때?”",
                "처음 여기서 돈을 빌리던 밤에도\n나는 딱 한 판만 더 할 생각이었다.",
                "“됐습니다. 첫차가 올 시간이라서요.”",
                "집으로 가는 버스 안에서 나는 모처럼\n두 손을 펴고 잠이 들었다."
            };
            int[] top = { 264, 420, 565, 677 };
            for (int i=0; i<story.Length; ++i)
            {
                bool reply = i == 2;
                var line = Label(epilogue,story[i],134,top[i],795,reply ? 72 : 116,
                    39,reply ? Gold : Paper,reply,left);
                line.lineSpacing = 1.2f;
                paragraphs[i] = line;
            }
        }

        private void SampleEpilogue(float t)
        {
            morning.color = Color.Lerp(Navy,Color.white,DealEase(t/.9f));
            firstBus.canvasRenderer.SetAlpha(DealEase(t/.75f));
            for (int i=0; i<paragraphs.Length; ++i)
                paragraphs[i].canvasRenderer.SetAlpha(DealEase((t-.75f-2.65f*i)/.8f));
            storyComplete = t >= StoryDuration;
            action.fontSize = storyComplete ? 28 : 26;
            action.text = storyComplete ? "타이틀로" : "전부 읽기";
        }
    }
}
