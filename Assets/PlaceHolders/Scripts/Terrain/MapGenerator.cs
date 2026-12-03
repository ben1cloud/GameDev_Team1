using UnityEngine;
using System;
using System.Threading;
using System.Collections.Generic;

public class MapGenerator : MonoBehaviour
{
    public enum DrawMode { NoiseMap, ColourMap, Mesh, FallOffMap};
    public DrawMode drawMode;

    public Noise.NormalizeMode normalizeMode;

    [Header("Map Settings")]
    public const int mapChunkSize = 241;
    [Range(0,6)]
    public int editorPreviewLOD;
    [SerializeField] private float noiseScale;
    [SerializeField] private float mapHeightMultiplier;
    [SerializeField] private AnimationCurve meshHeightCurve;


    [Header("Noise Settings")]
    [SerializeField] private int octaves;
    [Range(0, 1)] [SerializeField] private float persistence;
    [SerializeField] private float lacunarity;

    [SerializeField] private int seed;
    [SerializeField] private Vector2 offset;
    public bool autoUpdate;

    public bool useFallOff;

    [Header("Flat Center Area Settings")]
    public bool useFlatCenter = true;
    public Vector2 flatCenter = Vector2.zero;
    public float innerRadius = 30f;
    public float outerRadius = 60f;
    [Range(0, 1)] public float flatHeight = 0.3f;

    [Header("Terrain Settings")]
    [SerializeField] private TerrainType[] regions;

    float [,] fallOffMap;

    Queue<MapThreadInfo<MapData>> mapDataThreadInfoQueue = new();
    Queue<MapThreadInfo<MeshData>> meshDataThreadInfoQueue = new();

    void Awake()
    {
        fallOffMap = FallOffGenerator.GenerateFallOffMap(mapChunkSize);
    }

    public void DrawMapInEditor()
    {
        MapData mapData = GenerateMapData(Vector2.zero, this.transform.position == Vector3.zero);
        MapDisplay display = FindAnyObjectByType<MapDisplay>();
        if (drawMode == DrawMode.NoiseMap) 
            display.DrawTexture(TextureGenerator.TextureFromHeightMap(mapData.heightMap));
        else if (drawMode == DrawMode.ColourMap)  
            display.DrawTexture(TextureGenerator.TextureFromColourMap(mapData.colourMap, mapChunkSize, mapChunkSize));
        else if (drawMode == DrawMode.Mesh) 
            display.DrawMesh(
                MeshGenerator.GenerateTerrainMesh(mapData.heightMap, mapHeightMultiplier, meshHeightCurve, editorPreviewLOD),
                TextureGenerator.TextureFromColourMap(mapData.colourMap, mapChunkSize, mapChunkSize)
            );
        else if (drawMode == DrawMode.FallOffMap)
            display.DrawTexture(TextureGenerator.TextureFromHeightMap(fallOffMap));
    }

    public void RequestMapData(Vector2 center, bool isCentreChunk, Action<MapData> callback)
    {
        ThreadStart threadStart = delegate
        {
            MapDataThread(center, isCentreChunk, callback);
        };

        new Thread(threadStart).Start();
    }

    void MapDataThread(Vector2 center, bool isCentreChunk, Action<MapData> callback)
    {
        MapData mapData = GenerateMapData(center, isCentreChunk);
        lock(mapDataThreadInfoQueue) {
            mapDataThreadInfoQueue.Enqueue(new MapThreadInfo<MapData>(callback, mapData));
        }
    }

    public void RequestMeshData(MapData mapData, int lod, Action<MeshData> callback)
    {
        ThreadStart threadStart = delegate
        {
            MeshDataThread(mapData, lod, callback);
        };

        new Thread(threadStart).Start();
    }

    void MeshDataThread(MapData mapData, int lod, Action<MeshData> callback)
    {
        MeshData meshData = MeshGenerator.GenerateTerrainMesh(mapData.heightMap, mapHeightMultiplier, meshHeightCurve, lod);
        lock(meshDataThreadInfoQueue) {
            meshDataThreadInfoQueue.Enqueue(new MapThreadInfo<MeshData>(callback, meshData));
        }
    }

    void Update()
    {
        if (mapDataThreadInfoQueue.Count > 0)
        {
            for (int i = 0; i < mapDataThreadInfoQueue.Count; i++)
            {
                var threadInfo = mapDataThreadInfoQueue.Dequeue();
                threadInfo.callback(threadInfo.parameter);
            }
        }

        if (meshDataThreadInfoQueue.Count > 0)
        {
            for (int i = 0; i < meshDataThreadInfoQueue.Count; i++)
            {
                var threadInfo = meshDataThreadInfoQueue.Dequeue();
                threadInfo.callback(threadInfo.parameter);
            }
        }
    }

    private MapData GenerateMapData(Vector2 center, bool isCentreChunk)
    {
        float[,] noiseMap = 
            Noise.GenerateNoiseMap(mapChunkSize, mapChunkSize, seed, noiseScale, octaves, persistence, lacunarity, 
                center + offset, normalizeMode, flatCenter, innerRadius, outerRadius, useFlatCenter, flatHeight, isCentreChunk);

        Color[] colourMap = new Color[mapChunkSize * mapChunkSize];
        for (int y = 0; y < mapChunkSize; y++) 
        {
            for (int x = 0; x < mapChunkSize; x++)
            {
                if (useFallOff) noiseMap[x, y] = Mathf.Clamp01(noiseMap[x, y] - fallOffMap[x, y]);
                float currentHeight = noiseMap[x, y];

                for (int i = 0; i < regions.Length; i++)
                {
                    if (currentHeight >= regions[i].height) colourMap[y * mapChunkSize + x] = regions[i].colour;
                    else break;
                }
            }
        }

        return new MapData(noiseMap, colourMap);
    }

    void OnValidate()
    {
        if (lacunarity < 1) lacunarity = 1;
        if (octaves < 0) octaves = 0;
        fallOffMap = FallOffGenerator.GenerateFallOffMap(mapChunkSize);
    }

    struct MapThreadInfo<T>
    {
        public readonly Action<T> callback;
        public readonly T parameter;

        public MapThreadInfo(Action<T> callback, T parameter)
        {
            this.callback = callback;
            this.parameter = parameter;
        }
    }
}

[System.Serializable]
public struct TerrainType
{
    public string label;
    public float height;
    public Color colour;
}

public struct MapData
{
    public readonly float[,] heightMap;
    public readonly Color[] colourMap;

    public MapData(float[,] heightMap, Color[] colourMap)
    {
        this.heightMap = heightMap;
        this.colourMap = colourMap;
    }
}