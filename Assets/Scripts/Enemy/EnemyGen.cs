using System.Collections;
using System.Collections.Generic;
using NothingCanGoWrong.Extensions;
using UnityEngine;

[System.Serializable]
public class EnemyDetails
{
    public GameObject prefab;
    public float spawnRate;
}
public class EnemyGen : MonoBehaviour
{
    // Start is called before the first frame update
    public CharacterController playerController;
    public float radius;
    private float lastSpawnTime;
    public float spawnTime;
    public EnemyDetails[] enemies;
    public LayerMask obstacleLayer;

    
    void Start()
    {
        lastSpawnTime = Time.time;
        //Normalize
        float totalSpawnRate = 0;
        foreach (var enemy in enemies)
        {
            totalSpawnRate += enemy.spawnRate;
        }
        foreach (var enemy in enemies)
        {
            enemy.spawnRate /= totalSpawnRate;
            enemy.spawnRate *= 100;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time - lastSpawnTime > spawnTime)
        {
            lastSpawnTime = Time.time;
            float rand = Random.Range(0, 100);
            foreach (var enemy in enemies)
            {
                if (rand > enemy.spawnRate)
                {
                    rand -= enemy.spawnRate;
                }
                //Spawn the enemy
                else
                {
                    Vector2 dir;
                    do
                    {
                        float angle = Random.Range(0f, Mathf.PI * 2);
                        dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
                    } while (Physics.OverlapSphere(playerController.transform.position.ToVector2()+dir, 1,obstacleLayer).Length > 0);
                    Instantiate(enemy.prefab, playerController.transform.position.ToVector2() + dir, Quaternion.identity);
                    break;
                }
            }
        }
    }
}
