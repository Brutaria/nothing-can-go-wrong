using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[System.Serializable]
public class BiomeSettings
{
    public string biomeName;
    [Tooltip("Noise value minimum for a tree to spawn in this biome")]
    public float minTreeHeight;
    [Tooltip("Noise value maximum for a tree to spawn in this biome")]
    public float maxTreeHeight;
    [Tooltip("Poisson radius for tree spacing in this biome")]
    public float poissonRadius;
    [Tooltip("Array of possible tree prefabs to choose from")]
    public GameObject[] treePrefabs;
}

public class TreeSpawnData
{
    public Vector2 position;
    public BiomeSettings biome;
    public TreeSpawnData(Vector2 pos, BiomeSettings biome)
    {
        this.position = pos;
        this.biome = biome;
    }
}

public class WordGen : MonoBehaviour
{
    public GameObject shopkeeperPrefab; 
    public float shopkeeperSpacing = 300f;
    public float minSeparation = 2f; 
    private Dictionary<Vector2Int, GameObject> activeShopkeepers = new Dictionary<Vector2Int, GameObject>();


    public int width = 256;
    public int height = 256;
    public int renderdist = 16;
    public int seed = 123;

    public int octaves = 4;
    public float persistance = 0.5f;
    public float lacunarity = 2f;

    public Tilemap _tilemap;
    public Tilemap _watertilemap;
    public Tile[] _tiles;
    public Transform _playerpos;


    public BiomeSettings[] biomes;

    public int chunkSize = 16;

    private GameObject _ObjectsParent;
    private Dictionary<Vector2Int, List<TreeSpawnData>> chunkTreePositions = new Dictionary<Vector2Int, List<TreeSpawnData>>();
    private Dictionary<Vector2Int, List<GameObject>> activeChunkTrees = new Dictionary<Vector2Int, List<GameObject>>();

    void Start()
    {
        _ObjectsParent = GameObject.Find("ObjectsParent");
        _playerpos = GameObject.Find("player").GetComponent<Transform>();
    }

    void FixedUpdate()
    {
        LoadChunksOctaves();
        ManageChunks();
        ManageShopkeepers();
    }

    void LoadChunksOctaves()
    {
        int posX = Mathf.RoundToInt(_playerpos.position.x);
        int posY = Mathf.RoundToInt(_playerpos.position.y);
        int remrange = renderdist + 3;

        float[,] noiseMap = new float[remrange * 2 + 1, remrange * 2 + 1];

        int addx = 0;
        int addy = 0;
        if (posX - remrange < 0) addx = Mathf.Abs(posX - remrange);
        else addx = -(posX - remrange);
        if (posY - remrange < 0) addy = Mathf.Abs(posY - remrange);
        else addy = -(posY - remrange);

        for (int x = posX - remrange; x < posX + remrange; x++)
        {
            for (int y = posY - remrange; y < posY + remrange; y++)
            {
                float amplitude = 1;
                float frequency = 1;
                float noiseHeight = 0;
                for (int i = 0; i < octaves; i++)
                {
                    float xCoord = (float)x / width * frequency + seed;
                    float yCoord = (float)y / height * frequency + seed;
                    float perlinSample = Mathf.PerlinNoise(xCoord, yCoord) * 2 - 1;

                    noiseHeight += perlinSample * amplitude;
                    amplitude *= persistance;
                    frequency *= lacunarity;
                }

                noiseMap[x + addx, y + addy] = Mathf.InverseLerp(-1f, 1f, noiseHeight);

                Vector3Int tilePosition = new Vector3Int(x, y, 0);
                Tile selectedTile = SampleToTile(noiseMap[x + addx, y + addy]);

                int dist = Mathf.Abs(x - posX) + Mathf.Abs(y - posY);
                if (dist <= renderdist){
                    ///PLACE WATER IN HITBOX TILEMAPS
                    if(selectedTile == _tiles[0])
                        _watertilemap.SetTile(tilePosition, selectedTile);
                    else
                        _tilemap.SetTile(tilePosition, selectedTile);
                }
                else{
                    _tilemap.SetTile(tilePosition, null);
                    _watertilemap.SetTile(tilePosition, null);
                }
            }
        }
    }

