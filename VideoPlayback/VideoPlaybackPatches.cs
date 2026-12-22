using System;
using System.IO;
using HarmonyLib;
using Rhythm;
using UNANIMATED.StageScene;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace UNANIMATED.VideoPlayback
{
    [HarmonyPatch(typeof(RhythmStencilMasks))]
    [HarmonyPatch(nameof(RhythmStencilMasks.Init))]
    internal class RhythmStencilMasksInitPatch
    {
        static void Postfix(ref RhythmStencilMasks __instance)
        {
            if (UNANIMATED.effectsEnabled && UNANIMATED.videoEnabled && JeffBezosController.rhythmProgression is ArcadeProgression progression && __instance.gameObject.scene == SceneController.primaryScene)
            {
                // Play video if it exists
                if (progression.customVideoPath != null && File.Exists(progression.customVideoPath) && UNANIMATED.effectsEnabled)
                {
                    UNANIMATED.Logger.LogInfo("Custom video found and video playback is enabled! Playing video.");

                    // Set shader
                    VideoPlaybackController.FixVideoPlayer(__instance.video.gameObject);

                    // Set video references
                    VideoPlaybackController.showVideo = true;
                    VideoPlaybackController.player = __instance.video;
                    VideoPlaybackController.isSeeking = false;
                    VideoPlaybackController.isPlaying = false;
                    VideoPlaybackController.videoSyncOffset = 0;

                    // Set video stuff
                    __instance.ResetMaskUpdate();
                    __instance.video.source = VideoSource.Url;
                    __instance.video.url = "file:///" + progression.customVideoPath.Replace("\\", "/");
                    __instance.video.audioOutputMode = VideoAudioOutputMode.None;
                    __instance.video.aspectRatio = VideoAspectRatio.FitInside;
                    __instance.videoRenderTexture.texture = __instance.video.targetTexture = VideoPlaybackController.CreateRenderTexture();
                    __instance.videoRenderTexture.color = __instance.videoColor;
                    __instance.playOnSongStart = false;
                    __instance.allowVariableAnim = false;

                    // Subscribe to events
                    if (VideoPlaybackController.timeLoggingEnabled)
                    {
                        __instance.video.seekCompleted += (v) => VideoPlaybackController.videoSyncOffset = 0;
                        __instance.video.clockResyncOccurred += (v, s) => VideoPlaybackController.videoSyncOffset = 0;
                        __instance.video.frameDropped += (v) => UNANIMATED.Logger.LogMessage("Video frame dropped!");
                    }

                    // Add video playback synchronizer
                    __instance.video.gameObject.AddComponent<VideoSynchronizer>();


                    // Prepare video
                    __instance.video.Prepare();
                }
            }
        }
    }



    [HarmonyPatch(typeof(RhythmStencilMasks))]
    [HarmonyPatch(nameof(RhythmStencilMasks.Update))]
    internal class StencilUpdatePatch
    {
        static void Postfix(ref RhythmStencilMasks __instance)
        {
            if (UNANIMATED.effectsEnabled && UNANIMATED.videoEnabled && __instance.gameObject.scene == SceneController.primaryScene && __instance.video && !string.IsNullOrEmpty(__instance.video.url))
            {
                // Get player
                VideoPlayer player = __instance.video;


                // Set video enabled state
                if (VideoPlaybackController.showVideo != __instance.videoRenderTexture.enabled) __instance.videoRenderTexture.enabled = VideoPlaybackController.showVideo;


                // Video lock state
                if (VideoPlaybackController.videoLockMode == VideoLockMode.ToWorld)
                {
                    __instance.transform.position = VideoPlaybackController.videoLockPosition;
                    __instance.transform.rotation = VideoPlaybackController.videoLockRotation;
                }
                else if (VideoPlaybackController.videoLockMode == VideoLockMode.ToCamera)
                {
                    __instance.transform.position = RhythmCamera.instance.transform.position;
                    __instance.transform.rotation = RhythmCamera.instance.transform.rotation;
                }
                else if (__instance.transform.localPosition != Vector3.zero)
                {
                    __instance.transform.localPosition = Vector3.zero;
                }


                // Time logging
                float positionSec = __instance.controller.songTracker.Position / 1000f;
                if (VideoPlaybackController.timeLoggingEnabled && positionSec > 0.5f)
                {
                    // Video sync offset is the smoothed difference between the current frame time and the actual audio time, used for debugging
                    VideoPlaybackController.videoSyncOffset = Mathf.SmoothDamp(VideoPlaybackController.videoSyncOffset, -(float)(player.time - positionSec) * 1000f, ref VideoPlaybackController.videoSyncCorrectionVelocity, VideoPlaybackController.videoSyncSpeed);
                    UNANIMATED.Logger.LogInfo($"{player.isPaused} | Pos: {positionSec:0.000} | Vid: {player.time:0.000} | Clk: {player.clockTime:0.000} | D: {(player.time - positionSec) * 1000f:0} | Off: {VideoPlaybackController.videoSyncOffset:0.0}");
                }
            }
        }
    }
}
