using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public static Player instance;
    public float health = 100;
    public int dmg = 20;
    public int rez = 10;

    public Slider healthbar;
    public GameObject MySaber;

    AudioSource HurtSound;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        if (healthbar == null)
        {
            Debug.LogError("Healthbar (Slider) nu e asignat în Inspector!", this);
            return;
        }

        HurtSound = GetComponent<AudioSource>();
        healthbar.maxValue = health;
        healthbar.value = health;
    }

    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider hit)
    {
        if (hit.gameObject.CompareTag("Saber") && hit.gameObject != MySaber)
        {
            HurtSound.Play();
            health -= rez;
            healthbar.value = health;
        }
    }
}