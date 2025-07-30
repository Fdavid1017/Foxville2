using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New_Minigame", menuName = "Minigame")]
public class MiniGame : ScriptableObject
{
    public SceneField scene;
    public string gameName;
    public Sprite cover;
}
