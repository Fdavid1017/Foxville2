using System;
using UnityEngine;

public class FoxEyeController : MonoBehaviour
{
    public float speed = 5f;
    public float maxDistance = 1f;

    private Camera mainCamera;
    private Vector3 originalLocalPos = Vector3.zero;

    private Vector3 origin
    {
        get { return originalLocalPos - transform.parent.localPosition; }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainCamera = Camera.main;
        originalLocalPos = transform.localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        /* Get the mouse position in world space rather than screen space. */
        var mouseWorldCoord = mainCamera.ScreenPointToRay(Input.mousePosition).origin;

        /* Get a vector pointing from initialPosition to the target. Vector shouldn't be longer than maxDistance. */
        var originToMouse = mouseWorldCoord - origin;
        originToMouse = Vector3.ClampMagnitude(originToMouse, maxDistance);

        /* Linearly interpolate from current position to mouse's position. */
        transform.position = Vector3.Lerp(transform.position, origin + originToMouse, speed * Time.deltaTime);
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawSphere(origin, .1f);
    }
}