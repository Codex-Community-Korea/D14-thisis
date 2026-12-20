using BottomDeal.Rules;
using UnityEngine;

namespace BottomDeal.UI
{
    public sealed partial class DealerTable
    {
        [System.Serializable]
        public sealed class GestureArt
        {
            public Texture2D sleeve, fakeSleeve, swap, fakeSwap;
            public Texture2D hide, fakeHide;
            internal bool Complete(bool noh) => sleeve && fakeSleeve && swap && fakeSwap &&
                (!noh || (hide && fakeHide));
        }

        public GestureArt dokaMotion=new GestureArt(), nohMotion=new GestureArt();
        private RectTransform motionRoot;
        private GuestPart motionFace, motionBody, motionArm, motionCard;
        private Stage motionStage;
        private int motionId;
        private float motionMs=-1;
        private bool motionReal;

        // At the beginning of UpdateTells: if (SampleGuestMotion()) return;
        // RefreshTells still owns the card row. The parent RawImage is disabled
        // as a Graphic only, leaving its child graphics in the same draw order.
        private bool SampleGuestMotion()
        {
            if (motionStage!=Game)
            {
                motionStage=Game;
                motionMs=-1;
            }
            bool noh=StageIndex==2;
            var set=noh?nohMotion:dokaMotion;
            if (StageIndex==0 || set==null || !set.Complete(noh) || !guest.idlePortrait ||
                !guest.alertPortrait || !guest.gapPortrait || !guest.caughtPortrait)
            {
                if (motionRoot && motionRoot.gameObject.activeSelf)
                {
                    motionRoot.gameObject.SetActive(false);
                    portrait.enabled=portrait.texture!=null;
                }
                return false;
            }

            if (!motionFace)
            {
                var root=motionRoot=Rect(portrait.rectTransform,"Guest motion",0,0,610,610);
                motionFace=GuestPart.Create(root,GuestPart.Part.Face);
                motionBody=GuestPart.Create(root,GuestPart.Part.Body);
                motionArm=GuestPart.Create(root,GuestPart.Part.Arm);
                motionCard=GuestPart.Create(root,GuestPart.Part.Card);
            }
            if (!motionRoot.gameObject.activeSelf) motionRoot.gameObject.SetActive(true);
            portrait.enabled=false;
            guestName.enabled=false;
            cuff.gameObject.SetActive(false);

            // On exposure Noh looks straight at the dealer, both hands on the felt.
            if (noh && Game.Exposed)
            {
                motionMs=-1;
                var alert=new GuestMotion.Pose(2,0);
                motionFace.Show(guest.alertPortrait,alert,-1);
                motionBody.Show(guest.idlePortrait,alert,-1);
                motionArm.enabled=motionCard.enabled=false;
                return true;
            }

            // Catch clears Attempt before the next UI refresh. Keep the last
            // displayed hand until the reaction ends, even on a false call.
            bool frozen=Game.CutIn>0;
            if (Game.Attempt.HasValue)
            {
                var trick=Game.Attempt.Value.Kind;
                motionId=(noh?2:0)+(trick==Trick.Sleeve?0:trick==Trick.Switch?1:2);
                motionMs=Mathf.Clamp(1000*(Game.CatchSeconds-Game.Window),0,noh?699:1099);
                motionReal=!Game.Fake;
            }
            else if (!frozen) motionMs=-1;

            bool active=motionMs>=0;
            bool caught=frozen && Game.Caught;
            Gaze gaze=Game.Over || Game.Round.Result.HasValue ? Gaze.Normal : Game.Look;
            var face=caught?guest.caughtPortrait:gaze==Gaze.Alert?guest.alertPortrait:
                gaze==Gaze.Gap?guest.gapPortrait:guest.idlePortrait;
            var pose=new GuestMotion.Pose(active?motionId:noh?2:0,Mathf.Max(0,motionMs));
            var arm=pose.Left?set.fakeSleeve:motionId==4?set.fakeHide:set.fakeSwap;
            var card=pose.Left?set.sleeve:motionId==4?set.hide:set.swap;
            motionFace.Show(face,pose,-1);
            motionBody.Show(guest.idlePortrait,pose,active?0:-1);
            motionArm.Show(active?arm:null,pose,motionMs);
            motionCard.Show(active && motionReal && (!caught || noh)?card:null,pose,motionMs);
            return true;
        }
    }
}
