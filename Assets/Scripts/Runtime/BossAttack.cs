using System.Collections;
using UnityEngine;

public class BossAttack : MonoBehaviour
{
    [SerializeField] GameObject telegraphPrefab;
    [SerializeField] Transform player;
    [SerializeField, Min(0.1f)] float spawnInterval = 3f;
    [SerializeField] GameObject bigCirclePrefab;
    
    Coroutine attackRoutine;

    enum BossState
    {
        FootTelegraph,
        BigCircle
    }
    BossState state = BossState.FootTelegraph;
    int footCount;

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

    void SpawnBigCircle()
    {
        Vector3 spawnPos = gameObject.transform.position;
        spawnPos.y = 0.02f;
        Instantiate(bigCirclePrefab, spawnPos, Quaternion.identity);
    }

    IEnumerator AttackLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

            switch (state)
            {
                case BossState.FootTelegraph:
                    SpawnTelegraph();
                    footCount++;
                    if (footCount >= 2)
                    {
                        state = BossState.BigCircle;
                        footCount = 0;
                    }
                    break;
                case BossState.BigCircle:
                    SpawnBigCircle();
                    state = BossState.FootTelegraph;
                    break;
            }
        }
    }
}