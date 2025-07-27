using AYellowpaper.SerializedCollections.Editor.Data;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class ScrollingBackgroundAnimation : MonoBehaviour
{
    private MeshRenderer meshRenderer;

    public float speedMultiplier = 1f;
    public bool horizontal = false;

    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
    }

    private void Update()
    {
        if (horizontal)
            meshRenderer.material.mainTextureOffset += Vector2.right * speedMultiplier * Time.deltaTime;
        else
            meshRenderer.material.mainTextureOffset += Vector2.up * speedMultiplier * Time.deltaTime;
    }
}
