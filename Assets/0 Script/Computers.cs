using UnityEngine;

public class Computers : MonoBehaviour
{
    public static Computers instance;
    public int status = 0;
    public float timeHack = 0;
    public float timeProtection = 0;
    public float timeActivate = 60;
    public float timeDezactivate = 15;

    private void Awake()
    {
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (status != 0)
        {
            timeHack = Mathf.Min(timeHack + Time.deltaTime, timeActivate);
            timeProtection = Mathf.Min(timeProtection, timeDezactivate);
        }
    }

}
