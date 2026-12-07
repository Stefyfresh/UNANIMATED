using FMOD.Studio;
using Rhythm;
using UnityEngine;
using UnityEngine.Diagnostics;

namespace UNANIMATED.Game
{
    public static class GameController
    {
        public static bool freezeGame = false;


        public static void Reset()
        {
            freezeGame = false;
        }


        public static void ParseCommand(CommandEventInfo currentCommand)
        {
            // Get relevant variables
            GameOption type = System.Enum.Parse<GameOption>(currentCommand.GetStringParam(0));

            // Logging
            UNANIMATED.Logger.LogInfo($"Parsed game system command at {currentCommand.Time} ms: {type} | params {currentCommand.ParamString} | length {currentCommand.Duration:0} ms");

            switch (type)
            {
                case GameOption.Crash:
                    UNANIMATED.Logger.LogMessage("Game crash requested, bye bye!");

                    UnityEngine.Diagnostics.Utils.ForceCrash(ForcedCrashCategory.Abort);
                    break;
                case GameOption.Freeze:
                    UNANIMATED.Logger.LogMessage("Game freeze requested, bye bye!");

                    EventInstance instance = RhythmController.Instance.songTracker.instance;
                    instance.stop(STOP_MODE.IMMEDIATE);
                    instance.release();
                    freezeGame = true;
                    break;
            }
        }
    }
}