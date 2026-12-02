using UnityEngine;

public class WaveFunctionGenerator : MonoBehaviour
{
    public Vector3Int dimensions;
    public WaveFunctionCollapse Collapse { get; private set; }
    
    private void Awake()
    {
        Collapse = new WaveFunctionCollapse(dimensions);
        Collapse.Generate();
    }
}
