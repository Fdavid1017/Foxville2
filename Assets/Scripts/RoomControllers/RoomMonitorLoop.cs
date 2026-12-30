using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Video;

namespace MainGame.RoomControllers
{
    public class RoomMonitorLoop : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] RawImage display;
        [SerializeField] VideoPlayer player;
        Canvas videoCanvas;
        bool hovering;

        void Awake()
        {
            player.playOnAwake = false;
            player.isLooping = true;
            player.audioOutputMode = VideoAudioOutputMode.None;
            player.renderMode = VideoRenderMode.APIOnly;
            videoCanvas = display.GetComponentInParent<Canvas>();
            videoCanvas.enabled = false;
            display.enabled = false;
        }

        void OnEnable()
        {
            player.prepareCompleted += OnPrepared;
            player.errorReceived += OnVideoError;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            hovering = true;
            if (player.clip == null) return;
            player.Prepare();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            SwitchOff();
        }

        void OnPrepared(VideoPlayer source)
        {
            if (!hovering) return;

            RectTransform panel = display.rectTransform;
            Rect panelRect = panel.rect;
            Vector3 panelScale = panel.lossyScale;
            float panelAspect = Mathf.Abs(panelRect.width * panelScale.x / (panelRect.height * panelScale.y));
            float clipAspect = (float)source.width / source.height;
            float width = Mathf.Min(1f, panelAspect / clipAspect);
            float height = Mathf.Min(1f, clipAspect / panelAspect);
            display.uvRect = new Rect((1f - width) / 2f, (1f - height) / 2f, width, height);
            source.Play();
        }

        void Update()
        {
            if (!hovering || display.enabled || player.frame < 0 || player.texture == null) return;
            display.texture = player.texture;
            display.enabled = true;
            videoCanvas.enabled = true;
        }

        void OnVideoError(VideoPlayer source, string message)
        {
            SwitchOff();
            Debug.LogWarning($"Monitor animation: {message}", this);
        }

        void OnDisable()
        {
            player.prepareCompleted -= OnPrepared;
            player.errorReceived -= OnVideoError;
            SwitchOff();
        }

        void SwitchOff()
        {
            hovering = false;
            videoCanvas.enabled = false;
            display.enabled = false;
            display.texture = null;
            player.Stop();
        }
    }
}
