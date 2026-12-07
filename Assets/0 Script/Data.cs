using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Data : MonoBehaviour
{
    public static Data instance;
    public int ScorePlayer;
    public int ScoreEnemy;
    public int RankPlayer;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        LoadData();
    }

    public void ResetScores()
    {
        ScorePlayer = 0;
        ScoreEnemy = 0;
    }

    public void LoadData()
    {
        RankPlayer = PlayerPrefs.GetInt("RankPlayer", 0);
    }

    public void SaveData()
    {
        PlayerPrefs.SetInt("RankPlayer", RankPlayer);
        PlayerPrefs.Save();
    }

}
