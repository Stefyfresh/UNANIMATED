using System;
using System.Collections.Generic;
using System.Linq;
using Arcade.Unlockables;
using FMOD.Studio;
using HarmonyLib;
using Overworld;
using Rhythm;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UNANIMATED.Game
{
    [HarmonyPatch(typeof(RhythmTracker))]
    [HarmonyPatch(nameof(RhythmTracker.MusicEventCallback))]
    internal class MusicEventCallbackPatch
    {
        static void Postfix(EVENT_CALLBACK_TYPE type)
        {
            if (UNANIMATED.effectsEnabled && type == EVENT_CALLBACK_TYPE.DESTROYED)
            {
                if (GameController.freezeGame) throw new Exception("go go gadget freeze the game");
            }
        }
    }
}