    void ManageChunks()
    {
        int playerChunkX = Mathf.FloorToInt(_playerpos.position.x / chunkSize);
        int playerChunkY = Mathf.FloorToInt(_playerpos.position.y / chunkSize);
        int renderDistanceInChunks = Mathf.CeilToInt(renderdist / (float)chunkSize);

        HashSet<Vector2Int> chunksToLoad = new HashSet<Vector2Int>();

        for (int x = -renderDistanceInChunks; x <= renderDistanceInChunks; x++)
        {
            for (int y = -renderDistanceInChunks; y <= renderDistanceInChunks; y++)
            {
                Vector2Int chunkCoord = new Vector2Int(playerChunkX + x, playerChunkY + y);
                chunksToLoad.Add(chunkCoord);
            }
        }

        List<Vector2Int> chunksToUnload = new List<Vector2Int>();
        foreach (var chunk in activeChunkTrees.Keys)
        {
            if (!chunksToLoad.Contains(chunk))
                chunksToUnload.Add(chunk);
        }

        foreach (var chunk in chunksToUnload)
        {
            foreach (GameObject tree in activeChunkTrees[chunk])
                Destroy(tree);
            activeChunkTrees.Remove(chunk);
        }

        foreach (var chunkCoord in chunksToLoad)
        {
            if (!activeChunkTrees.ContainsKey(chunkCoord))
            {
                if (!chunkTreePositions.ContainsKey(chunkCoord))
                    GenerateChunkTrees(chunkCoord.x, chunkCoord.y);

                List<GameObject> trees = new List<GameObject>();
                foreach (TreeSpawnData spawnData in chunkTreePositions[chunkCoord])
                {

                    GameObject[] possiblePrefabs = spawnData.biome.treePrefabs;
                    if (possiblePrefabs != null && possiblePrefabs.Length > 0)
                    {
                        int randomIndex = Random.Range(0, possiblePrefabs.Length);
                        GameObject tree = Instantiate(possiblePrefabs[randomIndex], new Vector3(spawnData.position.x, spawnData.position.y, 0), Quaternion.identity);
                        tree.transform.SetParent(_ObjectsParent.transform);
                        trees.Add(tree);
                    }
                }
                activeChunkTrees[chunkCoord] = trees;
            }
        }
    }

    void GenerateChunkTrees(int chunkX, int chunkY)
    {
        Vector2Int chunkCoord = new Vector2Int(chunkX, chunkY);
        if (chunkTreePositions.ContainsKey(chunkCoord)) return;

        int startX = chunkX * chunkSize;
        int startY = chunkY * chunkSize;
        float[,] noiseMap = GenerateNoiseMap(startX, startY, chunkSize, chunkSize);

        List<TreeSpawnData> spawnDataList = new List<TreeSpawnData>();
        int chunkSeed = seed + chunkX * 1000 + chunkY;

        foreach (BiomeSettings biome in biomes)
        {
            int biomeSeed = chunkSeed + biome.biomeName.GetHashCode();
            List<Vector2> spawnPoints = GeneratePoissonSamples(
                new Vector2(chunkSize, chunkSize),
                new Vector2(startX, startY),
                biome.poissonRadius,
                biomeSeed
            );

            foreach (Vector2 point in spawnPoints)
            {
                int x = Mathf.FloorToInt(point.x);
                int y = Mathf.FloorToInt(point.y);
                int localX = x - startX;
                int localY = y - startY;

                if (localX < 0 || localX >= chunkSize || localY < 0 || localY >= chunkSize)
                    continue;

                float height = noiseMap[localX, localY];
                if (height >= biome.minTreeHeight && height < biome.maxTreeHeight)
                {
                    spawnDataList.Add(new TreeSpawnData(new Vector2(x, y), biome));
                }
            }
        }

        chunkTreePositions[chunkCoord] = spawnDataList;
    }

