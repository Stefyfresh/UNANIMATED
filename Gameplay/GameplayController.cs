using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using DG.Tweening;
using Rhythm;
using UnityEngine;

namespace UNANIMATED.Gameplay
{
    public static class GameplayController
    {
        public static bool screenShakeOverride;
        public static bool screenRotOverride;
        public static bool screenZoomOverride;
        public static float screenShakeIntensity;
        public static float screenRotIntensity;
        public static float screenZoomIntensity;
        public static float noteDebrisDuration;
        public static bool fadeOutDebris;
        public static bool disableMouseMovement;
        public static FieldInfo withinRangeColourField;
        public static Color32 defaultWithinRangeColour;
        // public static SpawnDelayInfo spawnDelayOverride;

        public static readonly Dictionary<NoteAndLane, Tweener> noteColourTweeners = [];
        public static Dictionary<NoteAndLane, Color> noteColours = [];
        public static Tweener inRangeTweener;


        public static void Init()
        {
            Reset();

            // Set colours
            SetNoteColours(FileStorage.beatmapOptions.normalNoteColor, NoteColourType.Normal, LaneOption.All, 0);
            SetNoteColours(FileStorage.beatmapOptions.dodgeNoteColor, NoteColourType.Spike, LaneOption.All, 0);
            SetNoteColours(FileStorage.beatmapOptions.laneSwapNoteColor, NoteColourType.Double, LaneOption.All, 0);
            SetNoteColours(FileStorage.beatmapOptions.multiHitNotesColor, NoteColourType.Pink, LaneOption.All, 0);

            // Set debris settings
            noteDebrisDuration = FileStorage.options.isClearEnemyDebris ? 0 : 1;
            fadeOutDebris = false;
        }

        public static void Reset()
        {
            noteColourTweeners.Values.ToList().ForEach(tweener => tweener.Kill());
            noteColourTweeners.Clear();
            noteColours.Clear();
            if (inRangeTweener != null && inRangeTweener.active) inRangeTweener.Kill();

            screenShakeOverride = false;
            screenRotOverride = false;
            screenZoomOverride = false;
            disableMouseMovement = false;
            fadeOutDebris = false;
            screenShakeIntensity = 1;
            screenRotIntensity = 1;
            screenZoomIntensity = 1;
            noteDebrisDuration = FileStorage.options.isClearEnemyDebris ? 0 : 1;
            // spawnDelayOverride = null;
            if (withinRangeColourField != null) withinRangeColourField.SetValue(null, defaultWithinRangeColour);
        }

        public static void ParseCommand(CommandEventInfo currentCommand)
        {
            // Get relevant variables
            GameplayOption type = currentCommand.GetEnumParam<GameplayOption>(0);
            bool enabled = currentCommand.GetBoolParam(1, true);
            float time = currentCommand.Duration / 1000f;

            // Logging
            UNANIMATED.Logger.LogInfo($"Parsed gameplay command at {currentCommand.Time} ms: {type} | params {currentCommand.ParamString} | length {currentCommand.Duration:0} ms");

            // Command logic
            switch (type)
            {
                case GameplayOption.Reset:
                    Init();
                    break;

                case GameplayOption.ScreenShake:
                    screenShakeOverride = enabled;
                    break;

                case GameplayOption.ScreenRot:
                    screenRotOverride = enabled;
                    break;

                case GameplayOption.ScreenZoom:
                    screenZoomOverride = enabled;
                    break;

                case GameplayOption.ScreenShakeIntensity:
                    screenShakeIntensity = currentCommand.GetFloatParam(1);
                    break;

                case GameplayOption.ScreenRotIntensity:
                    screenRotIntensity = currentCommand.GetFloatParam(1);
                    break;

                case GameplayOption.ScreenZoomIntensity:
                    screenZoomIntensity = currentCommand.GetFloatParam(1);
                    break;

                case GameplayOption.NoteDebris:
                    float length = currentCommand.GetFloatParam(2);
                    if (length < 0)
                    {
                        fadeOutDebris = false;
                        noteDebrisDuration = FileStorage.options.isClearEnemyDebris ? 0 : 1;
                    }
                    else
                    {
                        fadeOutDebris = enabled;
                        noteDebrisDuration = Mathf.Max(0, length);
                    }
                    break;

                case GameplayOption.NoteColours:
                    NoteColourType colourTypes = currentCommand.GetFlagsEnumParam<NoteColourType>(1);
                    LaneOption lanes = currentCommand.GetFlagsEnumParam<LaneOption>(2);
                    if (colourTypes == NoteColourType.None)
                    {
                        UNANIMATED.Logger.LogInfo("No valid colour types were selected, defaulting to all. Double check the param string or specify All to target all notes at once.");
                        colourTypes = NoteColourType.All;
                    }
                    if (lanes == LaneOption.None)
                    {
                        UNANIMATED.Logger.LogInfo("No valid lanes were selected, defaulting to all. Double check the param string or specify All to target all lanes at once.");
                        lanes = LaneOption.All;
                    }

                    string str = currentCommand.GetStringParam(3);
                    if (ColorUtility.TryParseHtmlString(str, out Color colour)) SetNoteColours(colour, colourTypes, lanes, time);
                    else if (str.Equals("Reset", StringComparison.OrdinalIgnoreCase)) ResetNoteColours(colourTypes, lanes, time);
                    break;

                case GameplayOption.NoteInRangeColour:
                    if (withinRangeColourField == null) GetWithinRangeColourField();
                    if (inRangeTweener != null && inRangeTweener.active) inRangeTweener.Kill();

                    string newWithinRangeColour = currentCommand.GetStringParam(1);

                    if (ColorUtility.TryParseHtmlString(newWithinRangeColour, out Color withinRangeColour))
                    {
                        if (time > 0) inRangeTweener = DOTween.To(() => BaseNote.withinRangeColor, c => withinRangeColourField.SetValue(null, (Color32)c), withinRangeColour, time);
                        else withinRangeColourField.SetValue(null, (Color32)withinRangeColour);
                    }
                    else if (newWithinRangeColour.Equals("Reset", StringComparison.OrdinalIgnoreCase))
                    {
                        if (time > 0) inRangeTweener = DOTween.To(() => BaseNote.withinRangeColor, c => withinRangeColourField.SetValue(null, (Color32)c), defaultWithinRangeColour, time);
                        else withinRangeColourField.SetValue(null, defaultWithinRangeColour);
                    }
                    break;

                    // case GameplayOption.SpawnDelay:
                    //     // spawnDelayOverride = new SpawnDelayInfo(false, currentCommand.GetFloatParam(1));
                    //     break;

                    // case GameplayOption.PlayFieldRot:
                    //     break;
            }
        }


