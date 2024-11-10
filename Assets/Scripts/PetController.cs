using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class PetController : MonoBehaviour
{
    public PetStats PetStats = new PetStats();

    private Animator animator;

    private void Awake()
    {
        PetStats.Load();
        PetStats.onStatChanged.AddListener(_ => PetStats.Save());
    }

    private void Start()
    {
        this.animator = this.GetComponent<Animator>();

        StartCoroutine(PlayRandomHiAnimation());

        //TODO delete this
        // var itemLoader = new InventoryItemManager<ConsumableItem>();
        // var items = itemLoader.Load($"{Application.streamingAssetsPath}/Consumables.json");
        // Debug.Log(items.Count);
        // Debug.Log(items["whiskey"].Icon);
    }

    private void OnDisable()
    {
        PetStats.Save();
    }

    private IEnumerator PlayRandomHiAnimation()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(0f, 180f));

            animator.SetTrigger("HiAnimation");
        }
    }
}