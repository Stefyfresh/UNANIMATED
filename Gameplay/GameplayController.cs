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
        // public static SpawnDelayInfo spawnDelayOverride;

        public static void Init()
        {
            Reset();
        }

        public static void Reset()
        {
            screenShakeOverride = false;
            screenRotOverride = false;
            screenZoomOverride = false;
            screenShakeIntensity = 1;
            screenRotIntensity = 1;
            screenZoomIntensity = 1;
            fadeOutDebris = false;
            noteDebrisDuration = FileStorage.options.isClearEnemyDebris ? 0 : 1;
            // spawnDelayOverride = null;
        }

        public static void ParseCommand(CommandEventInfo currentCommand)
        {
            // Get relevant variables
            GameplayOption type = System.Enum.Parse<GameplayOption>(currentCommand.GetStringParam(0));
            bool enabled = currentCommand.GetBoolParam(1, true);
            float time = currentCommand.Duration;

            // Logging
            UNANIMATED.Logger.LogInfo($"Parsed gameplay command at {currentCommand.Time} ms: {type} | params {currentCommand.ParamString} | length {currentCommand.Duration:0} ms");

            // Command logic
            switch (type)
            {
                case GameplayOption.Reset:
                    Reset();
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
                    fadeOutDebris = enabled;
                    noteDebrisDuration = Mathf.Max(0, currentCommand.GetFloatParam(2));
                    break;
                    // case GameplayOption.SpawnDelay:
                    //     // spawnDelayOverride = new SpawnDelayInfo(false, currentCommand.GetFloatParam(1));
                    //     break;

                    // case GameplayOption.PlayFieldRot:
                    //     break;

                    // default:
                    //     {
                    //         // Other mode
                    //         if (time >= 0)
                    //         {
                    //             // Command has a time
                    //             switch (type)
                    //             {

                    //             }

                    //         }
                    //         else
                    //         {
                    //             // Command is instant
                    //             switch (type)
                    //             {

                    //             }
                    //         }
                    //     }
                    //     break;
            }
        }


        // public class SpawnDelayInfo(bool ratio, float value)
        // {
        //     public bool ratio = ratio;
        //     public float value = value;
        // }
    }
}