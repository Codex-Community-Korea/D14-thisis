using BottomDeal.Rules;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace BottomDeal.UI
{
    public sealed partial class DealerTable
    {
        public AudioClip caughtSound, mistakeSound, countdownSound, winSound, lossSound, suspicionSound;
        public AudioClip backgroundMusic, startChime, attemptSound;
        public AudioClip peekSound, guestDealSound, dealerDealSound;
        public AudioClip whiskySound, watchSound, shuffleSound;
        private AudioSource itemSound, entrance, rustle;
        private bool attemptActive;
        private AudioSource cardSounds;
        private AudioSource verdict, warning, music, suspicionRise;
        private int previousSuspicion;
        private BlackjackRound soundedRound;
        private bool warningIssued, warningPaused, mutePressed;
        private bool dealerInterrupted, dealerWarned;
        private int resumeSample = -1;
        private Image muteButton;
        private Text muteLabel;

        private void BuildAudio()
        {
            verdict = gameObject.AddComponent<AudioSource>();
            warning = gameObject.AddComponent<AudioSource>();
            suspicionRise = gameObject.AddComponent<AudioSource>();
            cardSounds = gameObject.AddComponent<AudioSource>();
            itemSound = gameObject.AddComponent<AudioSource>();
            entrance = gameObject.AddComponent<AudioSource>();
            entrance.playOnAwake = false;
            entrance.clip = startChime;
            rustle = gameObject.AddComponent<AudioSource>();
            rustle.playOnAwake = false;
            rustle.clip = attemptSound;
            itemSound.playOnAwake = false;
            cardSounds.playOnAwake = false;
            verdict.playOnAwake = warning.playOnAwake = suspicionRise.playOnAwake = false;
            suspicionRise.clip = suspicionSound;
            warning.clip = countdownSound;
            // Menus and all three guests share one music channel and one mute state.
            music = gameObject.AddComponent<AudioSource>();
            music.playOnAwake = false;
            music.loop = true;
            var overlay = Rect(transform,"Sound controls",0,0,1920,1080);
            overlay.anchorMin = overlay.anchorMax = Vector2.one * .5f;
            overlay.anchoredPosition = Vector2.zero;
            muteButton = Box(overlay,"Sound",1679,46,202,62,Plaque,art.Panel);
            muteLabel = Label(muteButton.transform,"소리 끄기",0,0,202,62,26,Muted);
            BuildSoundSettings(overlay);
        }

        private void PlayProgressChime()
        {
            if (!entrance.mute && entrance.clip != null) entrance.Play();
        }

        private void UpdateAttemptSound(bool active)
        {
            // Peeking, a gaze change or a longer catch window can refresh the same motion.
            if (active == attemptActive) return;
            attemptActive = active;
            if (!active) rustle.Stop();
            else if (!rustle.mute && rustle.clip != null) rustle.Play();
        }

        private void PlayItemSound(ActiveItem item)
        {
            if (itemSound.mute) return;
            var clip = item switch
            {
                ActiveItem.Whisky => whiskySound,
                ActiveItem.TimeBank => watchSound,
                ActiveItem.Shuffle => shuffleSound,
                _ => null
            };
            if (clip == null) return;
            itemSound.clip = clip;
            // The recording peaks 35 ms in, when the glasses meet at 340 ms.
            if (item == ActiveItem.Whisky) itemSound.PlayDelayed(.305f);
            else itemSound.Play();
        }

        private void PlayDeal(bool toGuest)
        {
            if (cardSounds.mute) return;
            cardSounds.clip = toGuest ? guestDealSound : dealerDealSound;
            cardSounds.Play();
        }

        private const float MusicGain = 3f;
        private float trackVolume;
        private void SetMusicVolume(float level)
        {
            trackVolume = Mathf.Clamp01(level * MusicGain);
            music.volume = trackVolume * musicPercent / 100f;
        }

        private void SetMusic(AudioClip track, float volume)
        {
            SetMusicVolume(volume);
            if (music.clip == track && music.isPlaying) return;
            music.Stop();
            music.clip = track;
            if (track != null) music.Play();
        }

        private void UpdateMuteButton(Mouse mouse)
        {
            if (mouse == null || !muteButton.gameObject.activeSelf) return;
            bool over = RectTransformUtility.RectangleContainsScreenPoint(
                muteButton.rectTransform, mouse.position.ReadValue());
            muteButton.color = over ? Color.Lerp(Plaque, Paper, .16f) : Plaque;
            if (mouse.leftButton.wasPressedThisFrame) mutePressed = over;
            if (!mouse.leftButton.wasReleasedThisFrame) return;
            bool toggle = mutePressed && over;
            mutePressed = false;
            if (!toggle) return;
            SetMuted(!verdict.mute);
            SaveSoundSettings();
        }

        private void SetMuted(bool muted)
        {
            music.mute = muted;
            foreach (var source in effects) source.mute = muted;
            muteLabel.text = verdict.mute ? "소리 켜기" : "소리 끄기";
            muteLabel.color = verdict.mute ? Gold : Muted;
            if (verdict.mute)
            {
                foreach (var source in effects) source.Stop();
                resumeSample = -1;
            }
        }

        private void UpdateSuspicionSound()
        {
            // Compare the final value once, even when one action changes it in several steps.
            bool increased = Game.Suspicion > previousSuspicion;
            previousSuspicion = Game.Suspicion;
            if (Game.Exposed || Game.Bankrupt) suspicionRise.Stop();
            else if (increased && Game.Practice == Lesson.None && !suspicionRise.mute)
                suspicionRise.Play();
        }

        private void PlayVerdict(AudioClip clip)
        {
            if (verdict.mute) return;
            verdict.clip = clip;
            if (clip == caughtSound) verdict.PlayDelayed(SlapImpact);
            else verdict.Play();
        }

        private void UpdateCountdown(bool urgent, bool paused)
        {
            // A hidden card gives the guest a separate clock. Keep the dealer's
            // warning position even if that guest also reaches the warning zone.
            bool interrupted = Game.SuspendedDealerSeconds.HasValue && !Game.Over;
            if (interrupted != dealerInterrupted)
            {
                dealerInterrupted = interrupted;
                if (interrupted)
                {
                    dealerWarned = warningIssued;
                    resumeSample = warning.isPlaying ? warning.timeSamples : -1;
                }
                else
                {
                    warning.Stop();
                    warningIssued = dealerWarned && urgent;
                    warningPaused = false;
                    // Refresh runs just before the guest's last card starts moving.
                    // Resume only on the next live tick of the dealer's clock.
                    if (urgent) return;
                }
            }
            UpdateWarning(urgent,paused);
        }

        private void UpdateWarning(bool urgent, bool paused)
        {
            // A draw, timeout or turn change resets the clock above the warning threshold.
            if (!urgent)
            {
                if (warningIssued) warning.Stop();
                warningIssued = warningPaused = false;
                if (!dealerInterrupted) resumeSample = -1;
                return;
            }
            if (paused != warningPaused)
            {
                warningPaused = paused;
                if (paused) warning.Pause();
                else warning.UnPause();
            }
            if (paused) return;
            if (!dealerInterrupted && resumeSample >= 0)
            {
                warning.timeSamples = resumeSample;
                resumeSample = -1;
            }
            // A mute during the deal discards the saved position, but the
            // dealer's original warning still counts as issued.
            else if (warningIssued) return;
            warningIssued = true;
            if (!warning.mute) warning.Play();
        }
    }
}
