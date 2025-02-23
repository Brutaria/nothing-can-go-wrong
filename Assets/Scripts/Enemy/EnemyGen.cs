using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[System.Serializable]
public class EnemyDetails
{
    public GameObject prefab;
    public float spawnRate;
}
[System.Serializable]
public class MobBiomes
{
    public string biomeName;
    public EnemyDetails[] enemies;
    public float totalSpawnRate;
}

public class EnemyGen : MonoBehaviour
{
    // Start is called before the first frame update
    private Rigidbody2D playerRb;
    public float radius;
    private float lastSpawnTime;
    public float spawnTime;
    public LayerMask obstacleLayer;

    /// Biome Spawn elements
    public MobBiomes[] EnemyBiomes;
    public Tilemap tilemaps;
    public Transform playerPosition;
    public TileBase tile;
    public int k;
    
    void Start()
    {
        playerRb = GameObject.FindGameObjectWithTag("Player").GetComponent<Rigidbody2D>();
        tilemaps = GameObject.Find("Tilemap").GetComponent<Tilemap>();
        playerPosition = GameObject.Find("player").GetComponent<Transform>();

        lastSpawnTime = Time.time;
        //Normalize spawn for every biome
        for(int i=0;i<EnemyBiomes.Length;i++){
            EnemyBiomes[i].totalSpawnRate=0;
        }
        for(int i=0;i<EnemyBiomes.Length;i++){
            foreach (var enemy in EnemyBiomes[i].enemies)
            {
                EnemyBiomes[i].totalSpawnRate += enemy.spawnRate;
            }
            foreach (var enemy in EnemyBiomes[i].enemies)
            {
                enemy.spawnRate /= EnemyBiomes[i].totalSpawnRate;
                enemy.spawnRate *= 100;
            }
        }
    }

    void Update()
    {
        if (Time.time - lastSpawnTime > spawnTime)
        {
            lastSpawnTime = Time.time;
            float rand = Random.Range(0, 100);

            ///CHOOSING BIOME TYPE TO SPAWN FROM
            k=BiomeType();
            if (k == -1)
            {
                return;
            }
            foreach (var enemy in EnemyBiomes[k].enemies)
            {
                if (rand > enemy.spawnRate)
                {
                    rand -= enemy.spawnRate;
                }
                else
                {
                    //Spawn the enemy
                    Vector2 dir;
                    do
                    {
                        float angle = Random.Range(0f, Mathf.PI * 2);
                        dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
                    } while (Physics2D.OverlapCircle(playerRb.position+dir, 2,obstacleLayer));
                    Instantiate(enemy.prefab, playerRb.position + dir, Quaternion.identity).transform.parent = gameObject.transform;
                    break;
                }
            }
        }
    }

    public int BiomeType()
    {
        Vector3 PlayerV3 = playerRb.transform.position;
	    Vector3Int PlayerV3Int = Vector3Int.FloorToInt(PlayerV3);
	    tile = tilemaps.GetTile(PlayerV3Int);
        if(tile.name=="Tile0"){//SWAMP
            return 0;
        }
        if(tile.name=="Tile1"){//SWAMP
            return 0;
        }
        else if(tile.name=="Tile2"){//DESSERT
            return 1;
        }
        else if(tile.name=="Tile3" || tile.name=="Tile4"){//PLAINS
            return 2;
        }
        else if(tile.name=="Tile5" || tile.name=="Tile6"){//GRAVEYARD
            return 3;
        }
        return -1;
    }
}
