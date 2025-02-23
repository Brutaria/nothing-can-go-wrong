using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public float xpRatio=1;
    public GameObject CoinPrefab;
    
    private EnemyGen _enemyGen;
    public float slope;
    public float waveTime;
    public float expGrowth;
    private float start;

    private WordGen _wordGen;

    void Start()
    {
        _wordGen = GameObject.Find("WordGeneration").GetComponent<WordGen>();
        _wordGen.seed = Mathf.FloorToInt(Random.Range(0, 1001));
        _enemyGen = GameObject.Find("EnemySpawner").GetComponent<EnemyGen>();
        start = Time.time;
    }
    void Update()
    {
        xpRatio-=xpRatio*slope*Time.deltaTime;
        float frq = Mathf.Max(Mathf.Pow(expGrowth, Time.time - start) * Mathf.Sin(Mathf.PI * (Time.time - start) / waveTime), 0);
        _enemyGen.spawnTime = 1 / frq;
    }
}
