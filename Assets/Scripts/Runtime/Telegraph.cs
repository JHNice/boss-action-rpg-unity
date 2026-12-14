using UnityEngine;
using System.Collections;
public class Telegraph : MonoBehaviour
{
    [SerializeField, Min(0.1f)] float warningTime = 1.5f;
    [SerializeField] LayerMask targetLayer;
    [SerializeField, Min(0.1f)] float radius = 1.5f;
    [SerializeField, Min(1)] int damage = 20;
    private void Start()
    {
        StartCoroutine(WarnAndExplode());
    }

    IEnumerator WarnAndExplode()
    {
        Debug.Log($"예고 시작 :  { Time.time }");
        yield return new WaitForSeconds( warningTime );
        Debug.Log($"폭발 시작 :  { Time.time }");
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
