using Meta.WitAi;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class EnemyAttack : MonoBehaviour
{
    public float life = 100;
    public float AttackRange = 2.2f;
    public float DetectRange = 8.0f;
    public float distPlayer;
    public float distObjective;
    public int sens = 1;
    
    bool walk = false;
    bool attack = false;
    
    NavMeshAgent agent;
    Animator a;
    Slider S;

    public GameObject MySaber;

    public GameObject[] Objective;
    public GameObject[] waypoints;
    public RectTransform healthbar;

    public int currentWaypoint;
    private int currentObjective;

    private float pathUpdateTimer = 0f;
    private const float PATH_UPDATE_INTERVAL = 0.2f;

    // Start is called before the first frame update
    void Start()
    {
        S = healthbar.GetComponent<Slider>();
        agent = GetComponent<NavMeshAgent>();
        a = GetComponent<Animator>();

    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, AttackRange);
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, DetectRange);
    }

    // Update is called once per frame
    void Update()
    {
        pathUpdateTimer += Time.deltaTime;
        bool updatePath = pathUpdateTimer >= PATH_UPDATE_INTERVAL;
        if (updatePath) pathUpdateTimer = 0f;


        distPlayer = Vector3.Distance(Player.instance.transform.position, transform.position);
        distObjective = Vector3.Distance(Objective[currentObjective].transform.position, transform.position);

        if (distPlayer <= DetectRange && (Computers.instance.status == 0 || distObjective >= AttackRange))
        {
            RotateTo(Player.instance.transform.position);

            if (distPlayer <= AttackRange)
            {
                if (updatePath) agent.SetDestination(transform.position);

                SetAnim(false, true, "Attack");
            }
            else
            {
                if(updatePath) agent.SetDestination(Player.instance.transform.position);

                SetAnim(true, false, null);
            }
        }
        else
        {
            if (Computers.instance.status == 0)
            {
                GoWaypoints(updatePath);
            }
            else
            {
                if(distPlayer <= AttackRange) 
                {
                    RotateTo(Player.instance.transform.position);
                    SetAnim(false, true, "Attack");
                }
                else 
                {
                    RotateTo(Objective[currentObjective].transform.position);
                }

                GoObjective(updatePath);    
            }
            
        }
    }

    void RotateTo(Vector3 target)
    {
        Vector3 direction = (target - transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);
    }

    void GoWaypoints(bool updatePath)
    {
        if (updatePath) agent.SetDestination(waypoints[currentWaypoint].transform.position);
        SetAnim(true, false, "Walk");

        RotateTo(waypoints[currentWaypoint].transform.position);

        float dist = Vector3.Distance(waypoints[currentWaypoint].transform.position, transform.position);

        if (dist < 1)
        {
            currentWaypoint += sens;
            if (currentWaypoint >= waypoints.Length - 1 || currentWaypoint <= 0) sens *= -1;
        }
    }

    void GoObjective(bool updatePath)
    {
        currentWaypoint = 0;
        currentObjective = Computers.instance.status - 1;

        float dist = Vector3.Distance(Objective[currentObjective].transform.position, transform.position);

        if (dist < 0.5f)
        {
            Computers.instance.timeProtection += Time.deltaTime;
            if (updatePath) agent.SetDestination(transform.position);

            SetAnim(false, false, "Idle");
        }
        else
        {
            if (updatePath) agent.SetDestination(Objective[currentObjective].transform.position);

            SetAnim(true, false, "Walk");
        }
    }

    void SetAnim(bool shouldWalk, bool shouldAttack, string animation)
    {
        if (walk == shouldWalk && attack == shouldAttack) return;
        walk = shouldWalk;
        attack = shouldAttack;
        a.SetBool("Walk", walk);
        a.SetBool("Attack", attack);
        if (animation != null) a.Play(animation);
    }

    private void OnTriggerEnter(Collider hit)
    {
        if (hit.gameObject.CompareTag("Saber") && hit.gameObject != MySaber)
        {
            life -= Player.instance.dmg;
            S.value = life;
            if (life <= 0)
            {
                EventAttack.instance.EnemiesCount -= 1;
                Destroy(gameObject); 
            }
        }
    }
}
