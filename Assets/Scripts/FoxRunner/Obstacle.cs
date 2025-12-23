using System;
using UnityEngine;

namespace FoxRunner
{
    public class Obstacle : MonoBehaviour
    {
        float _leftEdge;

        void Start()
        {
            _leftEdge = Camera.main!.ScreenToWorldPoint(Vector3.zero).x - 2f;
        }

        void Update()
        {
            transform.position += Vector3.left * (GameManager.Instance.GameSpeed * Time.deltaTime);

            if (transform.position.x < _leftEdge)
                Destroy(gameObject);
        }
    }
}