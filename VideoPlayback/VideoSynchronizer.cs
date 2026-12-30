using System;
using Rhythm;
using UnityEngine;
using UnityEngine.Video;

namespace UNANIMATED.VideoPlayback
{
    public class VideoSynchronizer : MonoBehaviour
    {
        // Constants
        private static readonly bool debugLogging = true;
        private static readonly float seekCooldownTime = 0.10f;
        private static readonly float videoSyncOffsetMaxThreshold = 150f;
        private static readonly float videoSyncFrameOffsetThreshold = 1.10f;

        private VideoPlayer player;
        private RhythmController controller;
        private float _videoTimeOffset;

        private bool _isPlaying;
        private bool _isSeeking;
        private bool _isDone;
        private bool _ignoreController;
        private float _currentSeekCooldown;

        // Position is the SongTracker position PLUS 60 ms to account for the -60 offset in charts that is 
        // inversely compensated for with players' chart offset, converted to seconds, minus the video time offset
        private float PositionSec => controller != null ? controller.songTracker.Position / 1000f + 0.060f - _videoTimeOffset : 0;


        private void Awake()
        {
            // Get objects
            player = GetComponent<VideoPlayer>();
            controller = RhythmController.Instance;


            // Set values
            player.waitForFirstFrame = false;
            player.skipOnDrop = true;
            player.isLooping = false;
            player.playOnAwake = false;
            player.timeReference = VideoTimeReference.ExternalTime;
            player.timeUpdateMode = VideoTimeUpdateMode.GameTime;
            player.externalReferenceTime = 0.0;


            // Seek completed event
            player.seekCompleted += OnSeekCompleted;


            // Prepare completed event
            player.prepareCompleted += OnPrepareCompleted;


            // End of video event
            player.loopPointReached += OnComplete;


            // Logging stuff
            if (debugLogging)
            {
                player.frameDropped += (v) => UNANIMATED.Logger.LogMessage("Video frame dropped!");
                player.clockResyncOccurred += (v, s) => UNANIMATED.Logger.LogMessage($"Video resync occurred! Set to time {s:0.000} s");
            }
        }


        private void Update()
        {
            if (player != null && controller != null && player.isPrepared && player.canSetTime)
            {
                // Don't do anything if video is not valid yet or is done
                if (_isDone || PositionSec < 0) return;


                // Secondary done check
                if (!_isDone && (Math.Max(PositionSec, player.time) >= player.length || player.frame >= (long)player.frameCount)) OnComplete();


                // Set reference time
                if (!_ignoreController) player.externalReferenceTime = Math.Max(0, PositionSec);


                // Prevent player from randomly pausing when ignoring controller
                else if (player.isPaused) player.Play();


                // Don't do sync code if video is ignoring controller
                if (_ignoreController) return;


                // Controller end fix
                if (!_ignoreController && controller.isInFinalHitSlowmo)
                {
                    if (debugLogging) UNANIMATED.Logger.LogMessage("Video is now disconnected from RhythmController!");
                    _ignoreController = true;
                    player.timeReference = VideoTimeReference.Freerun;
                    player.timeUpdateMode = VideoTimeUpdateMode.UnscaledGameTime;
                }


                // Decrement seek cooldown time
                if (_currentSeekCooldown > 0) _currentSeekCooldown -= Time.deltaTime;


                // Pause video if game is paused
                if (Time.timeScale == 0 && _isPlaying)
                {
                    player.Pause();
                    _isPlaying = false;
                }


                // Play video if video is not playing and game is unpaused
                else if (Time.timeScale > 0 && (player.isPaused || !_isPlaying))
                {
                    player.Play();
                    _isPlaying = true;
                }


                // Synchronize and seek video if necessary
                if (!_isSeeking && _currentSeekCooldown <= 0)
                {
                    // If video is very off sync, fix it
                    if (Mathf.Abs((float)(PositionSec - player.time) * 1000f) >= videoSyncOffsetMaxThreshold)
                    {
                        if (debugLogging) UNANIMATED.Logger.LogMessage("Video is very off-sync, fixing!");
                        SeekToVideoTime(PositionSec);
                    }

                    double delta = player.time - PositionSec;
                    if (Math.Abs(delta) > videoSyncFrameOffsetThreshold / player.frameRate)
                    {
                        if (delta > 0)
                        {
                            // Video is too fast, pause it for a frame
                            if (debugLogging) UNANIMATED.Logger.LogMessage("Video is too fast, pausing for a frame!");
                            _isPlaying = false;
                            player.Pause();
                            BlockNewSeeking();

                        }
                        else if (delta < 0)
                        {
                            // Video is too slow, step forward a frame
                            if (debugLogging) UNANIMATED.Logger.LogMessage("Video is too slow, stepping forward a frame!");
                            player.StepForward();
                            BlockNewSeeking();
                        }
                    }
                }
            }
        }


        public void SetVideoTimeOffset(float offsetSeconds)
        {
            _videoTimeOffset = offsetSeconds;
        }


        private void SeekToVideoTime(double timeSeconds)
        {
            if (player)
            {
                // player.frame = (long)(player.frameRate * timeSeconds);
                player.time = timeSeconds;
                _isSeeking = true;
            }
        }


        private void BlockNewSeeking()
        {
            _currentSeekCooldown = seekCooldownTime;
        }


        private void OnPrepareCompleted(VideoPlayer v)
        {
            // On prepare completed, play the video
            if (PositionSec > 0)
            {
                v.Play();
                SeekToVideoTime(PositionSec);
                _isPlaying = true;
            }
            else if (_videoTimeOffset < 0)
            {
                SeekToVideoTime(-_videoTimeOffset);
            }
            // else v.Pause();
            if (debugLogging) UNANIMATED.Logger.LogMessage("Video prepare completed!");
        }


        private void OnSeekCompleted(VideoPlayer v)
        {
            if (debugLogging) UNANIMATED.Logger.LogMessage("Video seek completed!");
            _isSeeking = false;
            BlockNewSeeking();
        }


        private void OnComplete(VideoPlayer v = null)
        {
            if (debugLogging) UNANIMATED.Logger.LogMessage("Video ended!");
            _isDone = true;
            player.Pause();
        }
    }
}