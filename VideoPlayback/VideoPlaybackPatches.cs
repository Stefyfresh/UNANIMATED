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
                    __instance.video.waitForFirstFrame = false;
                    __instance.video.skipOnDrop = true;
                    __instance.video.isLooping = false;
                    __instance.video.playOnAwake = false;
                    __instance.video.timeReference = VideoTimeReference.ExternalTime;
                    __instance.video.timeUpdateMode = VideoTimeUpdateMode.GameTime;
                    __instance.video.audioOutputMode = VideoAudioOutputMode.None;
                    __instance.video.aspectRatio = VideoAspectRatio.FitInside;
                    __instance.video.externalReferenceTime = 0.0;
                    __instance.videoRenderTexture.texture = __instance.video.targetTexture = VideoPlaybackController.CreateRenderTexture();
                    __instance.videoRenderTexture.color = __instance.videoColor;
                    __instance.playOnSongStart = false;
                    __instance.allowVariableAnim = false;

                    // Subscribe to events

                    __instance.video.seekCompleted += (v) =>
                    {
                        VideoPlaybackController.isSeeking = false;
                        VideoPlaybackController.videoSyncOffset = 0;
                        VideoPlaybackController.currentSeekCooldown = VideoPlaybackController.seekCooldownTime;
                        if (VideoPlaybackController.debugLoggingEnabled) UNANIMATED.Logger.LogMessage("Video seek completed!");
                    };

                    __instance.video.prepareCompleted += (v) =>
                    {
                        // On prepare completed, play the video
                        float positionSec = RhythmController.Instance.songTracker.Position / 1000f;
                        if (positionSec >= 0)
                        {
                            v.Play();
                            VideoPlaybackController.SeekToVideoTime(positionSec);
                            VideoPlaybackController.isPlaying = true;
                        }
                        else v.Pause();
                        if (VideoPlaybackController.debugLoggingEnabled) UNANIMATED.Logger.LogMessage("Video prepare completed!");
                    };

                    __instance.video.loopPointReached += (v) =>
                    {
                        VideoPlaybackController.isDone = true;
                        if (VideoPlaybackController.debugLoggingEnabled) UNANIMATED.Logger.LogMessage("Video ended!");
                    };


                    __instance.video.clockResyncOccurred += (v, s) =>
                    {
                        VideoPlaybackController.videoSyncOffset = 0;
                        if (VideoPlaybackController.debugLoggingEnabled) UNANIMATED.Logger.LogMessage($"Video resync occurred! {s:0.000} s");
                    };

                    if (VideoPlaybackController.debugLoggingEnabled)
                    {
                        __instance.video.frameDropped += (v) => UNANIMATED.Logger.LogMessage("Video frame dropped!");
                    }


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


                // Get current audio position
                float positionSec = __instance.controller.songTracker.Position / 1000f;


                // Don't do sync code if video is not valid yet or is done or the song has not started yet
                if (!player.isPrepared || !player.canSetTime || VideoPlaybackController.isDone || positionSec < 0) return;


                // Get and set reference time
                player.externalReferenceTime = positionSec;


                // Decrement seek cooldown time
                if (VideoPlaybackController.currentSeekCooldown > 0) VideoPlaybackController.currentSeekCooldown -= Time.deltaTime;
                else if (VideoPlaybackController.debugLoggingEnabled && positionSec > 0.5f)
                {
                    // Video sync offset is the smoothed difference between the current frame time and the actual audio time, used for debugging
                    VideoPlaybackController.videoSyncOffset = Mathf.SmoothDamp(VideoPlaybackController.videoSyncOffset, -(float)(player.time - positionSec) * 1000f, ref VideoPlaybackController.videoSyncCorrectionVelocity, VideoPlaybackController.videoSyncSpeed);
                }


                // Pause video if game is paused
                if (Time.timeScale == 0 && VideoPlaybackController.isPlaying)
                {
                    player.Pause();
                    VideoPlaybackController.isPlaying = false;
                }


                // Play video if video is not playing and game is unpaused
                else if (Time.timeScale > 0 && (player.isPaused || !VideoPlaybackController.isPlaying))
                {
                    player.Play();
                    VideoPlaybackController.isPlaying = true;
                    VideoPlaybackController.videoSyncOffset = 0;
                }


                // Synchronize and seek video if necessary
                if (!VideoPlaybackController.isSeeking && VideoPlaybackController.currentSeekCooldown <= 0)
                {
                    // If video is very off sync, fix it
                    if (Mathf.Abs((float)(positionSec - player.time) * 1000f) >= VideoPlaybackController.videoSyncOffsetMaxThreshold || Mathf.Abs(VideoPlaybackController.videoSyncOffset) > VideoPlaybackController.videoSyncOffsetMaxThreshold)
                    {
                        if (VideoPlaybackController.debugLoggingEnabled) UNANIMATED.Logger.LogMessage("Video is very off-sync, fixing!");
                        VideoPlaybackController.SeekToVideoTime(positionSec);
                    }

                    double delta = player.time - positionSec;
                    if (Math.Abs(delta) > VideoPlaybackController.videoSyncFrameOffsetThreshold / player.frameRate)
                    {
                        if (delta > 0)
                        {
                            // Video is too fast, pause it for a frame
                            player.Pause();
                            VideoPlaybackController.isPlaying = false;
                            if (VideoPlaybackController.debugLoggingEnabled) UNANIMATED.Logger.LogMessage("Video is too fast, pausing for a frame!");
                            VideoPlaybackController.videoSyncOffset = 0;
                            VideoPlaybackController.currentSeekCooldown = VideoPlaybackController.seekCooldownTime;

                        }
                        else if (delta < 0)
                        {
                            // Video is too slow, step forward a frame
                            player.StepForward();
                            if (VideoPlaybackController.debugLoggingEnabled) UNANIMATED.Logger.LogMessage("Video is too slow, stepping forward a frame!");
                            VideoPlaybackController.videoSyncOffset = 0;
                            VideoPlaybackController.currentSeekCooldown = VideoPlaybackController.seekCooldownTime;
                        }
                    }
                }


                // Time logging
                if (VideoPlaybackController.timeLoggingEnabled) UNANIMATED.Logger.LogInfo($"{player.isPaused} | Pos: {positionSec:0.000} | Vid: {player.time:0.000} | Clk: {player.clockTime:0.000} | D: {(player.time - positionSec) * 1000f:0} | Off: {VideoPlaybackController.videoSyncOffset:0.0}");
            }
        }
    }

}