using UnityEngine;

public class NewSaveManagerTest : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var configManager = new SaveController<StatsConfig>($"{Application.streamingAssetsPath}/StatsConfig.cfg");
        StatsConfig config = ConfigManager.LoadConfig<StatsConfig>();
    }

    // Update is called once per frame
    void Update()
    {
    }
}