using System.Linq;
using HarmonyLib;
using Rhythm;
using UNANIMATED.CameraControl;
using UnityEngine;

namespace UNANIMATED.UI
{
    // Fix the UI followers if force lock UI is enabled
    [HarmonyPatch(typeof(RhythmCanvasCamFollower))]
    [HarmonyPatch("Update")]
    internal class CameraFixedUpdatePatch
    {
        static void Postfix(ref RhythmCanvasCamFollower __instance)
        {
            if (UNANIMATED.effectsEnabled)
            {
                if (UIController.worldSpaceUILock)
                {
                    if (__instance.name != "DelayFollowCanvas(bg)")
                    {
                        // Calculate go to position and set it
                        Vector3 goToTarget;
                        if (__instance.offset && __instance._didSetFirstCamPos)
                        {
                            goToTarget = new Vector3((!__instance.constX) ? UIController.worldSpaceUIPosition.x : __instance._firstCameraPos.x, (!__instance.constY) ? UIController.worldSpaceUIPosition.y : __instance._firstCameraPos.y, (!__instance.constZ) ? UIController.worldSpaceUIPosition.z : __instance._firstCameraPos.z);
                        }
                        else goToTarget = new Vector3((!__instance.constX) ? UIController.worldSpaceUIPosition.x : __instance.initPosition.x, (!__instance.constY) ? UIController.worldSpaceUIPosition.y : __instance.initPosition.y, (!__instance.constZ) ? UIController.worldSpaceUIPosition.z : __instance.initPosition.z);

                        __instance.transform.localPosition = __instance.offset ? (goToTarget - __instance._firstCameraPos) : goToTarget;

                        // Set rotation
                        if (__instance.name == "UiParentCanvas" && __instance.transform.childCount > 0)
                        {
                            Transform child = __instance.transform.GetChild(0);
                            child.localRotation = UIController.worldSpaceUIRotation;
                        }
                    }
                }
                else if (UIController.forceLockedUI)
                {
                    if (__instance.name != "DelayFollowCanvas(bg)")
                    {
                        __instance.transform.localPosition = __instance.offset ? (__instance.goToTarget - __instance._firstCameraPos) : __instance.goToTarget;

                        if (__instance.name == "UiParentCanvas" && __instance.transform.childCount > 0)
                        {
                            Transform child = __instance.transform.GetChild(0);
                            child.localRotation = RhythmCamera.instance.transform.localRotation;
                            child.localEulerAngles += UIController.rotationOffset;

                            // child.position = RhythmCamera.instance.transform.position;

                            // tan(theta) / tan(30)
                            float multiplier = Mathf.Tan(CameraController.cameraFOV / 2 * Mathf.Deg2Rad) / 0.57735f;
                            // __instance.transform.localScale = new Vector3(multiplier, multiplier, 1) * UIController.Defaults.canvasCamFollowerScale;
                            child.localScale = new Vector3(multiplier, multiplier, 1);
                        }
                    }
                }
                else if (__instance.name == "UiParentCanvas" && __instance.transform.childCount > 0)
                {
                    __instance.transform.GetChild(0).localScale = Vector3.one;
                    __instance.transform.localEulerAngles = UIController.rotationOffset;
                }
            }
        }
    }



    // Patch original position getter for force lock UI
    [HarmonyPatch(typeof(RhythmCamera))]
    [HarmonyPatch(nameof(RhythmCamera.GetOriginalPosition))]
    internal class SetTargetPointPatch
    {
        static bool Prefix(ref RhythmCamera __instance, ref Vector3 __result)
        {
            if (UNANIMATED.effectsEnabled)
            {
                if (UIController.forceLockedUI) __result = __instance.transform.localPosition;
                else __result = new Vector3(__instance.originalPosition.x, __instance.transform.localPosition.y - __instance.shakeOffset.y, __instance.originalPosition.z);

                __result += UIController.positionOffset;
                return false;
            }
            else return true;
        }
    }



