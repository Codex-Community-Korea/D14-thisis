using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace BottomDeal.UI
{
    public sealed partial class DealerTable
    {
        private const string MusicKey = "BottomDeal.MusicPercent";
        private const string EffectsKey = "BottomDeal.EffectsPercent";
        private const string MutedKey = "BottomDeal.Muted";
        private AudioSource[] effects;
        private int musicPercent, effectsPercent;
        private Image settingsButton, soundShade, soundPanel, soundReset, soundMute, soundClose;
        private Text soundMuteLabel;
        private Image soundPressed;
        private VolumeRow musicRow, effectsRow, selectedRow, dragRow;
        private bool soundDirty;

        private sealed class VolumeRow
        {
            public RectTransform Track;
            public Image Fill, Thumb;
            public Text Title, Value;
        }

        private void BuildSoundSettings(RectTransform overlay)
        {
            effects = new[] { entrance, rustle, verdict, warning, suspicionRise, cardSounds, itemSound };
            settingsButton = Box(menu,"Settings",1449,46,216,62,Plaque,art.Panel);
            Label(settingsButton.transform,"환경설정",8,0,140,62,26,Paper);
            Label(settingsButton.transform,"Tab",146,0,62,62,22,Gold);

            soundShade = Box(overlay,"Sound backdrop",0,0,1920,1080,new Color32(2,8,14,186));
            soundPanel = Box(soundShade.transform,"Sound settings",538,275,844,530,new Color32(9,37,38,255),art.Panel);
            var panel = soundPanel.transform;
            Label(panel,"소리 설정",58,34,340,70,46,Paper,true,TextAnchor.MiddleLeft);
            Label(panel,"방향키로 조절",485,46,301,54,25,Muted,false,TextAnchor.MiddleRight);
            Box(panel,"Rule",58,121,728,2,Brass);
            musicRow = BuildVolumeRow(panel,"배경음악",152);
            effectsRow = BuildVolumeRow(panel,"효과음",252);
            selectedRow = musicRow;

            Box(panel,"Rule",58,376,728,2,AdvanceRim);
            soundMute = Box(panel,"Toggle mute",58,414,210,70,Ink,art.Panel);
            soundMuteLabel = Label(soundMute.transform,"",0,0,210,70,27,Paper);
            soundReset = Box(panel,"Default volumes",286,414,162,70,Ink,art.Panel);
            Label(soundReset.transform,"기본값",0,0,162,70,27,Muted);
            soundClose = Box(panel,"Close settings",536,414,250,70,AdvanceRim,art.Panel);
            var close = Box(soundClose.transform,"Inset",2,2,246,66,AdvanceFill,art.Panel);
            Label(close.transform,"닫기",0,0,158,66,29,Paper);
            Box(close.transform,"Divider",158,18,2,30,AdvanceRim);
            Label(close.transform,"Enter",160,0,86,66,23,Gold);
            LoadSoundSettings();
            soundShade.gameObject.SetActive(false);
        }

        private VolumeRow BuildVolumeRow(Transform panel, string title, int y)
        {
            var row = new VolumeRow();
            row.Title = Label(panel,title,58,y,165,86,32,Paper,true,TextAnchor.MiddleLeft);
            row.Track = Rect(panel,title+" 조절",239,y,414,86);
            Box(row.Track,"Track",0,37,414,12,new Color32(62,91,89,255),art.Panel);
            row.Fill = Box(row.Track,"Level",0,37,414,12,Gold);
            row.Fill.rectTransform.pivot = new Vector2(0,.5f);
            row.Fill.rectTransform.anchoredPosition = new Vector2(0,-43);
            row.Thumb = Box(row.Track,"Handle",0,24,20,38,Paper,art.Panel);
            row.Value = Label(panel,"",665,y,121,86,32,Paper,true,TextAnchor.MiddleRight);
            return row;
        }

        private void LoadSoundSettings()
        {
            musicPercent = Mathf.Clamp(PlayerPrefs.GetInt(MusicKey,100),0,100);
            effectsPercent = Mathf.Clamp(PlayerPrefs.GetInt(EffectsKey,100),0,100);
            SetMuted(PlayerPrefs.GetInt(MutedKey,0) == 1);
            ApplySoundLevels();
        }

        private void SaveSoundSettings()
        {
            PlayerPrefs.SetInt(MusicKey,musicPercent);
            PlayerPrefs.SetInt(EffectsKey,effectsPercent);
            PlayerPrefs.SetInt(MutedKey,verdict.mute ? 1 : 0);
            PlayerPrefs.Save();
            soundDirty = false;
        }

        private void ApplySoundLevels()
        {
            music.volume = trackVolume * musicPercent / 100f;
            foreach (var source in effects) source.volume = effectsPercent / 100f;
            ShowLevel(musicRow,musicPercent);
            ShowLevel(effectsRow,effectsPercent);
            soundMuteLabel.text = verdict.mute ? "소리 켜기" : "소리 끄기";
            soundMuteLabel.color = verdict.mute ? Gold : Paper;
        }

        private void ShowLevel(VolumeRow row, int percent)
        {
            row.Value.text = percent + "%";
            row.Title.color = row.Value.color = row == selectedRow ? Gold : Paper;
            row.Fill.color = verdict.mute ? DisabledInk : row == selectedRow ? Gold : Muted;
            float level = row.Track.rect.width * percent / 100f;
            row.Fill.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,level);
            row.Thumb.rectTransform.anchoredPosition = new Vector2(level,-43);
        }

        private void ChangeVolume(int percent)
        {
            percent = Mathf.Clamp(percent,0,100);
            if (percent == (selectedRow == musicRow ? musicPercent : effectsPercent)) return;
            if (selectedRow == musicRow) musicPercent = percent;
            else effectsPercent = percent;
            soundDirty = true;
            ApplySoundLevels();
        }

        private void CancelSoundDrag()
        {
            soundPressed = null;
            dragRow = null;
            if (soundDirty) SaveSoundSettings();
        }

        private void CloseSoundSettings()
        {
            CancelSoundDrag();
            soundShade.gameObject.SetActive(false);
        }

        // Modal input is consumed here, including the release that closes the panel.
        private bool UpdateSoundSettings()
        {
            var kb = Keyboard.current;
            var mouse = Mouse.current;
            Vector2 point = mouse == null ? default : mouse.position.ReadValue();
            bool Over(RectTransform rect) => mouse != null && RectTransformUtility.RectangleContainsScreenPoint(rect,point);
            bool down = mouse?.leftButton.wasPressedThisFrame == true;
            bool up = mouse?.leftButton.wasReleasedThisFrame == true;
            bool tab = kb?.tabKey.wasPressedThisFrame == true;
            if (!soundShade.gameObject.activeSelf)
            {
                bool over = Over(settingsButton.rectTransform);
                settingsButton.color = over ? Inactive : Plaque;
                if (down && over) soundPressed = settingsButton;
                bool open = tab || (up && over && soundPressed == settingsButton);
                if (up) soundPressed = null;
                if (!open) return soundPressed == settingsButton;
                menuPressed = soundPressed = null;
                mutePressed = false;
                selectedRow = musicRow;
                ApplySoundLevels();
                soundShade.gameObject.SetActive(true);
                return true;
            }

            if (kb != null && (kb.escapeKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame))
            {
                CloseSoundSettings();
                return true;
            }
            if (kb != null && dragRow == null)
            {
                if (tab || kb.upArrowKey.wasPressedThisFrame || kb.downArrowKey.wasPressedThisFrame)
                {
                    selectedRow = selectedRow == musicRow ? effectsRow : musicRow;
                    ApplySoundLevels();
                }
                int step = kb.rightArrowKey.wasPressedThisFrame ? 5 : kb.leftArrowKey.wasPressedThisFrame ? -5 : 0;
                if (step != 0) ChangeVolume((selectedRow == musicRow ? musicPercent : effectsPercent) + step);
            }
            soundMute.color = Over(soundMute.rectTransform) ? Inactive : Ink;
            soundReset.color = Over(soundReset.rectTransform) ? Inactive : Ink;
            soundClose.color = Over(soundClose.rectTransform) ? Gold : AdvanceRim;
            if (down)
            {
                soundPressed = Over(soundMute.rectTransform) ? soundMute : Over(soundReset.rectTransform) ? soundReset :
                    Over(soundClose.rectTransform) ? soundClose : !Over(soundPanel.rectTransform) ? soundShade : null;
                dragRow = Over(musicRow.Track) || Over(musicRow.Thumb.rectTransform) ? musicRow :
                    Over(effectsRow.Track) || Over(effectsRow.Thumb.rectTransform) ? effectsRow : null;
                if (dragRow != null && selectedRow != dragRow)
                {
                    selectedRow = dragRow;
                    ApplySoundLevels();
                }
            }
            if (dragRow != null && mouse != null && (down || up || mouse.leftButton.isPressed))
            {
                var track = dragRow.Track;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(track,point,null,out var local);
                ChangeVolume(Mathf.RoundToInt(100f * Mathf.InverseLerp(track.rect.xMin,track.rect.xMax,local.x)));
            }
            if (up)
            {
                if (soundPressed == soundMute && Over(soundMute.rectTransform))
                {
                    SetMuted(!verdict.mute);
                    soundDirty = true;
                    ApplySoundLevels();
                }
                if (soundPressed == soundReset && Over(soundReset.rectTransform))
                {
                    musicPercent = effectsPercent = 100;
                    SetMuted(false);
                    soundDirty = true;
                    ApplySoundLevels();
                }
                if ((soundPressed == soundClose && Over(soundClose.rectTransform)) ||
                    (soundPressed == soundShade && !Over(soundPanel.rectTransform))) CloseSoundSettings();
                else CancelSoundDrag();
            }
            return true;
        }
    }
}
