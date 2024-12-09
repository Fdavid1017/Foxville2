using UnityEngine;

public class NewSaveManagerTest : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var configManager =
            new SaveController<StatsConfig>($"{Application.streamingAssetsPath}/StatsConfig.cfg", false);
        StatsConfig config = ConfigManager.LoadConfig<StatsConfig>();

        var saveManager = new SaveController<SaveData<PetStatsBase.PetStatsSaveWrapper>>(PetStats.GetSaveLocation());
        var loaded = saveManager.Load(out SaveData<PetStatsBase.PetStatsSaveWrapper> stats);

        stats.data._mood = 1;
        saveManager.Save(stats);

        var invManager =
            new InventoryItemManager<ConsumableItem>($"{Application.streamingAssetsPath}/Consumables.json");
        var items = invManager.Items;
    }

    // Update is called once per frame
    void Update()
    {
    }
}