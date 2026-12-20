using BottomDeal.Rules;
using UnityEngine;

namespace BottomDeal.UI
{
    public sealed partial class DealerTable
    {
        private GuestIdle restingJin, restingFace, restingBody;
        private GuestFocus[] jinFocus, guestFocus;
        private Stage focusGame;
        private int focusTarget;
        private float focusStart, focusDuration;
        private Vector3 focusFrom, inkFrom, lightFrom;
        private Vector3 focusPose, focusInk, focusLight;

        private static GuestFocus[] FocusLayers(RectTransform parent) => new[] {
            GuestFocus.Create(parent,0),GuestFocus.Create(parent,1),GuestFocus.Create(parent,2)
        };

        private void PaintFocus(GuestFocus[] layers,bool active,Vector3 rest)
        {
            if (layers==null) return;
            if (!active)
            {
                foreach (var part in layers) if (part.enabled) part.enabled=false;
                return;
            }
            layers[0].Sample(StageIndex,guest.idlePortrait,focusPose,focusInk,rest);
            layers[1].Sample(StageIndex,guest.alertPortrait,focusPose,focusInk,rest);
            layers[2].Sample(StageIndex,guest.gapPortrait,focusPose,focusInk,rest);
        }

        // Read the last displayed shape, including a partially turned head when
        // whisky interrupts a nod. Only a change of target starts a new arc.
        private bool AdvanceFocus(int target,bool allow,float now)
        {
            var end=target==0?Vector3.right:target==1?Vector3.up:Vector3.forward;
            if (Game!=focusGame || !allow)
            {
                focusGame=Game;
                focusTarget=target;
                focusPose=focusInk=focusLight=end;
                focusDuration=0;
                return false;
            }
            if (target!=focusTarget)
            {
                bool turn=target==2 || focusPose.z>.01f;
                focusFrom=focusPose;
                inkFrom=focusInk;
                lightFrom=focusLight;
                focusTarget=target;
                focusStart=now;
                focusDuration=turn?(StageIndex==0?.304f:StageIndex==1?.320f:.268f):
                    (StageIndex==0?.248f:StageIndex==1?.268f:.176f);
            }
            if (focusDuration<=0) return false;
            float u=Mathf.Clamp01((now-focusStart)/focusDuration);
            focusPose=Vector3.Lerp(focusFrom,end,DealEase(u));
            focusInk=Vector3.Lerp(inkFrom,end,DealEase((u-.36f)/.28f));
            focusLight=Vector3.Lerp(lightFrom,end,DealEase(u*1.9f));
            lightWash.color=new Color(1,.55f,.23f,.68f)*focusLight.x+
                new Color(1,.05f,.04f,1)*focusLight.y+new Color(.12f,.85f,.87f,.6f)*focusLight.z;
            if (u<1) return true;
            focusDuration=0;
            return false;
        }

        // Called after UpdateTells and during the 160ms deal. Never tick the
        // game here. Hand, card, catch timing and the risk label stay live.
        private void SampleRestingGuest()
        {
            bool jin=StageIndex==0;
            bool layers=!jin && motionRoot && motionRoot.gameObject.activeSelf &&
                motionFace.enabled && motionBody.enabled;
            bool play=Game.Practice==Lesson.None || Game.PracticingDeal;
            bool choosing=play && !Game.Over && !Game.Round.Result.HasValue;
            int target=!choosing?0:Game.Look==Gaze.Alert?1:Game.Look==Gaze.Gap?2:0;
            bool allow=play && !Game.Over && !(Game.Caught && Game.CutIn>0) &&
                (jin?portrait.enabled:layers) && guest.idlePortrait && guest.alertPortrait && guest.gapPortrait;
            float now=Time.unscaledTime;
            // A false call keeps the current gaze. While Jin reaches, only the light follows it.
            bool movingHead=AdvanceFocus(target,allow,now) && !Reaching;
            bool idle=choosing && !Reaching && Game.Practice==Lesson.None && Game.CutIn<=0 && Game.Slow<=0 &&
                !Game.Attempt.HasValue && (jin || (layers && motionMs<0)) && (movingHead || target==0);
            int frame=idle?Mathf.FloorToInt(now*50):-1;
            if (jin && !restingJin)
            {
                restingJin=portrait.gameObject.AddComponent<GuestIdle>();
                jinFocus=FocusLayers(portrait.rectTransform);
            }
            if (layers && !restingFace)
            {
                restingFace=motionFace.gameObject.AddComponent<GuestIdle>();
                restingBody=motionBody.gameObject.AddComponent<GuestIdle>();
                guestFocus=FocusLayers(motionFace.rectTransform);
            }
            if (restingJin)
            {
                restingJin.Blend(1,jin && movingHead);
                restingJin.Sample(0,0,1254,jin && !movingHead && portrait.texture==guest.idlePortrait?frame:-1);
            }
            if (restingFace)
            {
                int cut=StageIndex==1?822:620;
                restingFace.Blend(1,layers && movingHead);
                restingFace.Sample(StageIndex,0,cut,layers && !movingHead && motionFace.texture==guest.idlePortrait?frame:-1);
                restingBody.Blend(movingHead?focusPose.x:1);
                restingBody.Sample(StageIndex,cut,1254,layers && motionMs<0?frame:-1);
            }
            var rest=movingHead?GuestIdle.Channels(StageIndex,frame):Vector3.zero;
            PaintFocus(jinFocus,jin && movingHead,rest);
            PaintFocus(guestFocus,layers && movingHead,rest);
        }
    }
}
