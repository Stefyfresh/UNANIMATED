using BepInEx;
using BepInEx.Logging;
using System.Collections.Generic;
using HarmonyLib;
using Rhythm;
using DG.Tweening;
using UnityEngine;
using Arcade.UI.SongSelect;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using System;
using System.Linq;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;
using UNANIMATED.CameraControl;
using UNANIMATED.Character;
using UNANIMATED.VideoPlayback;
using UNANIMATED.Gameplay;
using UNANIMATED.UI;
using UNANIMATED.StageScene;
using UNANIMATED.Visuals;
using BepInEx.Configuration;
using UNANIMATED.Countdown;
using UNANIMATED.Game;
using UNANIMATED.Utils;


namespace UNANIMATED
{
    [BepInPlugin(PLUGIN_GUID, PLUGIN_NAME, PLUGIN_VERSION)]
    [BepInProcess("UNBEATABLE.exe")]
    public class UNANIMATED : BaseUnityPlugin
    {
        public const string PLUGIN_GUID = "com.stefyfresh.UNANIMATED";
        public const string PLUGIN_NAME = "Stefyfresh's UNANIMATED";
        public const string PLUGIN_VERSION = "0.1.33";
        internal static new ManualLogSource Logger;


        // Global queue
        public static Queue<CommandEventInfo> events = [];
        public static List<CommandEventInfo> beatmapEvents = [];


        // States
        public static bool effectsEnabled;
        public static bool videoEnabled;
        public static bool effectsWereEnabled;


        // Configs
        public static ConfigEntry<bool> enableUNANIMATED;
        public static ConfigEntry<bool> enableSceneSwitching;
        public static ConfigEntry<bool> enableForcedDefaultStage;
        public static ConfigEntry<bool> enableCameraMotion;
        // public static ConfigEntry<KeyCode> fourKeyLane1Key;
        // public static ConfigEntry<KeyCode> fourKeyLane2Key;
        // public static ConfigEntry<KeyCode> fourKeyLane3Key;
        // public static ConfigEntry<KeyCode> fourKeyLane4Key;


        // Songs
        public static List<BeatmapIndex.Song> customUNANIMATEDSongs = [];


        // Instance for getting the GameObject
        public static UNANIMATED Instance { get; private set; }

        private void Awake()
        {
            Logger = base.Logger;
            Logger.LogInfo($"Plugin {PLUGIN_GUID} is loaded!");
            var harmony = new Harmony(PLUGIN_GUID);
            harmony.PatchAll();

            Instance = this;

            enableUNANIMATED = Config.Bind(
                "General",
                "Enable UNANIMATED",
                true,
                "A global toggle to allow UNANIMATED to run on supported custom charts."
            );

            enableSceneSwitching = Config.Bind(
                "General",
                "Enable Scene Switching",
                true,
                "Enables UNANIMATED's scene switching feature. If disabled, it will use the default or currently selected scene.\nScene switching has a memory, performance, and load time impact so this setting is included in case that is not desired."
            );

            enableForcedDefaultStage = Config.Bind(
                "General",
                "Enable Forced Default Stage",
                true,
                "If enabled, any charts that include a command to set the default stage will have the custom default stage force enabled whether or not you have selected default stage in your settings."
            );

            enableCameraMotion = Config.Bind(
                "General",
                "Enable Forced Camera Motion",
                true,
                "If enabled, any charts that include a command to turn on or off camera motion will ignore your current camera motion settings and change mid-chart as specified by the charter."
            );

            // fourKeyLane1Key = Config.Bind(
            //     "Four Key Mode",
            //     "Lane 1 Key",
            //     KeyCode.None,
            //     "This is the key that will be used for lane 1 (the leftmost lane) in four key mode when it is enabled in UNANIMATED."
            // );

            // fourKeyLane2Key = Config.Bind(
            //     "Four Key Mode",
            //     "Lane 2 Key",
            //     KeyCode.None,
            //     "This is the key that will be used for lane 2 (the left middle lane) in four key mode when it is enabled in UNANIMATED."
            // );

            // fourKeyLane3Key = Config.Bind(
            //     "Four Key Mode",
            //     "Lane 3 Key",
            //     KeyCode.None,
            //     "This is the key that will be used for lane 3 (the right middle lane) in four key mode when it is enabled in UNANIMATED."
            // );

            // fourKeyLane4Key = Config.Bind(
            //     "Four Key Mode",
            //     "Lane 4 Key",
            //     KeyCode.None,
            //     "This is the key that will be used for lane 4 (the rightmost lane) in four key mode when it is enabled in UNANIMATED."
            // );

            // Reload the songs
            enableSceneSwitching.SettingChanged += (s, r) =>
            {
                customUNANIMATEDSongs.ForEach((song) => song.forceStageScene = enableForcedDefaultStage.Value);
            };

            // Initialize Actions
            SceneController.onScenePreloadComplete += VisualController.GetDayNightSystems;
        }
    }



