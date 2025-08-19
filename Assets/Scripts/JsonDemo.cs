using System;
using System.IO;
using UnityEngine;

public class JsonDemo : MonoBehaviour
{
    [SerializeField] Player player;
    public string playerJson;
    
    [ContextMenu("SaveToJson")]
    void ToJson()
    {
        playerJson = JsonUtility.ToJson(player);
        PlayerPrefs.SetString("PlayerJson", playerJson);
        PlayerPrefs.Save();
    }

    [ContextMenu("LoadFromJson")]
    void FromJson()
    {
        playerJson = PlayerPrefs.GetString("PlayerJson");
        player = JsonUtility.FromJson<Player>(playerJson);
    }

    [ContextMenu("SaveToJsonFile")]
    void JsonToFile()
    {
        playerJson = JsonUtility.ToJson(player);
        string path = Path.Combine(Application.streamingAssetsPath, "PlayerData.json");
        File.WriteAllText(path, playerJson);
    }

    [ContextMenu("ReadDataFromJsonFile")]
    void ReadFromJson()
    {
        string path = Path.Combine(Application.streamingAssetsPath, "PlayerData.json");
        if (File.Exists(path))
        {
            playerJson = File.ReadAllText(path);
            player = JsonUtility.FromJson<Player>(playerJson);
            player.PrintAllInfo();
        }
    }
}

[Serializable]
public class Player
{
    [SerializeField] string characterName = "Joe";
    [SerializeField] float healthPoint = 100;
    [SerializeField] float manaPoint = 50;

    public void PrintAllInfo()
    {
        Debug.Log(characterName);
        Debug.Log(healthPoint);
        Debug.Log(manaPoint);
    }
}
