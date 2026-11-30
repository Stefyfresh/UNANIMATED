using Rhythm;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace UNANIMATED.VideoPlayback
{
    public static class VideoPlaybackController
    {
        public static readonly float seekCooldown = 1f;
        public static readonly float videoSyncOffsetMaxThreshold = 150f;
        // public static readonly float videoSyncTimebase = 1f;
        // public static readonly float maxPlaybackSpeedChange = 0.02f;

        // States
        public static bool showVideo;
        public static VideoPlayer player;
        public static bool isPaused;
        public static bool isSeeking;
        public static float seekCooldownTime;
        public static bool isDone;
        public static float videoSyncOffset;
        // public static float videoSyncCorrectionVelocity;
        // public static int numCorrections;

        public static void Reset()
        {
            if (player && player.targetTexture)
            {
                RenderTexture renderTexture = player.targetTexture;
                renderTexture.Release();
                Object.Destroy(renderTexture);
            }

            showVideo = true;
            player = null;
            isPaused = false;
            isSeeking = false;
            seekCooldownTime = 0;
            isDone = false;
            videoSyncOffset = 0;
            // videoSyncCorrectionVelocity = 0;
            // numCorrections = 0;
        }


        public static void FixVideoPlayer(GameObject playerGameObject)
        {
            playerGameObject.GetComponent<RawImage>().material = ShaderMaskingController.bgDimMaterial;

            playerGameObject.transform.localScale = new Vector3(0.671f, 0.671f, 0.671f);
            playerGameObject.transform.localPosition = new Vector3(playerGameObject.transform.localPosition.x, playerGameObject.transform.localPosition.y, 60);
        }


        public static RenderTexture CreateRenderTexture()
        {
            RenderTextureFormat textureFormat = SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBHalf) ? RenderTextureFormat.ARGBHalf : RenderTextureFormat.ARGB32;
            RenderTexture renderTexture = new RenderTexture(3840, 2160, 32, textureFormat)
            {
                useMipMap = false,
                autoGenerateMips = false,
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                antiAliasing = 1
            };

            return renderTexture;
        }


        public static void ParseCommand(CommandEventInfo currentCommand)
        {
            VideoOption type = currentCommand.GetEnumParamForced<VideoOption>(0);

            UNANIMATED.Logger.LogInfo($"Parsed video command at {currentCommand.Time} ms: {type} | params {currentCommand.ParamString} | length {currentCommand.Duration:0} ms");

            switch (type)
            {
                case VideoOption.Hide:
                    showVideo = false;
                    break;
                case VideoOption.Show:
                    // SeekToVideoTime(RhythmController.Instance.songTracker.Position / 1000f);
                    showVideo = true;
                    break;
                case VideoOption.AspectRatioMode:
                    player.aspectRatio = currentCommand.GetEnumParam<VideoAspectRatio>(1);
                    break;
            }
        }


        public static void SeekToVideoTime(double time)
        {
            if (player)
            {
                player.playbackSpeed = 1f;
                player.frame = (long)(player.frameRate * time);
                videoSyncOffset = 0;
                isSeeking = true;
            }
        }
    }
}