    // *Stuff to do when the rhythm scene is first loaded to make the mod work
    [HarmonyPatch(typeof(RhythmController))]
    [HarmonyPatch(nameof(RhythmController.InitializeController))]
    internal class ControllerAwakePatch
    {
        static void Postfix(ref RhythmController __instance)
        {
            // Don't do stuff while preloading
            if (SceneController.preloadingScenes) return;

            // Don't do stuff if the mod is not enabled
            if (!UNANIMATED.enableUNANIMATED.Value) return;


            try
            {
                // Parse events
                UNANIMATED.beatmapEvents = __instance.beatmap.events
                    .Where(e => Enum.TryParse<ControlCommand>(e.eventType, out _) && !int.TryParse(e.eventType, out _))
                    .Select(e => new CommandEventInfo(e)).ToList();

                UNANIMATED.events = new Queue<CommandEventInfo>(UNANIMATED.beatmapEvents.Where(e => e.Command != ControlCommand.UNANIMATED));

                // Enable effects if custom chart and enable command is present
                if (JeffBezosController.rhythmProgression is ArcadeProgression arcadeProgression && arcadeProgression.isCustomChart)
                {
                    if (UNANIMATED.beatmapEvents.Any(e => e.Command == ControlCommand.UNANIMATED && e.GetEnumParam<GeneralOptions>(0) == GeneralOptions.Enable))
                    {

                        // Set state
                        UNANIMATED.effectsEnabled = true;
                        UNANIMATED.effectsWereEnabled = true;
                        UNANIMATED.videoEnabled = false;


                        // Check general options
                        foreach (CommandEventInfo currentCommand in UNANIMATED.beatmapEvents.Where(e => e.Command == ControlCommand.UNANIMATED))
                        {
                            GeneralOptions option = currentCommand.GetEnumParam<GeneralOptions>(0);
                            switch (option)
                            {
                                case GeneralOptions.ShowBackgroundVideo:
                                    UNANIMATED.Logger.LogInfo("Enabled displaying of the background video.");
                                    UNANIMATED.videoEnabled = true;
                                    break;

                                case GeneralOptions.LegacyCameraUnits:
                                    UNANIMATED.Logger.LogInfo("Using legacy camera units.");
                                    CameraController.legacyCameraUnit = true;
                                    break;

                                case GeneralOptions.DisableCountdown:
                                    UNANIMATED.Logger.LogInfo("Countdown disabled.");
                                    CountdownController.disableCountdown = true;
                                    break;

                                case GeneralOptions.CustomCountdown:
                                    if (!CountdownController.disableCountdown)
                                    {
                                        UNANIMATED.Logger.LogInfo("Custom countdown enabled.");
                                        CountdownController.AddCountdown(currentCommand);
                                    }
                                    break;

                                case GeneralOptions.DisableMouseMovement:
                                    UNANIMATED.Logger.LogInfo("Mouse movement disabled.");
                                    GameplayController.disableMouseMovement = true;
                                    break;

                                    // Not implemented yet

                                    // case GeneralOptions.SingleCameraNotesAreInstant:
                                    //     UNANIMATED.Logger.LogInfo("Using single camera notes are instant.");
                                    //     break;
                            }
                        }

                        // Initialize control classes
                        FontManager.InitializeFonts();
                        Character.CharacterController.Init(__instance);
                        ShaderMaskingController.GetCorrectShaders();
                        VisualController.Init(__instance);
                        UIController.Init(__instance);
                        GameplayController.Init();


                        // Preload scenes if necessary
                        SceneController.RunPreloadScenes();


                        // Start up NOISZ controller
                        NOISZStageController.Init(__instance);


                        // Log success
                        UNANIMATED.Logger.LogInfo($"Effects and animations enabled for chart {__instance.beatmap.metadata.title}!");
                    }
                }
            }
            catch (Exception ex)
            {
                UNANIMATED.Logger.LogError($"Failed to initialize UNANIMATED! {ex}");
                UNANIMATED.effectsEnabled = false;
                UNANIMATED.effectsWereEnabled = false;
            }
        }
    }