    // Patch score display for alpha
    [HarmonyPatch(typeof(RhythmScoreDisplay))]
    [HarmonyPatch("FixedUpdate")]
    internal class ScoreDisplayFixedUpdatePatch
    {
        static bool Prefix(ref RhythmScoreDisplay __instance)
        {
            if (UNANIMATED.effectsEnabled && __instance.controller.score != null)
            {
                float currentAlpha = __instance.display.alpha;
                __instance.displayScore = Mathf.SmoothDamp(__instance.displayScore, __instance.controller.score.totalScore, ref __instance.dampVel, __instance.lerpTime);
                __instance.display.text = string.Format("<mspace=3.3>{0:0000000}", __instance.displayScore);
                __instance.display.color = Color.Lerp(__instance.display.color, Color.black, 10f * Time.fixedDeltaTime);
                __instance.display.transform.localScale = Vector3.SmoothDamp(__instance.display.transform.localScale, __instance.initialLocalScale, ref __instance.scaleVel, 0.05f);
                if (__instance.controller.score.totalScore != __instance.prevTotalScore)
                {
                    __instance.prevTotalScore = __instance.controller.score.totalScore;
                    __instance.display.color = new Color32(254, 76, 113, byte.MaxValue);
                    __instance.display.transform.localScale = new Vector3(__instance.initialLocalScale.x, __instance.initialLocalScale.y * 1.5f, __instance.initialLocalScale.z);
                }
                __instance.display.alpha = currentAlpha;
                return false;
            }
            else return true;
        }
    }



    // Fix measure bar parents
    [HarmonyPatch(typeof(RhythmController))]
    [HarmonyPatch("UpdateTiming")]
    internal class UpdateTimingPatch
    {
        static void Postfix(ref RhythmController __instance)
        {
            if (UNANIMATED.effectsEnabled && __instance.measureBarPrefab != null && FileStorage.options.isMeasureBarsOn && UIController.measureBarsParent != null)
            {
                if (__instance.measureBars[0] && __instance.measureBars[0].transform.parent == __instance.transform) __instance.measureBars[0].transform.SetParent(UIController.measureBarsParent, true);
                if (__instance.measureBars[2] && __instance.measureBars[2].transform.parent == __instance.transform) __instance.measureBars[2].transform.SetParent(UIController.measureBarsParent, true);
            }
        }
    }



    // Check the state of scaled UI elements and set accordingly
    [HarmonyPatch(typeof(ScaleOnSongStart))]
    [HarmonyPatch("Update")]
    internal class ScaleOnSongStartPatch
    {
        static bool Prefix(ref ScaleOnSongStart __instance)
        {
            if (UNANIMATED.effectsEnabled)
            {
                if (__instance.delayTimer == 10) __instance.transform.localScale = Vector3.SmoothDamp(__instance.transform.localScale, __instance.initScale, ref __instance.scaleVel, 0.3f);
                else if (__instance.delayTimer == 20) __instance.transform.localScale = Vector3.SmoothDamp(__instance.transform.localScale, __instance.targetScale, ref __instance.scaleVel, 0.3f);
                else return true;
                return false;
            }
            else return true;
        }
    }



    // Stencil mask update prefix
    [HarmonyPatch(typeof(RhythmStencilMasks))]
    [HarmonyPatch(nameof(RhythmStencilMasks.Update))]
    internal class StencilMaskUpdatePrefix
    {
        static bool Prefix(ref RhythmStencilMasks __instance)
        {
            if (UNANIMATED.effectsEnabled)
            {
                // Set bg dimming
                Color colour = __instance.backgroundDim.color;
                colour.a = Mathf.Sin(UIController.backgroundDimAmount * 0.01f * 3.1415927f / 2f);
                __instance.backgroundDim.color = colour;

                // Do other stuff
                if (__instance.allowVariableAnim)
                {
                    __instance.UpdateAllMasks();
                }
                __instance.CheckMaskUpdate();
                __instance.ResetMaskUpdate();

                return false;
            }
            return true;
        }
    }



    // Note hiding patch
    [HarmonyPatch(typeof(RhythmController))]
    [HarmonyPatch(nameof(RhythmController.FixedUpdate))]
    internal class BaseNoteUpdateBeginPatch
    {
        static bool Prefix(ref RhythmController __instance)
        {
            if (UNANIMATED.effectsEnabled && __instance != null && __instance.activeNotes != null)
            {
                foreach (BaseNote note in __instance.activeNotes.Where(note => note != null))
                {
                    // Set state to shown if it is not valid
                    if (note.currentStep != 1 && note.currentStep != 2) note.currentStep = 1;

                    // Hide or show notes if required
                    if ((note.currentStep == 1 && UIController.hideNotes) || (note.currentStep == 2 && !UIController.hideNotes))
                    {
                        note.GetComponentsInChildren<SpriteRenderer>().ToList().ForEach(renderer => renderer.enabled = !UIController.hideNotes);
                        TrailRenderer trail = note.GetComponentInChildren<TrailRenderer>();
                        if (trail) trail.enabled = false;

                        note.currentStep = UIController.hideNotes ? 2 : 1;
                    }
                }
            }
            return true;
        }
    }
}