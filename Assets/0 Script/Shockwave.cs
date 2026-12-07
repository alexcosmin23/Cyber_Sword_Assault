using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shockwave : MonoBehaviour
{
    public GameObject Owner;

    float ShockwaveForce = 5f;
    AudioSource ClashSound;

    // Start is called before the first frame update
    void Start()
    {
        ClashSound = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider hit)
    {

        if (hit.gameObject.CompareTag("Saber") || hit.gameObject.CompareTag("Wall"))
        {
            ClashSound.Play();
            Vector3 contactPoint = hit.ClosestPoint(transform.position);
            ApplyShockwave(Owner, contactPoint);
        }
    }

    void ApplyShockwave(GameObject target, Vector3 contactPoint)
    {
        if (target == null) return;

        Vector3 pushDirection = (target.transform.position - contactPoint).normalized;
        pushDirection.y = 0.3f;

        StartCoroutine(Knockback(target.transform, pushDirection));
    }

    System.Collections.IEnumerator Knockback(Transform target, Vector3 direction)
    {
        float elapsed = 0f;
        float duration = 1.0f;

        while (elapsed < duration)
        {
            float force = ShockwaveForce * (1f - elapsed / duration);
            Vector3 movement = direction * force * Time.deltaTime;

            Collider[] hits = Physics.OverlapSphere(target.position + movement, 0.3f);
            bool wallHit = false;
            foreach (Collider c in hits)
            {
                if (c.CompareTag("Wall"))
                {
                    wallHit = true;
                    break;
                }
            }
            if (wallHit) yield break;

            target.position += movement;
            elapsed += Time.deltaTime;
            yield return null;
        }
    }
}