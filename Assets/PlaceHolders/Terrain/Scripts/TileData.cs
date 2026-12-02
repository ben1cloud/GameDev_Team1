using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static TileType;

public enum TileType
{
    GrassA,
    GrassB,
    PathBendBL,
    PathBendBR,
    PathBendTL,
    PathBendTR,
    PathHorizontal,
    PathVertical,
}

public class TileData
{
    private const string PrefabFolder = "Tiles/";
    private const float Size = 4f;

    public readonly TileType Type;
    public readonly float Height;
    public readonly float SpawnChance;
    
    public readonly TileType[] ValidLeftNeighbours;
    public readonly TileType[] ValidRightNeighbours;
    public readonly TileType[] ValidAboveNeighbours;
    public readonly TileType[] ValidBelowNeighbours;
    public readonly TileType[] ValidUpNeighbours;
    public readonly TileType[] ValidDownNeighbours;

    private readonly GameObject _prefab;

    public TileData(
        TileType type, float height, float spawnChance,
        TileType[] left, TileType[] right,
        TileType[] above, TileType[] below,
        TileType[] up, TileType[] down)
    {
        Type = type;
        Height = height;
        SpawnChance = spawnChance;
        
        ValidLeftNeighbours = left;
        ValidRightNeighbours = right;
        ValidAboveNeighbours = above;
        ValidBelowNeighbours = below;
        ValidUpNeighbours = up;
        ValidDownNeighbours = down;
        
        _prefab = Resources.Load<GameObject>(PrefabFolder + type);
    }

    public void Instantiate(Vector3 pos, Transform parent)
    {
        Object.Instantiate(_prefab, GridPosToWorldPos(pos), _prefab.transform.rotation, parent);
    }

    public static Vector3 GridPosToWorldPos(Vector3 pos)
    {
        return new Vector3(pos.x * Size, pos.y * Size, pos.z * Size);
    }
}

public static class TileDefinitions
{
    public static readonly TileData[] All =
    {
        new(GrassA, 2f, 0.08f,
            left:  new[] { GrassA, GrassB, PathBendBL, PathBendTL, PathVertical },
            right: new[] { GrassA, GrassB, PathBendBR, PathBendTR, PathVertical },
            above: new TileType[] { },
            below: new TileType[] { },
            up:    new[] { GrassA, GrassB, PathBendTL, PathBendTR, PathHorizontal },
            down:  new[] { GrassA, GrassB, PathBendBL, PathBendBR, PathHorizontal }),
        
        new(GrassB, 2f, 0.08f,
            left:  new[] { GrassA, GrassB, PathBendBL, PathBendTL, PathVertical },
            right: new[] { GrassA, GrassB, PathBendBR, PathBendTR, PathVertical },
            above: new TileType[] { },
            below: new TileType[] { },
            up:    new[] { GrassA, GrassB, PathBendTL, PathBendTR, PathHorizontal },
            down:  new[] { GrassA, GrassB, PathBendBL, PathBendBR, PathHorizontal }),
        
        new(PathBendBL, 2f, 0.08f,
            left:  new[] { PathBendBR, PathBendTR, PathHorizontal },
            right: new[] { GrassA, GrassB, PathBendBR, PathBendTR, PathVertical },
            above: new TileType[] { },
            below: new TileType[] { },
            up:    new[] { GrassA, GrassB, PathBendTL, PathBendTR, PathHorizontal },
            down:  new[] { PathBendTL, PathBendTR, PathVertical }),
        
        new(PathBendBR, 2f, 0.08f,
            left:  new[] { GrassA, GrassB, PathBendBL, PathBendTL, PathVertical },
            right: new[] { PathBendBL, PathBendTL, PathHorizontal },
            above: new TileType[] { },
            below: new TileType[] { },
            up:    new[] { GrassA, GrassB, PathBendTL, PathBendTR, PathHorizontal },
            down:  new[] { PathBendTL, PathBendTR, PathVertical }),
        
        new(PathBendTL, 2f, 0.08f,
            left:  new[] { PathBendBR, PathBendTR, PathHorizontal },
            right: new[] { GrassA, GrassB, PathBendBR, PathBendTR, PathVertical },
            above: new TileType[] { },
            below: new TileType[] { },
            up:    new[] { PathBendBL, PathBendBR, PathVertical },
            down:  new[] { GrassA, GrassB, PathBendBL, PathBendBR, PathHorizontal }),
        
        new(PathBendTR, 2f, 0.08f,
            left:  new[] { GrassA, GrassB, PathBendBL, PathBendTL, PathVertical },
            right: new[] { PathBendBL, PathBendTL, PathHorizontal },
            above: new TileType[] { },
            below: new TileType[] { },
            up:    new[] { PathBendBL, PathBendBR, PathVertical },
            down:  new[] { GrassA, GrassB, PathBendBL, PathBendBR, PathHorizontal }),
        
        new(PathHorizontal, 2f, 0.08f,
            left:  new[] { PathBendBR, PathBendTR, PathHorizontal },
            right: new[] { PathBendBL, PathBendTL, PathHorizontal },
            above: new TileType[] { },
            below: new TileType[] { },
            up:    new[] { GrassA, GrassB, PathBendTL, PathBendTR, PathHorizontal },
            down:  new[] { GrassA, GrassB, PathBendBL, PathBendBR, PathHorizontal }),
        
        new(PathVertical, 2f, 0.08f,
            left:  new[] { GrassA, GrassB, PathBendBL, PathBendTL, PathVertical },
            right: new[] { GrassA, GrassB, PathBendBR, PathBendTR, PathVertical },
            above: new TileType[] { },
            below: new TileType[] { },
            up:    new[] { PathBendBL, PathBendBR, PathVertical },
            down:  new[] { PathBendTL, PathBendTR, PathVertical }),
    };

    public static readonly TileType[] AllTypes = (TileType[])System.Enum.GetValues(typeof(TileType));

    private static readonly Dictionary<TileType, TileData> ByType = All.ToDictionary(t => t.Type);
    public static TileData Get(TileType type) => ByType[type];
    public const TileType Backup = GrassA;
}
