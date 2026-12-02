using UnityEngine;
using UnityEngine.InputSystem;
 
public class AnimalSpawner : MonoBehaviour
{
    [Header("Spawn settings")]
    public GameObject[] resourcePrefabs;
        
    [Header("Terrain")]
    [SerializeField] private WaveFunctionGenerator generator;
    
    private void Update()
    {
        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            DeleteResources();
            SpawnResources();
        }
    }
 
    void SpawnResources()
    {
        var dimensions = generator.dimensions;
        
        for (var x = 0; x < dimensions.x; x++)
        for (var z = 0; z < dimensions.z; z++)
            SpawnResource(new Vector3Int(x, 0, z)); // TODO: don't hardcode y :)
    }

    void SpawnResource(Vector3Int gridPos)
    {
        var wfc = generator.AlgorithmRunner;

        var cell = wfc.Cells[gridPos.x, gridPos.y, gridPos.z];
        if (cell.CollapsedTile == null) return;

        var tileType = cell.CollapsedTile.Value;
        var tile = TileDefinitions.Get(tileType);

        if (Random.value >= tile.SpawnChance) return;

        var randomIndex = Random.Range(0, resourcePrefabs.Length);
        var rotation = Quaternion.Euler(new Vector3(0, Random.Range(0, 360), 0));
        var spawnPos = TileData.GridPosToWorldPos(cell.Position);
        spawnPos.y += tile.Height;
        Instantiate(resourcePrefabs[randomIndex], spawnPos, rotation, transform);
    }

    void DeleteResources()
    {
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
    }
}