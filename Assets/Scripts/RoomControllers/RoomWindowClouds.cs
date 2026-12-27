using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public sealed class RoomWindowClouds : MonoBehaviour
{
    [SerializeField] private Shader cloudShader;
    [SerializeField] private Vector4 windowRegion;

    private Material cloudMaterial;
    private GameObject overlay;

    private void Awake()
    {
        SpriteRenderer background = GetComponent<SpriteRenderer>();
        if (cloudShader == null || background.sprite == null)
            return;

        cloudMaterial = new Material(cloudShader);
        cloudMaterial.SetVector("_Window", windowRegion);
        Vector3 spriteSize = background.sprite.bounds.size;
        cloudMaterial.SetVector("_SpriteSize", new Vector4(spriteSize.x, spriteSize.y, 0f, 0f));

        overlay = new GameObject("Window Clouds");
        overlay.transform.SetParent(transform, false);

        SpriteRenderer clouds = overlay.AddComponent<SpriteRenderer>();
        clouds.sprite = background.sprite;
        clouds.sharedMaterial = cloudMaterial;
        clouds.sortingLayerID = background.sortingLayerID;
        clouds.sortingOrder = background.sortingOrder + 1;
    }

    private void OnDestroy()
    {
        if (overlay != null)
            Destroy(overlay);
        if (cloudMaterial != null)
            Destroy(cloudMaterial);
    }
}
