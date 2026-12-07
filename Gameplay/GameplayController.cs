using System;
using System.Collections.Generic;
using System.Linq;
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
        // public static SpawnDelayInfo spawnDelayOverride;

        public static Dictionary<NoteAndLane, Tweener> noteColourTweeners = [];
        public static Dictionary<NoteAndLane, Color> noteColours = [];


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
                    if (ColorUtility.TryParseHtmlString(currentCommand.GetStringParam(3), out Color colour))
                    {
                        NoteColourType colourTypes = currentCommand.GetFlagsEnumParam<NoteColourType>(1);
                        if (colourTypes == NoteColourType.None)
                        {
                            UNANIMATED.Logger.LogInfo("No valid colour types were selected, defaulting to all. Double check the param string or specify All to target all notes at once.");
                            colourTypes = NoteColourType.All;
                        }
                        LaneOption lanes = currentCommand.GetFlagsEnumParam<LaneOption>(2);
                        if (lanes == LaneOption.None)
                        {
                            UNANIMATED.Logger.LogInfo("No valid lanes were selected, defaulting to all. Double check the param string or specify All to target all lanes at once.");
                            lanes = LaneOption.All;
                        }
                        SetNoteColours(colour, colourTypes, lanes, time);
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
                    }
                }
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