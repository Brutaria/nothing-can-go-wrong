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

    public Tilemap _tilemap;
    public Tile[] _tiles;
    public Transform _playerpos;

    void Start()
    {
        Transform _playerpos = GameObject.Find("player").GetComponent<Transform>();
        //GenerateWorld();
    }

    void FixedUpdate()
    {
        if (_tilemap == null || _tiles == null)
        {
            Debug.LogError("Tilemap or Tile not assigned!");
            return;
        }

        LoadChunks();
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
            return _tiles[2];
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
