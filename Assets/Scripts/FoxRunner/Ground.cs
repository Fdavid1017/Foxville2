using System;
using UnityEngine;

namespace FoxRunner
{
    public class Ground : MonoBehaviour
    {
        public float speedMultiplier = 1f;

        private MeshRenderer _meshRenderer;
        private float _width = 10f;

        void Awake()
        {
            _meshRenderer = GetComponent<MeshRenderer>();
            _width = transform.localScale.x;
        }

        void Update()
        {
            float speed = GameManager.Instance.GameSpeed / _width;
            _meshRenderer.material.mainTextureOffset += Vector2.right * (speed * speedMultiplier * Time.deltaTime);
        }
    }
}