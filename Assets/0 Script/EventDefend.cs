using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EventDefend : MonoBehaviour
{
    public static EventDefend instance;
    public int TotalScore;
    public int RankPoints;

    AudioSource sound;
    private bool roundEnded = false;

    public int EnemiesCount = 5;
    public float timeValue = 300;
    public TMP_Text scorUI;

    public TMP_Text timerUI;
    public Color colorPlayer = Color.green;
    public Color colorEnemy = Color.red;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        sound = GetComponent<AudioSource>();

        if (Data.instance == null)
        {
            Debug.LogError("Data.instance este null!", this);
            return;
        }

        TotalScore = Data.instance.ScorePlayer + Data.instance.ScoreEnemy;

        string hexJucator = ColorUtility.ToHtmlStringRGB(colorPlayer);
        string hexInamic = ColorUtility.ToHtmlStringRGB(colorEnemy);

        scorUI.text = string.Format(
            "<color=#{0}>{1:0}</color> - <color=#{2}>{3:0}</color>",
            hexJucator, Data.instance.ScorePlayer,
            hexInamic, Data.instance.ScoreEnemy
        );
    }

    void Update()
    {
        if (roundEnded) return;
        if (Player.instance == null || Computers.instance == null || Data.instance == null)
            return;

        CalculateTimer();

        bool playerLost = Computers.instance.timeHack >= Computers.instance.timeActivate
                       || Player.instance.health <= 0
                       || Player.instance.transform.position.y <= -200;

        bool playerWon = timeValue <= 0
                       || (EnemiesCount <= 0 && Computers.instance.status == 0)
                       || Computers.instance.timeProtection >= Computers.instance.timeDezactivate;


        if (playerLost)
        {
            Data.instance.ScoreEnemy += 1;
            RecalculateScore();
            EndRound();
        }
        else if (playerWon)
        {
            Data.instance.ScorePlayer += 1;
            RecalculateScore();
            EndRound();
        }
    }

    void CalculateTimer()
    {
        if (timeValue > 0)
        {
            timeValue -= Time.deltaTime;
        }
        else
        {
            timeValue = 0;
        }

        float minute = Mathf.FloorToInt(timeValue / 60);
        float secunde = Mathf.FloorToInt(timeValue % 60);

        timerUI.text = string.Format("{0:00}:{1:00}", minute, secunde);
    }

    void RecalculateScore()
    {
        TotalScore = Data.instance.ScorePlayer + Data.instance.ScoreEnemy;
    }

    void EndRound()
    {
        roundEnded = true;
        NextRound();
    }

    void NextRound()
    {
        if (TotalScore < 5)
        {
            SceneManager.LoadScene(1);
        }
        else if (TotalScore < 10 && Data.instance.ScorePlayer < 6 && Data.instance.ScoreEnemy < 6)
        {
            SceneManager.LoadScene(2);
        }
        else
        {
            Data.instance.RankPlayer += (Data.instance.ScorePlayer - Data.instance.ScoreEnemy) * 100;
            if (Data.instance.RankPlayer < 0) Data.instance.RankPlayer = 0;
            Data.instance.SaveData();
            SceneManager.LoadScene(0);
        }
    }
}
