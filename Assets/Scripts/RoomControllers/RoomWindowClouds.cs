using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public sealed class RoomWindowClouds : MonoBehaviour
{
    [SerializeField] private Shader cloudShader;
    [SerializeField] private Sprite windowMask;
    [SerializeField] private Texture2D cloud;
    [SerializeField] private Vector2 windowOffset;

    private Material cloudMaterial;

    private void Awake()
    {
        if (!cloudShader || !windowMask || !cloud) return;

        var background = GetComponent<SpriteRenderer>();
        cloudMaterial = new Material(cloudShader);
        cloudMaterial.SetTexture("_CloudTex", cloud);

        var overlay = new GameObject("Window Clouds");
        overlay.transform.SetParent(transform, false);
        overlay.transform.localPosition = windowOffset;

        var clouds = overlay.AddComponent<SpriteRenderer>();
        clouds.sprite = windowMask;
        clouds.sharedMaterial = cloudMaterial;
        clouds.sortingLayerID = background.sortingLayerID;
        clouds.sortingOrder = background.sortingOrder + 1;
    }

    private void OnDestroy()
    {
        if (cloudMaterial) Destroy(cloudMaterial);
    }
}