    // *Stuff to do when the rhythm scene is unloaded to reset the mod
    [HarmonyPatch(typeof(RhythmController))]
    [HarmonyPatch(nameof(RhythmController.OnDestroy))]
    internal class ControllerOnDestroyPatch
    {
        static void Postfix()
        {
            if (UNANIMATED.effectsEnabled)
            {
                // Reset variables
                UNANIMATED.videoEnabled = false;
                UNANIMATED.effectsEnabled = false;
                UNANIMATED.events = [];
                UNANIMATED.beatmapEvents = [];

                // Reset control classes
                CameraController.Reset();
                Character.CharacterController.Reset();
                GameplayController.Reset();
                SceneController.Reset();
                UIController.Reset();
                VisualController.Reset();
                NOISZStageController.Reset();
                CountdownController.Reset();
                VideoPlaybackController.Reset();
                GameController.Reset();
            }
        }
    }



    // *Global command parsing code loop
    [HarmonyPatch(typeof(RhythmController))]
    [HarmonyPatch(nameof(RhythmController.UpdateCountdown))]
    internal class UpdateCommandsPatch
    {
        static void Postfix(ref RhythmController __instance)
        {
            // Return if not enabled
            if (!UNANIMATED.effectsEnabled || !__instance) return;


            CommandEventInfo currentCommandEvent;
            CommandEventInfo pastCommandEvent = null;

            // Special case for countdown tick that needs to be ran early
            float position = __instance.songTracker.Position;
            if (UNANIMATED.events.Count > 0 && (currentCommandEvent = UNANIMATED.events.TakeWhile(e => e.startTime + CountdownController.countdownOffset < position).FirstOrDefault(e => e.Command == ControlCommand.Countdown)) != null)
            {
                CountdownOption countdownOption = currentCommandEvent.GetEnumParam<CountdownOption>(0);
                if ((countdownOption == CountdownOption.Tick || countdownOption == CountdownOption.Count) && currentCommandEvent.GetIntParam(1) > 0) CountdownController.PlayCountdownTick();
            }

            // Command loop
            while (UNANIMATED.events.Count > 0 && (currentCommandEvent = UNANIMATED.events.Peek()) != null && position >= currentCommandEvent.startTime)
            {
                try
                {
                    // check for duplicate events
                    if (currentCommandEvent.CommandsEqual(pastCommandEvent))
                    {
                        UNANIMATED.events.Dequeue();
                        continue;
                    }

                    // dequeue command and perform logic
                    pastCommandEvent = UNANIMATED.events.Dequeue();

                    ControlCommand commandType = currentCommandEvent.Command;

                    switch (commandType)
                    {
                        // Ignore invalid commands
                        case ControlCommand.None:
                        case ControlCommand.Enable:
                        case ControlCommand.UNANIMATED:
                            continue;

                        // Send command to correct parser
                        case ControlCommand.Camera:
                            CameraController.ParseCommand(currentCommandEvent);
                            break;
                        case ControlCommand.Character:
                            Character.CharacterController.ParseCommand(currentCommandEvent);
                            break;
                        case ControlCommand.Gameplay:
                            GameplayController.ParseCommand(currentCommandEvent);
                            break;
                        case ControlCommand.UI:
                            UIController.ParseCommand(currentCommandEvent);
                            break;
                        case ControlCommand.StageScene:
                            SceneController.SwitchSceneCommand(currentCommandEvent);
                            break;
                        case ControlCommand.Visuals:
                            VisualController.ParseCommand(currentCommandEvent);
                            break;
                        case ControlCommand.Countdown:
                            CountdownController.ParseCommand(currentCommandEvent);
                            break;
                        case ControlCommand.BackgroundVideo:
                            VideoPlaybackController.ParseCommand(currentCommandEvent);
                            break;
                        case ControlCommand.Game:
                            GameController.ParseCommand(currentCommandEvent);
                            break;
                        default:
                            UNANIMATED.Logger.LogInfo($"Parsed unsupported command at {currentCommandEvent.startTime} ms: {commandType} | {currentCommandEvent.ParamString}");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    UNANIMATED.Logger.LogWarning($"Failed to parse command at {currentCommandEvent.startTime} ms! {ex}");
                    // UNANIMATED.Logger.LogWarning($"{ex.StackTrace}");
                }
            }

            try
            {
                if (UNANIMATED.enableSceneSwitching.Value && NOISZStageController.succeededPreloading) NOISZStageController.ManualUpdate(__instance);
                Character.CharacterController.ManualUpdate(__instance);
            }
            catch (Exception ex)
            {
                UNANIMATED.Logger.LogWarning($"Failed to run script updates! {ex.Message}");
                // UNANIMATED.Logger.LogWarning($"{ex.StackTrace}");
            }
        }
    }
}