        private static void SetNoteColours(Color colour, NoteColourType colourTypes, LaneOption lanes, float time)
        {
            foreach (NoteColourType type in Enum.GetValues(typeof(NoteColourType)))
            {
                if (type != NoteColourType.None && type != NoteColourType.All && colourTypes.HasFlag(type))
                {
                    foreach (LaneOption lane in Enum.GetValues(typeof(LaneOption)))
                    {
                        if (lane != LaneOption.None && lane != LaneOption.All && lanes.HasFlag(lane))
                        {
                            ApplyNoteColour(type, lane, colour, time);
                        }
                    }
                }
            }
        }


        private static void ResetNoteColours(NoteColourType colourTypes, LaneOption lanes, float time)
        {
            foreach (LaneOption lane in Enum.GetValues(typeof(LaneOption)))
            {
                if (lane != LaneOption.None && lane != LaneOption.All && lanes.HasFlag(lane))
                {
                    foreach (NoteColourType type in Enum.GetValues(typeof(NoteColourType)))
                    {
                        if (type != NoteColourType.None && type != NoteColourType.All && colourTypes.HasFlag(type))
                        {
                            // Get correct colour
                            Color colour = type switch
                            {
                                NoteColourType.Normal => FileStorage.beatmapOptions.normalNoteColor,
                                NoteColourType.Double => FileStorage.beatmapOptions.laneSwapNoteColor,
                                NoteColourType.Spike => FileStorage.beatmapOptions.dodgeNoteColor,
                                NoteColourType.Pink => FileStorage.beatmapOptions.multiHitNotesColor,
                                _ => Color.white,
                            };

                            ApplyNoteColour(type, lane, colour, time);
                        }
                    }
                }
            }
        }


        private static void ApplyNoteColour(NoteColourType type, LaneOption lane, Color colour, float time)
        {
            NoteAndLane noteAndLane = new NoteAndLane(type, lane);

            // Kill old tweener
            if (noteColourTweeners.TryGetValue(noteAndLane, out Tweener tweener))
            {
                if (tweener != null && tweener.IsActive()) tweener.Kill();
                noteColourTweeners.Remove(noteAndLane);
            }

            // Set colour
            if (time > 0) noteColourTweeners[noteAndLane] = DOTween.To(() => noteColours[noteAndLane], x => noteColours[noteAndLane] = x, colour, time).SetEase(Ease.Linear).SetAutoKill(true);
            else noteColours[noteAndLane] = colour;
        }


        private static void GetWithinRangeColourField()
        {
            defaultWithinRangeColour = BaseNote.withinRangeColor;

            withinRangeColourField = typeof(BaseNote).GetField("withinRangeColor", BindingFlags.Public | BindingFlags.Static);

            FieldInfo attributesField = typeof(FieldInfo).GetField("m_flags", BindingFlags.Instance | BindingFlags.NonPublic) ?? typeof(FieldInfo).GetField("Attributes", BindingFlags.Instance | BindingFlags.NonPublic);

            if (attributesField != null)
            {
                FieldAttributes flags = (FieldAttributes)attributesField.GetValue(withinRangeColourField);
                flags &= ~FieldAttributes.InitOnly;
                attributesField.SetValue(withinRangeColourField, flags);
            }
        }


        private static Lane EnumToLane(LaneOption option)
        {
            return option switch
            {
                LaneOption.LowLeft => Lane.LowLeft,
                LaneOption.MidLeft => Lane.MidLeft,
                LaneOption.TopLeft => Lane.TopLeft,
                LaneOption.LowRight => Lane.LowRight,
                LaneOption.MidRight => Lane.MidRight,
                LaneOption.TopRight => Lane.TopRight,
                _ => throw new ArgumentException($"Lane option {option} cannot be converted to a valid Lane."),
            };
        }


        // public class SpawnDelayInfo(bool ratio, float value)
        // {
        //     public bool ratio = ratio;
        //     public float value = value;
        // }


        public struct NoteAndLane
        {
            public NoteColourType type;
            public Lane lane;

            public NoteAndLane(NoteColourType type, LaneOption lane)
            {
                this.type = type;
                this.lane = EnumToLane(lane);
            }

            public NoteAndLane(NoteColourType type, Lane lane)
            {
                this.type = type;
                this.lane = lane;
            }
        }
    }
}