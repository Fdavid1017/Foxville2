using System;
using UnityEngine;

namespace FoxRunner
{
    public class Spawner : MonoBehaviour
    {
        public Transform obstaclesParent;
        public GameObject[] spawnableObjects;
        public float minSpawnInterval = 1f;
        public float maxSpawnInterval = 2f;

        void OnEnable()
        {
            Invoke(nameof(Spawn), UnityEngine.Random.Range(minSpawnInterval, maxSpawnInterval));
        }

        void OnDisable()
        {
            CancelInvoke();
        }

        private void Spawn()
        {
            var obstacle =
                Instantiate(spawnableObjects[UnityEngine.Random.Range(0, spawnableObjects.Length)], obstaclesParent,
                    true);
            obstacle.transform.position += transform.position;
            Invoke(nameof(Spawn), UnityEngine.Random.Range(minSpawnInterval, maxSpawnInterval));
        }
    }
}