using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RankDisplay : MonoBehaviour
{
    public static RankDisplay instance;
    public TMP_Text rankUI;

    private void Awake()
    {
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        rankUI.text = Data.instance.RankPlayer.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
