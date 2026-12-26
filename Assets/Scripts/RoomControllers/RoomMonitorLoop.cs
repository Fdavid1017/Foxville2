using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace MainGame.RoomControllers
{
    [RequireComponent(typeof(VideoPlayer))]
    public class RoomMonitorLoop : MonoBehaviour
    {
        [SerializeField] RawImage display;
        VideoPlayer player;

        void OnEnable()
        {
            player = GetComponent<VideoPlayer>();
            if (display == null || player.clip == null) return;
            display.enabled = false;
            player.playOnAwake = false;
            player.isLooping = true;
            player.audioOutputMode = VideoAudioOutputMode.None;
            player.renderMode = VideoRenderMode.APIOnly;
            player.prepareCompleted += OnPrepared;
            player.errorReceived += OnVideoError;
            player.Prepare();
        }

        void OnPrepared(VideoPlayer source)
        {
            if (isActiveAndEnabled) source.Play();
        }

        void Update()
        {
            if (display == null || player == null || !player.isPrepared ||
                player.texture == null) return;
            display.texture = player.texture;
            display.enabled = true;
        }

        void OnVideoError(VideoPlayer source, string message)
        {
            if (display != null) display.enabled = false;
            Debug.LogWarning($"Monitor animation: {message}", this);
        }

        void OnDisable()
        {
            if (display != null)
            {
                display.enabled = false;
                display.texture = null;
            }

            if (player == null) return;
            player.prepareCompleted -= OnPrepared;
            player.errorReceived -= OnVideoError;
            player.Stop();
        }
    }
}
