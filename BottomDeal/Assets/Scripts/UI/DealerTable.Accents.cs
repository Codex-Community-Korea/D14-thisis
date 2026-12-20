using UnityEngine;
using UnityEngine.UI;

namespace BottomDeal.UI
{
    public sealed partial class DealerTable
    {
        private DealSleeve restingLeft;
        private DealSleeve drawHand;
        private const float PickMs=24f, PlaceMs=104f;
        private static readonly Vector2 RestNail=new Vector2(1602+.18f*196,-841-.13f*294);

        // Captions are drawn last. Give just the glyphs a dark outline over the glove.
        private void OutlinePile(Text label)
        {
            var edge = label.gameObject.AddComponent<Outline>();
            edge.effectColor = Navy;
            edge.effectDistance = new Vector2(2,-2);
        }
        public Texture2D dealerSlap;
        private const float SlapImpact=.148f;
        private readonly Image[] catchRays = new Image[5];

        // StartStage already calls FinishDeal. Create just one pair under the
        // deck captions, guidance text and controls, even across retries.
        private void SampleDrawHand(float u, bool under)
        {
            if (!dealerGrip || !bottomPile) return;
            if (!drawHand)
            {
                restingLeft=Rect(surface,"Dealer left",122,841,196,294).gameObject.AddComponent<DealSleeve>();
                restingLeft.texture=dealerGrip;
                restingLeft.raycastTarget=false;
                restingLeft.rectTransform.pivot=new Vector2(.82f,.87f);
                restingLeft.rectTransform.anchoredPosition=new Vector2(122+.82f*196,RestNail.y);
                restingLeft.transform.SetSiblingIndex(topPile.GetSiblingIndex());
                drawHand=Rect(surface,"Dealer right",1602,841,196,294).gameObject.AddComponent<DealSleeve>();
                drawHand.texture=dealerGrip;
                drawHand.uvRect=new Rect(1,0,-1,1);
                drawHand.raycastTarget=false;
                drawHand.rectTransform.pivot=new Vector2(.18f,.87f);
                drawHand.transform.SetSiblingIndex(bottomPile.GetSiblingIndex());
            }
            if (!moving || u>=1)
            {
                drawHand.Reach(RestNail,0);
                return;
            }
            if (drawHand.transform.GetSiblingIndex()!=moving.GetSiblingIndex()+1)
            {
                drawHand.transform.SetAsLastSibling();
                drawHand.transform.SetSiblingIndex(moving.GetSiblingIndex()+1);
            }
            float ms=160*u;
            float reach=DealEase(ms/PickMs);
            float release=TravelEase((ms-PlaceMs)/(160-PlaceMs));
            Vector2 offset=moving.localRotation*new Vector3(.30f*moving.rect.width*moving.localScale.x,
                -.46f*moving.rect.height*moving.localScale.y,0);
            var touch=moving.anchoredPosition+offset;
            float grip=reach*(1-release);
            // The fingertip is locked to the moving corner throughout the carry.
            // On release pull down first, then sweep back to the right.
            var nail=Vector2.Lerp(RestNail,touch,grip);
            nail+=Vector2.down*(4*release*(1-release)*36);
            float approach=(under?8:12)*reach;
            float sweep=DealEase((ms-PickMs)/(PlaceMs-PickMs));
            drawHand.Reach(nail,(approach+7*sweep)*(1-release));
        }

        // A smooth velocity ramp at each end leaves more time for the
        // middle of the stroke. Integral of smoothstep, normalized to [0,1].
        private static float TravelEase(float u)
        {
            u=Mathf.Clamp01(u);
            const float ramp=.24f;
            float a=Mathf.Min(u,1-u),v=a/ramp;
            float d=(a<ramp ? ramp*v*v*v*(1-.5f*v) : a-.5f*ramp)/(1-ramp);
            return u<.5f ? d : 1-d;
        }

        // Strike the felt beside the dealer. The left sleeve stays at its original
        // length regardless of the guest, tell or distance to the portrait.
        private void SampleTableSlap(bool hit,float t)
        {
            if (!restingLeft) return;
            bool active=hit && t<.53f;
            var hand=restingLeft.rectTransform;
            var home=new Vector2(1920-RestNail.x,RestNail.y);
            float lift=active ? DealEase(t/.088f) : 0;
            float drop=Mathf.Clamp01((t-.088f)/(SlapImpact-.088f));
            float hold=1-DealEase((t-.305f)/.225f);
            float above=lift*(1-drop*drop);
            float down=lift*drop*drop*hold;
            float rebound=Mathf.Clamp01((t-SlapImpact)/.082f);
            var at=home+new Vector2(46,29)*above+new Vector2(104,-55)*down;
            at.y+=4*rebound*(1-rebound)*6*down;
            hand.anchoredPosition=at;
            hand.localRotation=Quaternion.Euler(0,0,6*above-3*down);
            restingLeft.texture=active && t>=.055f && t<.425f && dealerSlap ? dealerSlap : dealerGrip;

            float age=t-SlapImpact;
            if (!hit || age<0 || age>=.16f)
            {
                foreach (var ray in catchRays) if (ray) ray.enabled=false;
                return;
            }
            var center=new Vector2(337,-933);
            float spread=DealEase(age/.16f);
            float pulse=1-DealEase((age-.045f)/.115f);
            for (int i=0;i<catchRays.Length;i++)
            {
                if (!catchRays[i]) catchRays[i]=Box(surface,"Table impact",0,0,1,1,Gold);
                var r=catchRays[i];
                r.enabled=true;
                var rot=Quaternion.Euler(0,0,12+i*39);
                r.rectTransform.anchoredPosition=center+(Vector2)(rot*Vector3.right)*(81+23*spread);
                r.rectTransform.localRotation=rot;
                r.rectTransform.sizeDelta=new Vector2((i==2?30:21)*pulse,6);
                var tint=i%2==0?Paper:Gold;
                tint.a=pulse;
                r.color=tint;
            }
        }
    }
}
