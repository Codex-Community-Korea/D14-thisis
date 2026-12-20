using UnityEngine;

namespace BottomDeal
{
    [CreateAssetMenu(menuName = "Bottom Deal/Guest")]
    public sealed class GuestProfile : ScriptableObject
    {
        public string displayName = "진우";
        [TextArea] public string introduction;
        public AudioClip music;
        [Range(0,1)] public float musicVolume = .1f;
        public Texture2D idlePortrait;
        public Texture2D alertPortrait, gapPortrait, sleevePortrait, caughtPortrait;
        public Texture2D reachSheet;
        [Min(1)] public int rounds = 4;
        [Min(1)] public int startingFunds = 1000;
        [Min(1)] public int goal = 2200;
        [Min(1)] public int points = 400;
        public Rules.PressureSettings pressure = new Rules.PressureSettings();
    }
}
