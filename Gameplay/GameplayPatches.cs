using System.Linq;
using DG.Tweening;
using FMODUnity;
using HarmonyLib;
using Rhythm;
using UnityEngine;

namespace UNANIMATED.Gameplay
{
    [HarmonyPatch(typeof(RhythmCamera))]
    [HarmonyPatch(nameof(RhythmCamera.Shake), [typeof(float), typeof(float), typeof(float)])]
    internal class CameraShakePatch
    {
        static bool Prefix(ref float amount)
        {
            if (UNANIMATED.effectsEnabled) amount *= GameplayController.screenShakeIntensity;
            return true;
        }
    }



    [HarmonyPatch(typeof(RhythmCamera))]
    [HarmonyPatch(nameof(RhythmCamera.ZoomOffset))]
    internal class ZoomOffsetPatch
    {
        static bool Prefix(ref float amount)
        {
            if (UNANIMATED.effectsEnabled) amount *= GameplayController.screenZoomIntensity;
            return true;
        }
    }



    [HarmonyPatch(typeof(RhythmCamera))]
    [HarmonyPatch(nameof(RhythmCamera.RotOffset))]
    internal class RotOffsetPatch
    {
        static bool Prefix(ref float amount)
        {
            if (UNANIMATED.effectsEnabled) amount *= GameplayController.screenRotIntensity;
            return true;
        }
    }



    [HarmonyPatch(typeof(RhythmCamera))]
    [HarmonyPatch(nameof(RhythmCamera.SetZoomOffset))]
    internal class SetZoomOffsetPatch
    {
        static bool Prefix(ref float amount)
        {
            if (UNANIMATED.effectsEnabled) amount *= GameplayController.screenZoomIntensity;
            return true;
        }
    }



    [HarmonyPatch(typeof(RhythmCamera))]
    [HarmonyPatch(nameof(RhythmCamera.SetRotOffset))]
    internal class SetRotOffsetPatch
    {
        static bool Prefix(ref float amount)
        {
            if (UNANIMATED.effectsEnabled) amount *= GameplayController.screenRotIntensity;
            return true;
        }
    }


    [HarmonyPatch(typeof(RhythmCamera))]
    [HarmonyPatch(nameof(RhythmCamera.SetZoomTarget))]
    internal class SetZoomTargetPatch
    {
        static bool Prefix(ref float amount)
        {
            if (UNANIMATED.effectsEnabled) amount *= GameplayController.screenZoomIntensity;
            return true;
        }
    }



    [HarmonyPatch(typeof(RhythmCamera))]
    [HarmonyPatch(nameof(RhythmCamera.SetRotTarget))]
    internal class SetRotTargetPatch
    {
        static bool Prefix(ref float amount)
        {
            if (UNANIMATED.effectsEnabled) amount *= GameplayController.screenRotIntensity;
            return true;
        }
    }



    [HarmonyPatch(typeof(BaseKillableNote))]
    [HarmonyPatch(nameof(BaseKillableNote.RhythmUpdate_Dead))]
    internal class NoteUpdateDeadPatch
    {
        static bool Prefix(ref BaseKillableNote __instance)
        {
            if (UNANIMATED.effectsEnabled && __instance.hitPause == RhythmConsts.HitPause)
            {
                // First run of RhythmUpdate_Dead

                __instance.deathTimer = GameplayController.noteDebrisDuration;

                if (GameplayController.fadeOutDebris)
                {
                    float time = GameplayController.noteDebrisDuration + RhythmConsts.HitPause;
                    switch (__instance)
                    {
                        case DefaultNote note:
                            note.sprite.DOFade(0, time);
                            note.staticCircle.DOFade(0, time);
                            note.shrinkCircle.DOFade(0, time);
                            break;
                        case HoldNote note:
                            note.sprite.DOFade(0, time);
                            note.staticCircle.DOFade(0, time);
                            note.shrinkCircle.DOFade(0, time);
                            note.end.GetComponentsInChildren<SpriteRenderer>().ToList().ForEach(r => r.DOFade(0, time));
                            break;
                        case FreestyleNote note:
                            note.sprite.DOFade(0, time);
                            note.staticCircle.DOFade(0, time);
                            note.shrinkCircle.DOFade(0, time);
                            break;
                        case DoubleNote note:
                            note.sprite.DOFade(0, time);
                            note.staticCircle.DOFade(0, time);
                            note.shrinkCircle.DOFade(0, time);
                            break;
                        case SpamNote note:
                            note.sprite.DOFade(0, time);
                            note.staticCircle.DOFade(0, time);
                            note.shrinkCircle.DOFade(0, time);
                            break;
                    }
                }
            }
            return true;
        }
    }



    // [HarmonyPatch(typeof(RhythmController))]
    // [HarmonyPatch(nameof(RhythmController.noteTravelMs), MethodType.Getter)]
    // internal class CameraFixedUpdatePatch
    // {
    //     static bool Prefix(ref RhythmController __instance, ref float __result)
    //     {
    //         if (!UNANIMATED.effectsEnabled || GameplayController.spawnDelayOverride == null) return true;

    //         bool ratio = GameplayController.spawnDelayOverride.ratio;
    //         float delayMS = GameplayController.spawnDelayOverride.value;

    //         if (ratio) delayMS = __instance.noteTravelTime * 1000f * (1 - delayMS);

    //     }
    // }
}