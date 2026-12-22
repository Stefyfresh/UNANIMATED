using Rhythm;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace UNANIMATED.VideoPlayback
{
    public static class VideoPlaybackController
    {
        public static readonly float videoPlayerScale = 0.671f;
        public static readonly float seekCooldownTime = 0.2f;
        public static readonly float videoSyncOffsetMaxThreshold = 175f;
        public static readonly float videoSyncFrameOffsetThreshold = 1.2f;
        public static readonly float videoSyncSpeed = 0.5f;

        // Logging
        public static bool debugLoggingEnabled = true;
        public static bool timeLoggingEnabled = false;

        // States
        public static bool showVideo;
        public static VideoPlayer player;
        public static bool isPlaying;
        public static bool isSeeking;
        public static float currentSeekCooldown;
        public static bool isDone;
        public static float videoSyncOffset;
        public static float videoSyncCorrectionVelocity;
        public static VideoLockMode videoLockMode;
        public static Vector3 videoLockPosition;
        public static Quaternion videoLockRotation;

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
            isPlaying = false;
            isSeeking = false;
            currentSeekCooldown = 0;
            isDone = false;
            videoSyncOffset = 0;
            videoSyncCorrectionVelocity = 0;
            videoLockMode = VideoLockMode.None;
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
                    showVideo = true;
                    break;

                case VideoOption.AspectRatioMode:
                    player.aspectRatio = currentCommand.GetEnumParam<VideoAspectRatio>(1);
                    break;

                case VideoOption.Lock:
                    videoLockMode = currentCommand.GetEnumParam<VideoLockMode>(1);

                    if (videoLockMode == VideoLockMode.ToWorld)
                    {
                        videoLockPosition = player.transform.position;
                        videoLockRotation = player.transform.rotation;
                    }
                    break;
            }
        }


        public static void FixVideoPlayer(GameObject playerGameObject)
        {
            playerGameObject.GetComponent<RawImage>().material = ShaderMaskingController.bgDimMaterial;

            playerGameObject.transform.localScale = Vector3.one * videoPlayerScale;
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
    }
}