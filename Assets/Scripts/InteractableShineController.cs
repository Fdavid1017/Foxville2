using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

namespace MainGame
{
    public class InteractableShineController : MonoBehaviour
    {
        public Transform startingPoint;
        public Transform endPoint;
        public float animationTime = 0.5f;
        public Vector2 randomDelayRange = new Vector2(1f, 3f);
        public LeanTweenType ease = LeanTweenType.easeOutCubic;

        private Coroutine shineCoroutine;

        void OnEnable()
        {
            transform.position = startingPoint.position;

            if (shineCoroutine != null)
            {
                StopCoroutine(shineCoroutine);
            }

            shineCoroutine = StartCoroutine(Shine());
        }


        private IEnumerator Shine()
        {
            while (true)
            {
                float waitMin = randomDelayRange.x + animationTime;
                float waitMax = randomDelayRange.y + animationTime;
                yield return new WaitForSeconds(Random.Range(waitMin, waitMax));

                LeanTween.move(gameObject, endPoint, animationTime)
                    .setEase(ease)
                    .setOnComplete(() => { transform.position = startingPoint.position; });
            }
        }
    }
}