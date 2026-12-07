using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Hack : MonoBehaviour
{
    public GameObject virus;
    public GameObject protection;
    public int ID = 0;
       
    public int hack = 0;
    public TMP_Text hackUI;

    public RectTransform virusBar;
    public RectTransform ProtectionBar;
    Slider V;
    Slider P;
    int Warning = 0;
    int lastHack = -1;

    public AudioSource PressSound;
    public AudioSource InfectedSound;

    void Start()
    {
        V = virusBar.GetComponent<Slider>();
        V.value = 0;

        P = ProtectionBar.GetComponent<Slider>();
        P.value = 0;
    }

    void Update()
    {
        if (Computers.instance.status == 0)
        {
            if(hack != lastHack)
            {
                lastHack = hack;

                if (hack < 5)
                {
                    hackUI.text = string.Format("{0}/5", hack);
                }
                else
                {
                    hackUI.text = "Granted";
                    virus.SetActive(true);
                    protection.SetActive(true);
                    Computers.instance.status = ID;
                    InfectedSound.Play();
                }
            }

        }
        else if(Computers.instance.status == ID)
        {

            V.value = Computers.instance.timeHack / Computers.instance.timeActivate * 100;
            P.value = Computers.instance.timeProtection / Computers.instance.timeDezactivate * 100;
        }
        else
        {
            if(Warning == 0) 
            {
                hackUI.text = "Another computer hacked!";
                Warning = 1;
            }       
        }
  
    }

    private void OnTriggerEnter(Collider other)
    {
        hack++;
        PressSound.Play();
    }
}
