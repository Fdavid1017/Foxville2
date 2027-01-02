using UnityEngine;

namespace UI
{
    [RequireComponent(typeof(SpriteRenderer))]
    internal sealed class ShopBackgroundBlur : MonoBehaviour
    {
        SpriteRenderer sprite;
        Camera cameraRig;
        int users;

        void Awake()
        {
            sprite = GetComponent<SpriteRenderer>();
            cameraRig = GetComponentInParent<Camera>();
        }

        internal static ShopBackgroundBlur Show(Camera camera)
        {
            var blur = camera ? camera.GetComponentInChildren<ShopBackgroundBlur>() : null;
            if (!blur || !blur.sprite.sharedMaterial.shader.isSupported) return null;
            blur.users++;
            blur.Fit();
            blur.sprite.enabled = true;
            return blur;
        }

        internal void Hide()
        {
            users = Mathf.Max(0, users - 1);
            sprite.enabled = users > 0;
        }

        void LateUpdate()
        {
            if (users > 0) Fit();
        }

        void Fit()
        {
            float height = 2f * cameraRig.orthographicSize;
            transform.localScale = new Vector3(height * cameraRig.aspect, height, 1f);
            transform.localPosition = Vector3.forward * (cameraRig.nearClipPlane + .1f);
        }
    }
}
