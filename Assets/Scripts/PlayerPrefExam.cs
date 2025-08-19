using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerPrefExam : MonoBehaviour
{
    [SerializeField] string playerName = "kTNghi";
    [SerializeField] int score = 10;

    [ContextMenu("Save")]
    void saveScore()
    {
        PlayerPrefs.SetString("PlayerName", playerName);
        PlayerPrefs.SetInt("PlayerScore", score);
        PlayerPrefs.Save();
        Debug.Log("saved");
    }

    [ContextMenu("Load")]
    void LoadScore()
    {
        score = PlayerPrefs.GetInt("PlayerScore", 0);
        playerName = PlayerPrefs.GetString("PlayerName","Nghi");
        Debug.Log("loaded");
    }

    [ContextMenu("DeleteAll")]
    void DeleteScore()
    {
        PlayerPrefs.DeleteAll();
    }
}
