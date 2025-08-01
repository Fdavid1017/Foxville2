using System;
using UnityEngine;

namespace MainGame
{
    public class FoxEyeController : MonoBehaviour
    {
        public Transform reference;
        public float factor = 0.25f;
        public float limit = 0.025f;

        Vector3 distance;
        Camera mainCamera;

        Vector3 center => reference.position + distance;

        void Start()
        {
            distance = transform.position - reference.position;
            mainCamera = Camera.main;
        }

        void Update()
        {
            var mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            mousePosition.z = 0.0f;
            var dir = (mousePosition - reference.position) * factor;
            dir = Vector3.ClampMagnitude(dir, limit);
            transform.position = center + dir;
        }

        void OnMouseUpAsButton()
        {
            throw new NotImplementedException();
        }
    }
}