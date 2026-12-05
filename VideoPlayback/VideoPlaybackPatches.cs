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
                    VideoPlaybackController.FixVideoPlayer(__instance.transform.Find("Video Player").gameObject);

                    // Set video references
                    VideoPlaybackController.showVideo = true;
                    VideoPlaybackController.player = __instance.video;
                    VideoPlaybackController.isSeeking = false;

                    // Set video stuff
                    __instance.ResetMaskUpdate();
                    __instance.video.source = VideoSource.Url;
                    __instance.video.url = "file:///" + progression.customVideoPath.Replace("\\", "/");
                    __instance.video.waitForFirstFrame = false;
                    __instance.video.skipOnDrop = false;
                    __instance.video.isLooping = false;
                    __instance.video.timeReference = VideoTimeReference.ExternalTime;
                    __instance.video.timeUpdateMode = VideoTimeUpdateMode.GameTime;
                    __instance.video.audioOutputMode = VideoAudioOutputMode.None;
                    __instance.video.aspectRatio = VideoAspectRatio.FitInside;
                    __instance.video.externalReferenceTime = 0.0;
                    __instance.videoRenderTexture.texture = __instance.video.targetTexture = VideoPlaybackController.CreateRenderTexture();
                    __instance.videoRenderTexture.color = __instance.videoColor;
                    __instance.playOnSongStart = true;

                    // Subscribe to events
                    __instance.video.seekCompleted += (v) =>
                    {
                        VideoPlaybackController.isSeeking = false;
                        VideoPlaybackController.seekCooldownTime = VideoPlaybackController.seekCooldown;
                    };
                    __instance.video.prepareCompleted += (v) =>
                    {
                        v.Play();
                        v.frame = (long)(v.frameRate * RhythmController.Instance.songTracker.Position / 1000f);
                    };
                    __instance.video.loopPointReached += (v) =>
                    {
                        VideoPlaybackController.isDone = true;
                    };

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
            // most of this doesn't work because the video player is STUPID
            // I won't even try to comment it, this is all a mess

            if (UNANIMATED.effectsEnabled && UNANIMATED.videoEnabled && __instance.gameObject.scene == SceneController.primaryScene && __instance.video && !string.IsNullOrEmpty(__instance.video.url))
            {
                VideoPlayer player = __instance.video;
                float position = __instance.controller.songTracker.Position / 1000f;
                player.externalReferenceTime = position;

                VideoPlaybackController.seekCooldownTime -= Time.deltaTime;

                if (VideoPlaybackController.showVideo != __instance.videoRenderTexture.enabled) __instance.videoRenderTexture.enabled = VideoPlaybackController.showVideo;

                if (!player.isPrepared || !player.canSetTime || VideoPlaybackController.isDone) return;

                // VideoPlaybackController.videoSyncOffset = Mathf.Clamp(VideoPlaybackController.videoSyncOffset - (float)(player.time - position) * 1000f * Time.deltaTime * VideoPlaybackController.videoSyncKI, -VideoPlaybackController.videoSyncOffsetMaxThreshold, VideoPlaybackController.videoSyncOffsetMaxThreshold);
                if (!VideoPlaybackController.isSeeking && VideoPlaybackController.seekCooldownTime <= VideoPlaybackController.seekCooldown / 2f) VideoPlaybackController.videoSyncOffset = Mathf.SmoothDamp(VideoPlaybackController.videoSyncOffset, -(float)(player.time - position) * 1000f, ref VideoPlaybackController.videoSyncCorrectionVelocity, VideoPlaybackController.videoSyncTimebase);

                if (JeffBezosController.approachTimeScale == 0)
                {
                    if (!VideoPlaybackController.isPaused)
                    {
                        VideoPlaybackController.isPaused = true;
                        VideoPlaybackController.videoSyncOffset = 0;
                        player.playbackSpeed = 0f;
                        // player.Stop();
                    }
                }
                else if (Time.timeScale > 0 && JeffBezosController.approachTimeScale == Time.timeScale && (player.isPaused || VideoPlaybackController.isPaused))
                {
                    VideoPlaybackController.isPaused = false;
                    player.playbackSpeed = 1f;
                    player.Play();
                    // player.Prepare();
                    VideoPlaybackController.SeekToVideoTime(position);
                }
                else if (!VideoPlaybackController.isSeeking)
                {
                    // if (VideoPlaybackController.seekCooldownTime <= 0 && Mathf.Abs((float)(player.time - position)) >= VideoPlaybackController.videoSyncOffsetMaxThreshold / 1000f)
                    if (VideoPlaybackController.seekCooldownTime <= 0 && Mathf.Abs(VideoPlaybackController.videoSyncOffset) >= VideoPlaybackController.videoSyncOffsetMaxThreshold)
                    {
                        // UNANIMATED.Logger.LogInfo("Video is very off-sync, fixing!");
                        player.Play();
                        VideoPlaybackController.SeekToVideoTime(position);
                        // VideoPlaybackController.numCorrections++;
                    }
                    // else if (VideoPlaybackController.numCorrections <= 4 && VideoPlaybackController.seekCooldownTime <= -VideoPlaybackController.seekCooldown)
                    // {
                    //     float playbackFactor = VideoPlaybackController.videoSyncOffset / 1000f;
                    //     if (Mathf.Abs(playbackFactor) > 0.005f) player.playbackSpeed = 1f + Mathf.Clamp(playbackFactor, -VideoPlaybackController.maxPlaybackSpeedChange, VideoPlaybackController.maxPlaybackSpeedChange);
                    // }
                }


                // UNANIMATED.Logger.LogInfo($"{player.isPaused} | Pos: {position:0.000} | Vid: {player.time:0.000} | Clock: {player.clockTime:0.000} | D: {(player.time - position) * 1000f:0} | Off: {VideoPlaybackController.videoSyncOffset:0.0} | Spd: {player.playbackSpeed:0.00}");
            }
        }
    }

}