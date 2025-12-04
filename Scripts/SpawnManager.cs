using UnityEngine;
using System.Collections;
using System.Collections.Generic;


public class SpawnManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject[] itemPrefab;
    public GameObject enemyPrefab;
    public float minTime = 1f;
    public float maxTime = 2f;
    public float enemySpawnTime = 3f;


    void Start()
    {
        StartCoroutine(SpawnCoRutine(0));
        StartCoroutine(SpawnEnemyCoRutine(enemySpawnTime));
    }

    IEnumerator SpawnCoRutine(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        if (itemPrefab != null && itemPrefab.Length > 0)
        {
            Instantiate(itemPrefab[Random.Range(0, itemPrefab.Length)],
            transform.position,Quaternion.identity);
        }
        StartCoroutine(SpawnCoRutine(Random.Range(minTime, maxTime)));

    }
    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator SpawnEnemyCoRutine(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        if (enemyPrefab != null)
        {
            Instantiate(enemyPrefab, transform.position, Quaternion.identity);
        }
        StartCoroutine(SpawnEnemyCoRutine(enemySpawnTime));
    }
}