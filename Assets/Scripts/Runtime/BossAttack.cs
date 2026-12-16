using System.Collections;
using UnityEngine;

public class BossAttack : MonoBehaviour
{
    [SerializeField] GameObject telegraphPrefab;
    [SerializeField] Transform player;
    [SerializeField, Min(0.1f)] float spawnInterval = 3f;
    
    Coroutine attackRoutine;

    private void Start()
    {
        attackRoutine = StartCoroutine(AttackLoop());
    }
    public void StopAttack()
    {
        if(attackRoutine != null)
        {
            StopCoroutine(attackRoutine);
            attackRoutine = null;
        }
    }

    void SpawnTelegraph()
    {
        Vector3 spawnPos = player.position;
        spawnPos.y = 0.02f;
        Instantiate(telegraphPrefab, spawnPos, Quaternion.identity);
    }

    IEnumerator AttackLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);
            SpawnTelegraph();
        }
    }
}