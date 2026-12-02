using UnityEngine;

public class WaveFunctionGenerator : MonoBehaviour
{
    public Vector3Int dimensions;
    public WaveFunctionCollapse AlgorithmRunner { get; private set; }
    
    private void Awake()
    {
        AlgorithmRunner = new WaveFunctionCollapse(dimensions, transform);
        AlgorithmRunner.Generate();
    }
}
