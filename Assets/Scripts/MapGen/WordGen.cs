using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class WordGen : MonoBehaviour
{
    public int width = 256;
    public int height = 256;
    public int renderdist = 16;
    public float scale = 2f;
    public int seed = 123;

    public int octaves=4;
    public float persistance=0.5f;
    public float lacunarity=2f;

    public Tilemap _tilemap;
    public Tile[] _tiles;
    public Transform _playerpos;

    void Start()
    {
        Transform _playerpos = GameObject.Find("player").GetComponent<Transform>();
    }

    void FixedUpdate()
    {
        if (_tilemap == null || _tiles == null)
        {
            Debug.LogError("Tilemap or Tile not assigned!");
            return;
        }

        LoadChunksOctaves();
    }

    Tile SampleToTile(float sample)
    {
        if (sample < 0.125f)
            return _tiles[5];
        if (sample > 0.125f && sample < 0.25f)
            return _tiles[4];
        if (sample > 0.25f && sample < 0.375f)
            return _tiles[3];
        if (sample > 0.375f && sample < 0.5f)
            return _tiles[3];
        if (sample > 0.5f && sample < 0.675f)
            return _tiles[1];
        if (sample > 0.675f && sample < 0.75f)
            return _tiles[0];
        if (sample > 0.75f && sample < 0.875f)
            return _tiles[6];
        if (sample > 0.875)
            return _tiles[7];
        return _tiles[0];
    }

    public float maxNoiseHeight = float.MinValue;
    public float minNoiseHeight = float.MaxValue;

    void LoadChunksOctaves()
    {
        int posX = Mathf.RoundToInt(_playerpos.position.x);
        int posY = Mathf.RoundToInt(_playerpos.position.y);
        int remrange = renderdist+3;

        float[,] noiseMap = new float[remrange*2+1,remrange*2+1];

        int addx=0;
        int addy=0;
        if(posX-remrange<0) addx = Mathf.Abs(posX-remrange);
        else addx = -(posX-remrange);
        if(posY-remrange<0) addy = Mathf.Abs(posY-remrange);
        else addy = -(posY-remrange);

        for(int x=posX-remrange;x<posX+remrange;x++){
            for(int y=posY-remrange;y<posY+remrange;y++){

                float amplitude = 1;
                float frequency = 2;
                float noiseHeight = 0;
                for(int i=0;i<octaves;i++){
                    

                    float xCoord = (float)x / width * frequency + seed;
                    float yCoord = (float)y / height * frequency + seed;
                    float PerlinSample =  Mathf.PerlinNoise(xCoord,yCoord) * 2 -1;

                    noiseHeight += PerlinSample * amplitude;

                    amplitude *= persistance;
                    frequency *= lacunarity;
                }

                noiseMap[x+addx,y+addy] = noiseHeight;

                Vector3Int _tilePosition = new Vector3Int(x, y, 0);
                noiseMap[x+addx,y+addy] = Mathf.InverseLerp(-1,1,noiseMap[x+addx,y+addy]);

                Tile _selectedTile;
                _selectedTile=SampleToTile(noiseMap[x+addx,y+addy]);
                
                int dist = Mathf.Abs(x-posX)+Mathf.Abs(y-posY);
                if(dist<=renderdist)
                    _tilemap.SetTile(_tilePosition, _selectedTile);
                else
                    _tilemap.SetTile(_tilePosition, null);
            }
        }
    }

    void LoadChunks()
    {
        int posX = Mathf.RoundToInt(_playerpos.position.x);
        int posY = Mathf.RoundToInt(_playerpos.position.y);
        int remrange = renderdist+3;
        for(int x=posX-remrange;x<posX+remrange;x++){
            for(int y=posY-remrange;y<posY+remrange;y++){
                Vector3Int _tilePosition = new Vector3Int(x, y, 0);

                float xCoord = (float)x / width * scale + seed;
                float yCoord = (float)y / height * scale + seed;
                float sample =  Mathf.PerlinNoise(xCoord,yCoord);

                Tile _selectedTile;
                _selectedTile=SampleToTile(sample);
                
                int dist = Mathf.Abs(x-posX)+Mathf.Abs(y-posY);
                if(dist<=renderdist)
                    _tilemap.SetTile(_tilePosition, _selectedTile);
                else
                    _tilemap.SetTile(_tilePosition, null);
            }
        }
    }

    void GenerateWorld()
    {
        int posX = Mathf.RoundToInt(_playerpos.position.x);
        int posY = Mathf.RoundToInt(_playerpos.position.y);

        for(int x=0;x<width;x++){
            for(int y=0;y<height;y++){
                Vector3Int _tilePosition = new Vector3Int(x, y, 0);

                float xCoord = (float)x / width * scale + seed;
                float yCoord = (float)y / height * scale + seed;
                float sample =  Mathf.PerlinNoise(xCoord,yCoord);

                Tile _selectedTile;
                _selectedTile=SampleToTile(sample);

                _tilemap.SetTile(_tilePosition, _selectedTile);
            }
        }
    }
}
