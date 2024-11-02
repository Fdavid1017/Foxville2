using System;
using UnityEngine;

public class FoxEyeController : MonoBehaviour
{
    public Transform reference;
    public float factor = 0.25f;
    public float limit = 0.025f;

    private Vector3 center;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        center = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0.0f;
        Vector3 dir = (mousePosition - reference.position) * factor;
        dir = Vector3.ClampMagnitude(dir, limit);
        transform.position = reference.position + dir;
    }
}