using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PerlinNoise : MonoBehaviour
{
    public int width = 256;
    public int height = 256;

    public float scale = 20f;

    Renderer _renderer;

    public float offsetX = 100f;
    public float offsetY = 100f;

    void Start()
    {
        _renderer = GetComponent<Renderer>();
    }

    void Update()
    {
        _renderer.material.mainTexture = GenerateTexture();
    }

    Texture2D GenerateTexture()
    {
        Texture2D texture = new Texture2D(width,height);

        /// Generate Perlin Noise map for the texture

        for(int x=0;x<256;x++){
            for(int y=0;y<256;y++){
                Color percolor = CalculateColor(x,y);
                texture.SetPixel(x,y, percolor);
            }
        }

        texture.Apply();
        return texture;
    }

    Color CalculateColor(int x, int y)
    {
        float xCoord = (float)x / width * scale + offsetX;
        float yCoord = (float)y / height * scale + offsetY;

        float sample =  Mathf.PerlinNoise(xCoord,yCoord);
        return new Color(sample,sample,sample);
    }
}
