using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Dependencies.Sqlite;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public float xpRatio=1;
    public float LuckRatio=0;
    public GameObject CoinPrefab;
    
    private EnemyGen _enemyGen;
    public float slope;
    public float waveTime;
    public float expGrowth;
    void Start()
    {
        _enemyGen = GameObject.Find("EnemySpawner").GetComponent<EnemyGen>();
    }
    void Update()
    {
        xpRatio-=xpRatio*slope*Time.deltaTime;
        float frq = Mathf.Max(Mathf.Pow(expGrowth, Time.time) * Mathf.Sin(Mathf.PI * Time.time / waveTime), 0) +
                    Time.time * slope;
        _enemyGen.spawnTime = 1 / frq;
    }
}
