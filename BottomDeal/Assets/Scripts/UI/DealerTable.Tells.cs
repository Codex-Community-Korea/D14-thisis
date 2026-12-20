using BottomDeal.Rules;
using UnityEngine;
using UnityEngine.UI;

namespace BottomDeal.UI
{
    // Stand-ins for the guests without approved action portraits. The card alone gives away a real move.
    public sealed partial class DealerTable
    {
        private RectTransform cuff, fingers;
        private CardView held;
        private Text guestName;

        private void BuildTells()
        {
            guestName = Label(surface,"",620,206,680,160,75,Paper);
            cuff = Rect(surface,"Cuff",0,0,122,68);
            held = new CardView(this,cuff,63,-19,62);
            Box(cuff,"Sleeve",0,0,82,68,Navy,art.Panel);
            Box(cuff,"Trim",65,0,6,68,Gold);
            fingers = Rect(cuff,"Fingers",72,8,68,52);
            for (int i=0; i<3; i++)
                Box(fingers,"Finger",0,17*i,61-i*5,15,new Color32(211,155,107,255),art.Panel);
        }

        private void RefreshTells()
        {
            guestName.text = guest.displayName;
            guestName.enabled = guest.idlePortrait == null;
            var plan = Game.Attempt;
            bool show = StageIndex > 0 && plan.HasValue;
            cuff.gameObject.SetActive(show);
            if (!show) return;
            held.Root.gameObject.SetActive(!Game.Fake);
            if (Game.Fake) return;
            held.Show(art,plan.Value.Card);
            if (plan.Value.Kind == Trick.Hide)
                guestRow.At(plan.Value.Index).Root.gameObject.SetActive(false);
        }

        private void UpdateTells()
        {
            if (SampleGuestMotion()) return;
            if (!cuff.gameObject.activeSelf) return;
            var kind = Game.Attempt.Value.Kind;
            float elapsed = Game.CatchSeconds - Game.Window;
            float t = Mathf.SmoothStep(0,1,elapsed/.19f);
            float direction = kind == Trick.Sleeve ? 1 : -1;
            // Keep the temporary cue beside Doka's painted hands until the action poses are approved.
            float cueOffset = guest.idlePortrait != null ? 428 : 230;
            cuff.anchoredPosition = new Vector2(960-direction*(cueOffset-72*t),-550+23*t);
            cuff.localScale = new Vector3(direction,1,1);
            held.Root.localScale = new Vector3(direction,1,1);
            held.Root.localRotation = Quaternion.Euler(0,0,kind == Trick.Hide ? -14 : 18);
            fingers.anchoredPosition = new Vector2(96+14*Mathf.SmoothStep(0,1,(elapsed-.04f)/.18f),-34);
        }
    }
}
