using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;


public class InteractableShineController : MonoBehaviour
{
    public Transform startingPoint;
    public Transform endPoint;
    public float animationTime = 0.5f;
    public Vector2 randomDelayRange = new Vector2(1f, 3f);
    public LeanTweenType ease = LeanTweenType.easeOutCubic;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.position = startingPoint.position;
        StartCoroutine(Shine());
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