    float[,] GenerateNoiseMap(int startX, int startY, int width, int height)
    {
        float[,] noiseMap = new float[width, height];
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                float amplitude = 1;
                float frequency = 1;
                float noiseHeight = 0;
                for (int i = 0; i < octaves; i++)
                {
                    float xCoord = (float)(startX + x) / this.width * frequency + seed;
                    float yCoord = (float)(startY + y) / this.height * frequency + seed;
                    float perlinSample = Mathf.PerlinNoise(xCoord, yCoord) * 2 - 1;

                    noiseHeight += perlinSample * amplitude;
                    amplitude *= persistance;
                    frequency *= lacunarity;
                }
                noiseMap[x, y] = Mathf.InverseLerp(-1, 1, noiseHeight);
            }
        }
        return noiseMap;
    }

    List<Vector2> GeneratePoissonSamples(Vector2 regionSize, Vector2 offset, float radius, int seed)
    {
        Random.State originalState = Random.state;
        Random.InitState(seed);

        List<Vector2> points = new List<Vector2>();
        List<Vector2> spawnPoints = new List<Vector2>();
        spawnPoints.Add(regionSize / 2);

        while (spawnPoints.Count > 0)
        {
            int index = Random.Range(0, spawnPoints.Count);
            Vector2 center = spawnPoints[index];
            bool validCandidate = false;

            for (int i = 0; i < 30; i++)
            {
                float angle = Random.value * Mathf.PI * 2;
                Vector2 dir = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle));
                Vector2 candidate = center + dir * Random.Range(radius, 2 * radius);

                if (IsValid(candidate, regionSize, offset, radius, points))
                {
                    points.Add(candidate + offset);
                    spawnPoints.Add(candidate);
                    validCandidate = true;
                    break;
                }
            }
            if (!validCandidate)
                spawnPoints.RemoveAt(index);
        }
        Random.state = originalState;
        return points;
    }

    bool IsValid(Vector2 candidate, Vector2 regionSize, Vector2 offset, float radius, List<Vector2> points)
    {
        if (candidate.x < 0 || candidate.x >= regionSize.x ||
            candidate.y < 0 || candidate.y >= regionSize.y)
            return false;

        foreach (Vector2 p in points)
        {
            if (Vector2.Distance(candidate + offset, p) < radius)
                return false;
        }
        return true;
    }

    Tile SampleToTile(float sample)
    {
        if (sample < 0.125f)
            return _tiles[0];
        if (sample >= 0.125f && sample < 0.25f)
            return _tiles[1];
        if (sample >= 0.25f && sample < 0.4f)
            return _tiles[2];
        if (sample >= 0.4f && sample < 0.6f)
            return _tiles[3];
        if (sample >= 0.6f && sample < 0.75f)
            return _tiles[4];
        if (sample >= 0.75f && sample < 0.875f)
            return _tiles[5];
        if (sample >= 0.875f)
            return _tiles[6];
        return _tiles[0];
    }

    ///SHOPKEEPER SPAWNING

    void ManageShopkeepers()
    {
        float shopRenderDist = renderdist * 2f;
        Vector2 playerPos = _playerpos.position;

        int minX = Mathf.FloorToInt((playerPos.x - shopRenderDist) / shopkeeperSpacing);
        int maxX = Mathf.CeilToInt((playerPos.x + shopRenderDist) / shopkeeperSpacing);
        int minY = Mathf.FloorToInt((playerPos.y - shopRenderDist) / shopkeeperSpacing);
        int maxY = Mathf.CeilToInt((playerPos.y + shopRenderDist) / shopkeeperSpacing);

        HashSet<Vector2Int> cellsInRange = new HashSet<Vector2Int>();

        for (int x = minX; x <= maxX; x++)
        {
            for (int y = minY; y <= maxY; y++)
            {
                Vector2Int cell = new Vector2Int(x, y);
                cellsInRange.Add(cell);
                if (!activeShopkeepers.ContainsKey(cell))
                {
                    Vector2 candidateSpawn = new Vector2(x * shopkeeperSpacing, y * shopkeeperSpacing);
                    
                    bool validSpawn = false;
                    const int maxAttempts = 10;
                    for (int attempt = 0; attempt < maxAttempts; attempt++)
                    {
                        Vector2 offset = new Vector2(Random.Range(-2f, 2f), Random.Range(-2f, 2f));
                        Vector2 finalPos = candidateSpawn + offset;
                        if (IsPositionClear(finalPos, minSeparation))
                        {
                            candidateSpawn = finalPos;
                            validSpawn = true;
                            break;
                        }
                    }
                    
                    if (validSpawn)
                    {
                        GameObject shopkeeper = Instantiate(shopkeeperPrefab, candidateSpawn, Quaternion.identity);
                        shopkeeper.transform.SetParent(_ObjectsParent.transform);
                        activeShopkeepers[cell] = shopkeeper;
                    }
                }
            }
        }

        List<Vector2Int> cellsToRemove = new List<Vector2Int>();
        foreach (var kvp in activeShopkeepers)
        {
            if (!cellsInRange.Contains(kvp.Key))
            {
                Destroy(kvp.Value);
                cellsToRemove.Add(kvp.Key);
            }
        }
        foreach (Vector2Int cell in cellsToRemove)
        {
            activeShopkeepers.Remove(cell);
        }
    }

    bool IsPositionClear(Vector2 candidatePos, float minDistance)
    {
        foreach (var kvp in activeShopkeepers)
        {
            if (Vector2.Distance(candidatePos, kvp.Value.transform.position) < minDistance)
                return false;
        }
        
        foreach (var treeList in activeChunkTrees.Values)
        {
            foreach (GameObject tree in treeList)
            {
                if (Vector2.Distance(candidatePos, tree.transform.position) < minDistance)
                    return false;
            }
        }
        return true;
    }

}
