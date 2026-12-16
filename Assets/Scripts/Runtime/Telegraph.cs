using UnityEngine;
using System.Collections;
public class Telegraph : MonoBehaviour
{
    [SerializeField, Min(0.1f)] float warningTime = 1.5f;
    [SerializeField] LayerMask targetLayer;
    [SerializeField, Min(0.1f)] float radius = 1.5f;
    [SerializeField, Min(1)] int damage = 20;
    [SerializeField] Transform fill;
    private void Start()
    {
        StartCoroutine(WarnAndExplode());
    }

    IEnumerator WarnAndExplode()
    {
        float elapsed = 0f;
        while (elapsed < warningTime)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / warningTime);
            fill.localScale = new Vector3(t, 1f, t);
            yield return null;
        }
        Explode();
        Destroy(gameObject);
    }

    void Explode()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, radius, targetLayer);
        
        foreach (Collider hit in hits)
        {
            if(hit.TryGetComponent(out Health health))
            {
                health.TakeDamage(damage);
            }
        }
    }
}
