using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Co a jak se má spawnovat")]
    public GameObject enemyPrefab; 
    public float spawnInterval = 5f;
    [Header("Obal pro všechny spawn pointy")]
    public Transform spawnPointsParent; 
    private List<Transform> spawnPoints = new List<Transform>(); 
    private Camera mainCam;

    void Start()
    {
        mainCam = Camera.main;
        if (spawnPointsParent != null)
        {
            int childCount = spawnPointsParent.childCount;
            for (int i = 0; i < childCount; i++)
            {
                spawnPoints.Add(spawnPointsParent.GetChild(i));
            }
            if (spawnPoints.Count > 0) StartCoroutine(SpawnRoutine());
            else Debug.LogWarning("Obal pro spawn pointy je prázdný!");
        }
    }
    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);
            SpawnEnemiesIfVisible();
        }
    }
    void SpawnEnemiesIfVisible()
    {
        if (enemyPrefab == null || spawnPoints.Count == 0) return;
        List<Transform> visiblePoints = new List<Transform>();
        foreach (Transform point in spawnPoints)
        {
            Vector3 viewportPos = mainCam.WorldToViewportPoint(point.position);
            if (viewportPos.x > 0 && viewportPos.x < 1 && viewportPos.y > 0 && viewportPos.y < 1 && viewportPos.z > 0) visiblePoints.Add(point);
        }
        if (visiblePoints.Count > 0)
        {
            Transform selectedPoint = visiblePoints[Random.Range(0, visiblePoints.Count)];
            int enemiesToSpawn = Random.Range(1, 4); 
            for (int i = 0; i < enemiesToSpawn; i++)
            {
                Vector3 randomOffset = new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(-0.5f, 0.5f), 0);
                Instantiate(enemyPrefab, selectedPoint.position + randomOffset, Quaternion.identity);
            }
        }
    }
}