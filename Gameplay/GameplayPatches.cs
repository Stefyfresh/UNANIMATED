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
            if (UNANIMATED.effectsEnabled && UNANIMATED.enableCameraMotion.Value) amount *= GameplayController.screenShakeIntensity;
            return true;
        }
    }



    [HarmonyPatch(typeof(RhythmCamera))]
    [HarmonyPatch(nameof(RhythmCamera.ZoomOffset))]
    internal class ZoomOffsetPatch
    {
        static bool Prefix(ref float amount)
        {
            if (UNANIMATED.effectsEnabled && UNANIMATED.enableCameraMotion.Value) amount *= GameplayController.screenZoomIntensity;
            return true;
        }
    }



    [HarmonyPatch(typeof(RhythmCamera))]
    [HarmonyPatch(nameof(RhythmCamera.RotOffset))]
    internal class RotOffsetPatch
    {
        static bool Prefix(ref float amount)
        {
            if (UNANIMATED.effectsEnabled && UNANIMATED.enableCameraMotion.Value) amount *= GameplayController.screenRotIntensity;
            return true;
        }
    }



    [HarmonyPatch(typeof(RhythmCamera))]
    [HarmonyPatch(nameof(RhythmCamera.SetZoomOffset))]
    internal class SetZoomOffsetPatch
    {
        static bool Prefix(ref float amount)
        {
            if (UNANIMATED.effectsEnabled && UNANIMATED.enableCameraMotion.Value) amount *= GameplayController.screenZoomIntensity;
            return true;
        }
    }



    [HarmonyPatch(typeof(RhythmCamera))]
    [HarmonyPatch(nameof(RhythmCamera.SetRotOffset))]
    internal class SetRotOffsetPatch
    {
        static bool Prefix(ref float amount)
        {
            if (UNANIMATED.effectsEnabled && UNANIMATED.enableCameraMotion.Value) amount *= GameplayController.screenRotIntensity;
            return true;
        }
    }


    [HarmonyPatch(typeof(RhythmCamera))]
    [HarmonyPatch(nameof(RhythmCamera.SetZoomTarget))]
    internal class SetZoomTargetPatch
    {
        static bool Prefix(ref float amount)
        {
            if (UNANIMATED.effectsEnabled && UNANIMATED.enableCameraMotion.Value) amount *= GameplayController.screenZoomIntensity;
            return true;
        }
    }



    [HarmonyPatch(typeof(RhythmCamera))]
    [HarmonyPatch(nameof(RhythmCamera.SetRotTarget))]
    internal class SetRotTargetPatch
    {
        static bool Prefix(ref float amount)
        {
            if (UNANIMATED.effectsEnabled && UNANIMATED.enableCameraMotion.Value) amount *= GameplayController.screenRotIntensity;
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
                    float time = GameplayController.noteDebrisDuration + RhythmConsts.HitPause + Time.deltaTime * 2;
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



    [HarmonyPatch(typeof(RhythmCamera))]
    [HarmonyPatch(nameof(RhythmCamera.FixedUpdate))]
    internal class CameraStartPatch
    {
        static void Postfix(ref RhythmCamera __instance)
        {
            if (UNANIMATED.effectsEnabled && GameplayController.disableMouseMovement)
            {
                CinemachineCameraOffsetRotate cam = __instance.GetComponentInChildren<CinemachineCameraOffsetRotate>();
                if (cam)
                {
                    Object.Destroy(cam);
                }
            }
        }
    }



    [HarmonyPatch(typeof(DodgeNote))]
    [HarmonyPatch(nameof(DodgeNote.RhythmUpdateBegin))]
    internal class DodgeNotePatch
    {
        static void Postfix(ref DodgeNote __instance)
        {
            if (UNANIMATED.effectsEnabled && GameplayController.noteColours.TryGetValue(new GameplayController.NoteAndLane(NoteColourType.Spike, __instance.lane), out Color colour))
            {
                __instance.sprite.color = colour;
            }
        }
    }



    [HarmonyPatch(typeof(DefaultNote))]
    [HarmonyPatch(nameof(DefaultNote.RhythmUpdateBegin))]
    internal class DefaultNotePatch
    {
        static void Postfix(ref DefaultNote __instance)
        {
            if (UNANIMATED.effectsEnabled && GameplayController.noteColours.TryGetValue(new GameplayController.NoteAndLane(NoteColourType.Normal, __instance.lane), out Color colour))
            {
                __instance.defaultColor = colour;
                if (!__instance.WithinHitRange() || __instance.state != DefaultNote.State.Moving) __instance.sprite.color = colour;
            }
        }
    }



    [HarmonyPatch(typeof(DoubleNote))]
    [HarmonyPatch(nameof(DoubleNote.RhythmUpdateBegin))]
    internal class DoubleNotePatch
    {
        static void Postfix(ref DoubleNote __instance)
        {
            if (UNANIMATED.effectsEnabled && GameplayController.noteColours.TryGetValue(new GameplayController.NoteAndLane(NoteColourType.Double, __instance.lane), out Color colour))
            {
                __instance.defaultColor = colour;
                if (!__instance.WithinHitRange() || (__instance.state != DoubleNote.State.Moving && __instance.state != DoubleNote.State.Stunned)) __instance.sprite.color = colour;
            }
        }
    }



    [HarmonyPatch(typeof(FreestyleNote))]
    [HarmonyPatch(nameof(FreestyleNote.RhythmUpdateBegin))]
    internal class FreestyleNotePatch
    {
        static void Postfix(ref FreestyleNote __instance)
        {
            if (UNANIMATED.effectsEnabled && GameplayController.noteColours.TryGetValue(new GameplayController.NoteAndLane(NoteColourType.Pink, __instance.lane), out Color colour))
            {
                __instance.defaultColor = colour;
                if (!__instance.WithinHitRange() && (!__instance.hasSubNote || !__instance.subNote.WithinHitRange())) __instance.sprite.color = colour;
            }
        }
    }



    [HarmonyPatch(typeof(HoldNote))]
    [HarmonyPatch(nameof(HoldNote.RhythmUpdateBegin))]
    internal class HoldNotePatch
    {
        static void Postfix(ref HoldNote __instance)
        {
            if (UNANIMATED.effectsEnabled && GameplayController.noteColours.TryGetValue(new GameplayController.NoteAndLane(NoteColourType.Normal, __instance.lane), out Color colour))
            {
                __instance.defaultColor = colour;
                if (!__instance.WithinHitRange()) __instance.sprite.color = colour;
            }
        }
    }



    [HarmonyPatch(typeof(SpamNote))]
    [HarmonyPatch(nameof(SpamNote.RhythmUpdateBegin))]
    internal class SpamNotePatch
    {
        static void Postfix(ref SpamNote __instance)
        {
            if (UNANIMATED.effectsEnabled && GameplayController.noteColours.TryGetValue(new GameplayController.NoteAndLane(NoteColourType.Pink, __instance.lane), out Color colour))
            {
                __instance.defaultColor = colour;
                if (!__instance.WithinHitRange() || __instance.state != SpamNote.State.Moving) __instance.sprite.color = colour;
            }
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