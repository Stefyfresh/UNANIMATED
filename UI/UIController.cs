using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Effects;
using Rhythm;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UNANIMATED.UI
{
    public static class UIController
    {
        // GameObjects
        public static Dictionary<UIType, List<Renderer>> uiElementRenderers = [];
        public static Dictionary<UIType, List<GameObject>> uiElementObjects = [];
        public static Dictionary<UIType, List<Graphic>> uiElementGraphics = [];
        public static Dictionary<SlideUIType, RhythmGameSlideOutUI> uiSlideElements = [];
        public static Dictionary<SlideUIType, List<ScaleOnSongStart>> uiScaleElements = [];

        public static ToggleFourByThree toggleFourByThree;
        public static Transform measureBarsParent;
        public static Transform activeEffectsParent;
        public static Transform controllerNoteGroup;
        public static Tweener backgroundDimTweener;


        // States
        public static bool forceLockedUI;
        public static bool hideNotes;
        public static int backgroundDimUserSetting;
        public static int backgroundDimAmount;
        public static bool forcedMeasureBarsOn;
        public static bool worldSpaceUILock;
        public static Vector3 worldSpaceUIPosition;
        public static Quaternion worldSpaceUIRotation;
        public static Vector3 positionOffset;
        public static Vector3 rotationOffset;


        public static void Init(RhythmController controller)
        {
            Transform trans = controller.transform.parent;

            // // Fix the UI canvas position and scale
            // Transform parentCanvas = trans.Find("RhythmUI/UiParentCanvas");
            // parentCanvas.localScale = UIDefaults.uiParentCanvasScale;
            // // parentCanvas.position = RhythmCamera.instance.transform.position;
            // // trans.Find("RhythmUI/UiParentCanvas/UiParent");


            // Score
            uiElementGraphics.TryAdd(UIType.Score, [trans.GetComponentInChildren<RhythmScoreDisplay>(true)?.GetComponent<TextMeshProUGUI>()]);

            // Accuracy
            uiElementGraphics.TryAdd(UIType.Accuracy, [trans.GetComponentInChildren<RhythmComboDisplay>(true)?.GetComponent<TextMeshProUGUI>(), trans.GetComponentInChildren<RhythmAccuracyDisplay>()?.GetComponent<TextMeshProUGUI>()]);

            // Max combo
            uiElementGraphics.TryAdd(UIType.MaxCombo, [trans.GetComponentInChildren<RhythmFullComboDisplay>(true)?.GetComponent<TextMeshProUGUI>()]);

            // Vignette
            List<Graphic> vignettes = [];
            vignettes.Add(trans.Find("RhythmUI/UiParentCanvas/UiParent/ScorecardBackPink")?.GetComponent<Image>());
            vignettes.Add(trans.Find("RhythmUI/UiParentCanvas/UiParent/ScorecardBackPink (1)")?.GetComponent<Image>());
            vignettes.Add(trans.Find("RhythmUI/UiParentCanvas/UiParent/ScorecardBackPink (2)")?.GetComponent<Image>());
            vignettes.Add(trans.Find("RhythmUI/UiParentCanvas/UiParent/ScorecardBackPink (3)")?.GetComponent<Image>());
            vignettes.Add(trans.Find("RhythmUI/UiParentCanvas/UiParent/Vignette")?.GetComponent<Image>());
            vignettes.Add(trans.Find("RhythmUI/UiParentCanvas/UiParent/Vignette/VignetteSpeedLines")?.GetComponent<Image>());
            vignettes.Add(trans.Find("RhythmUI/UiParentCanvas/UiParent/Vignette/VignetteFillTop")?.GetComponent<Image>());
            vignettes.Add(trans.Find("RhythmUI/UiParentCanvas/UiParent/Vignette/VignetteFillBot")?.GetComponent<Image>());
            vignettes.Add(trans.Find("RhythmUI/UiParentCanvas/UiParent/Vignette (1)")?.GetComponent<Image>());
            vignettes.Add(trans.Find("RhythmUI/UiParentCanvas/UiParent/Vignette (1)/VignetteFillTop")?.GetComponent<Image>());
            vignettes.Add(trans.Find("RhythmUI/UiParentCanvas/UiParent/Vignette (1)/VignetteFillBot")?.GetComponent<Image>());
            uiElementGraphics.TryAdd(UIType.VignetteBars, vignettes);

            // Black BG bars
            RotationJitter[] bars = trans.GetComponentsInChildren<RotationJitter>();
            uiElementRenderers.TryAdd(UIType.BlackBGBars, bars?.Select(e => e.GetComponent<Renderer>()).ToList());
            uiScaleElements.TryAdd(SlideUIType.BlackBGBars, bars?.Select(e => e.GetComponent<ScaleOnSongStart>()).ToList());

            // 4x3
            toggleFourByThree = trans.GetComponentInChildren<ToggleFourByThree>();

            // Health
            uiElementObjects.TryAdd(UIType.Health, [trans.GetComponentInChildren<RhythmHealthDisplay>(true)?.gameObject]);

            // Judgement line
            uiElementRenderers.TryAdd(UIType.LeftJudgementLine, trans.Find("Left Guide")?.GetComponentsInChildren<Renderer>().ToList());
            uiElementRenderers.TryAdd(UIType.RightJudgementLine, trans.Find("Right Guide")?.GetComponentsInChildren<Renderer>().ToList());

            // Measure bars
            GameObject measureBarsParentObject = new("MeasureBars");
            measureBarsParentObject.transform.SetParent(controller.transform, false);
            measureBarsParent = measureBarsParentObject.transform;
            uiElementObjects.TryAdd(UIType.MeasureBars, [measureBarsParentObject]);
            if (!FileStorage.options.isMeasureBarsOn)
            {
                forcedMeasureBarsOn = FileStorage.options.isMeasureBarsOn = true;
                measureBarsParentObject.SetActive(false);
            }

            // Speed lines
            uiElementGraphics.TryAdd(UIType.SpeedLines, [trans.Find("RhythmUI/DrawMaskCanvas?/BackgroundSpeedLines")?.GetComponent<Image>()]);

            // Reticle
            // uiElementObjects.TryAdd(UIType.Reticle, [trans.GetComponentInChildren<ToggleReticle>()?.gameObject]);
            uiElementRenderers.TryAdd(UIType.Reticle, [trans.GetComponentInChildren<ToggleReticle>()?.GetComponent<SpriteRenderer>()]);

            // Slide UI
            RhythmGameSlideOutUI[] slideElements = trans.GetComponentsInChildren<RhythmGameSlideOutUI>();
            foreach (RhythmGameSlideOutUI elem in slideElements)
            {
                if (elem.name == "UiParentCanvas") uiSlideElements.TryAdd(SlideUIType.AllOverlayUI, elem);
                if (elem.name == "Right Guide") uiSlideElements.TryAdd(SlideUIType.RightJudgementLine, elem);
                if (elem.name == "Left Guide") uiSlideElements.TryAdd(SlideUIType.LeftJudgementLine, elem);
                if (elem.name == "BackgroundFade") uiSlideElements.TryAdd(SlideUIType.BackgroundGradient, elem);
                if (elem.name == "HealthBar") uiSlideElements.TryAdd(SlideUIType.HealthBar, elem);
                if (elem.name == "BackgroundSpeedLines") uiSlideElements.TryAdd(SlideUIType.SpeedLines, elem);
            }

            // Up next
            uiElementObjects.TryAdd(UIType.UpNextIndicators, [controller.upNextIndicatorLeft.gameObject, controller.upNextIndicatorRight.gameObject]);

            // Notes
            controllerNoteGroup = controller.noteGroup.transform;

            // Judgements
            uiElementObjects.TryAdd(UIType.Judgements, [trans.GetComponentInChildren<BackgroundAccuracyDisplayboard>()?.gameObject]);

            // Hit effects
            activeEffectsParent = EffectsController.Instance._activeEffectsHolder;

            // BG dim
            backgroundDimUserSetting = FileStorage.options.backgroundDimAmount;
            backgroundDimAmount = FileStorage.options.backgroundDimAmount;
        }

        public static void Reset()
        {
            if (backgroundDimTweener != null && backgroundDimTweener.IsActive()) backgroundDimTweener.Kill();
            if (forcedMeasureBarsOn) FileStorage.options.isMeasureBarsOn = false;

            forceLockedUI = false;
            hideNotes = false;
            forcedMeasureBarsOn = false;
            uiElementGraphics = [];
            uiElementObjects = [];
            uiElementRenderers = [];
            uiSlideElements = [];
            uiScaleElements = [];
            toggleFourByThree = null;
            measureBarsParent = null;
            backgroundDimAmount = backgroundDimUserSetting;
            FileStorage.options.backgroundDimAmount = backgroundDimUserSetting;
            backgroundDimTweener = null;
            activeEffectsParent.localScale = Vector3.one;
            worldSpaceUILock = false;
            worldSpaceUIPosition = Vector3.zero;
            worldSpaceUIRotation = Quaternion.identity;
            positionOffset = Vector3.zero;
            rotationOffset = Vector3.zero;
        }

        public static void ParseCommand(CommandEventInfo currentCommand)
        {
            // Get relevant variables
            UIOption type = currentCommand.GetEnumParamForced<UIOption>(0);
            UIType elements = currentCommand.GetFlagsEnumParam<UIType>(1);
            SlideUIType slideElements = currentCommand.GetFlagsEnumParam<SlideUIType>(1);

            float time = currentCommand.Duration / 1000f;

            // Logging
            UNANIMATED.Logger.LogInfo($"Parsed UI command at {currentCommand.Time} ms: {type} | params {currentCommand.ParamString} | length {currentCommand.Duration:0} ms");
            if (type >= UIOption.Hide && type <= UIOption.SlideOut && elements == default && slideElements == default) UNANIMATED.Logger.LogWarning("No valid UI elements were targeted, defaulting to all. Double check the param string or specify All to target all elements at once.");

            // Command logic
            switch (type)
            {
                case UIOption.Reset:
                    forceLockedUI = false;

                    UIType disabledUI = UIType.FourByThreeBars;
                    if (!FileStorage.options.isReticleOn) disabledUI |= UIType.Reticle;
                    if (!FileStorage.options.isMeasureBarsOn) disabledUI |= UIType.MeasureBars;
                    if (!FileStorage.options.isBGBarsOn) disabledUI |= UIType.BlackBGBars;

                    SetUIState(disabledUI, time, false);
                    SetUIState(~disabledUI, time, true);
                    break;

                case UIOption.ForceLockedUI:
                    forceLockedUI = currentCommand.GetBoolParam(1, true);
                    break;

                case UIOption.Show:
                    SetUIState(elements, time, true);
                    break;

                case UIOption.Hide:
                    SetUIState(elements, time, false);
                    break;

                case UIOption.SlideIn:
                    SetUISlideState(slideElements, true);
                    break;

                case UIOption.SlideOut:
                    SetUISlideState(slideElements, false);
                    break;

                case UIOption.Pulse:
                    RhythmController controller = RhythmController.Instance;
                    EvenOddMode mode = currentCommand.GetEnumParam<EvenOddMode>(1);
                    if (controller)
                    {
                        controller.song.isBeat = true;
                        controller.song.evenBeat = mode == EvenOddMode.Both || mode == EvenOddMode.Even;
                        controller.song.oddBeat = mode == EvenOddMode.Both || mode == EvenOddMode.Odd;
                    }
                    break;

                case UIOption.BGDimming:
                    int dim = currentCommand.GetIntParam(1);

                    if (backgroundDimTweener != null && backgroundDimTweener.IsActive()) backgroundDimTweener.Kill();

                    if (dim == -1) backgroundDimAmount = backgroundDimUserSetting;
                    else
                    {
                        if (time > 0) backgroundDimTweener = DOTween.To(() => backgroundDimAmount, (val) => backgroundDimAmount = val, dim, time).SetEase(Ease.OutQuad).SetAutoKill(true);
                        else backgroundDimAmount = dim;
                    }
                    break;

                case UIOption.Lock:
                    UILockMode lockMode = currentCommand.GetEnumParam<UILockMode>(1);
                    bool enabled = currentCommand.GetBoolParam(2, true);

                    if (lockMode == UILockMode.ToCamera) forceLockedUI = enabled;
                    else if (lockMode == UILockMode.ToRhythmGame)
                    {
                        worldSpaceUILock = enabled;
                        worldSpaceUIPosition = RhythmCamera.instance.transform.localPosition;
                        worldSpaceUIRotation = RhythmCamera.instance.transform.localRotation;
                    }
                    break;

                case UIOption.PositionOffset:
                    Vector3 pos = currentCommand.GetVector3Param(1);
                    positionOffset = pos;
                    break;

                case UIOption.RotationOffset:
                    Vector3 rot = currentCommand.GetVector3Param(1);
                    rotationOffset = rot;
                    break;
            }
        }


        private static void SetUIState(UIType elements, float time, bool enabled)
        {
            if (elements == default) elements = UIType.All;

            foreach (UIType uiType in Enum.GetValues(typeof(UIType)))
            {
                if (elements.HasFlag(uiType))
                {
                    // Disable any renderers that are supposed to be hidden
                    if (uiElementRenderers.TryGetValue(uiType, out List<Renderer> renderers)) renderers.ForEach(rend => { if (rend != null) rend.enabled = enabled; });

                    // Disable any GameObjects that are supposed to be disabled
                    if (uiElementObjects.TryGetValue(uiType, out List<GameObject> objects)) objects.ForEach(obj => obj?.SetActive(enabled));

                    // Tween the alpha of any graphics
                    if (uiElementGraphics.TryGetValue(uiType, out List<Graphic> graphics)) graphics.ForEach(g => DOFade(g, enabled ? 1 : 0, time));

                    // Special cases
                    if (uiType == UIType.FourByThreeBars)
                    {
                        toggleFourByThree.animator.Play(enabled ? "4x3TransitionIn" : "4x3TransitionOut", -1, 0.99f);
                    }
                    else if (uiType == UIType.HitEffects)
                    {
                        activeEffectsParent.localScale = enabled ? Vector3.one : Vector3.zero;
                    }
                    else if (uiType == UIType.Notes)
                    {
                        hideNotes = !enabled;
                    }
                }
            }
        }


        private static void SetUISlideState(SlideUIType elements, bool enabled)
        {
            if (elements == default) elements = SlideUIType.All;

            foreach (SlideUIType uiType in Enum.GetValues(typeof(SlideUIType)))
            {
                if (elements.HasFlag(uiType))
                {
                    if (uiSlideElements.TryGetValue(uiType, out RhythmGameSlideOutUI slideUI))
                    {
                        slideUI._startedIDK = true;

                        bool original = slideUI.rhythmController.hideUIOnStart;
                        slideUI.rhythmController.hideUIOnStart = true;

                        if (enabled) slideUI.OnPlay();
                        else slideUI.Complete(true);

                        slideUI.rhythmController.hideUIOnStart = original;
                    }

                    if (uiScaleElements.TryGetValue(uiType, out List<ScaleOnSongStart> scaleUIs) && scaleUIs != null)
                    {
                        scaleUIs.ForEach(scale => scale.delayTimer = enabled ? 20 : 10);
                    }

                    // Special cases
                    if (uiType == SlideUIType.FourByThreeBars)
                    {
                        toggleFourByThree.useFourByThree = enabled;
                    }
                }
            }
        }



        private static void DOFade(Graphic target, float endValue, float time)
        {
            TweenerCore<Color, Color, ColorOptions> tweenerCore = DOTween.ToAlpha(() => target.color, delegate (Color x) { target.color = x; }, endValue, time);
            tweenerCore.SetTarget(target);
        }
    }
}