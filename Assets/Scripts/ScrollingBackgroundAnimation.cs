using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class ScrollingBackgroundAnimation : MonoBehaviour
{
    public float speedMultiplier = 1f;
    public bool horizontal;
    MeshRenderer meshRenderer;

    void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
    }

    void Update()
    {
        if (horizontal)
            meshRenderer.material.mainTextureOffset += Vector2.right * (speedMultiplier * Time.deltaTime);
        else
            meshRenderer.material.mainTextureOffset += Vector2.up * (speedMultiplier * Time.deltaTime);
    }
}