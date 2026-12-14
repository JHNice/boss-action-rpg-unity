using System.Collections;
using UnityEngine;

public class BossAttack : MonoBehaviour
{
    [SerializeField] GameObject telegraphPrefab;
    [SerializeField] Transform player;
    [SerializeField, Min(0.1f)] float spawnInterval = 3f;

    private void Start()
    {
        StartCoroutine(AttackLoop());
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