    using System;
    using System.Collections.Generic;
    using System.Linq;
    using UnityEngine;

    public class WaveFunctionCollapse
    {
        public readonly CellData[,,] Cells;
        
        private readonly Vector3Int _dimensions;
        private readonly HashSet<CellData> _candidates = new();
        private readonly Transform _parent;

        public WaveFunctionCollapse(Vector3Int dimensions, Transform parent)
        {
            _dimensions = dimensions;
            _parent = parent;
            Cells = new CellData[dimensions.x, dimensions.y, dimensions.z];
            
            InitializeGrid();
        }
        
        public void Generate()
        {
            for (var i = 0; i < Cells.Length; i++)
            {
                var cell = PickNextCell();
                CollapseCell(cell);
                UpdateNeighbours(cell);
            }
        }

        private void InitializeGrid()
        {
            for (var x = 0; x < _dimensions.x; x++)
            for (var y = 0; y < _dimensions.y; y++)
            for (var z = 0; z < _dimensions.z; z++)
                InitializeCell(new Vector3Int(x, y, z));
        }
        private void InitializeCell(Vector3Int position)
        {
            var options = TileDefinitions.AllTypes.ToArray(); // use ToArray to copy
            var cell = new CellData(position, options);
            
            Cells[position.x, position.y, position.z] = cell;
            _candidates.Add(cell);
        }

        private CellData PickNextCell()
        {
            var newCandidates = new List<CellData>(_candidates);
            
            // keep only the cells with the least options
            newCandidates.Sort((a,b) => a.TileOptions.Length - b.TileOptions.Length);
            newCandidates.RemoveAll(c => c.TileOptions.Length != newCandidates[0].TileOptions.Length);
            
            // pick from the candidates
            var randIndex = UnityEngine.Random.Range(0, newCandidates.Count);
            return newCandidates[randIndex];
        }
        private void CollapseCell(CellData cell)
        {
            var selectedTile = TileDefinitions.Backup;
            if (cell.TileOptions.Length > 0)
            {
                var randIndex = UnityEngine.Random.Range(0, cell.TileOptions.Length);
                selectedTile = cell.TileOptions[randIndex];
            }
            
            cell.CollapsedTile = selectedTile;
            cell.TileOptions = new[] { selectedTile };
            _candidates.Remove(cell);
            TileDefinitions.Get(selectedTile).Instantiate(cell.Position, _parent);
        }
        
        private void UpdateNeighbours(CellData cell)
        {
            var x = cell.Position.x;
            var y = cell.Position.y;
            var z = cell.Position.z;
            
            if (x > 0)
            {
                var leftCell = Cells[x-1, y, z];
                var allowedTiles = GetAllowedTiles(cell, tile => tile.ValidLeftNeighbours);
                var changed = NarrowOptions(leftCell, allowedTiles);
                if (changed) UpdateNeighbours(leftCell);
            }
            if (x < _dimensions.x - 1)
            {
                var rightCell = Cells[x+1, y, z];
                var allowedTiles = GetAllowedTiles(cell, tile => tile.ValidRightNeighbours);
                var changed = NarrowOptions(rightCell, allowedTiles);
                if (changed) UpdateNeighbours(rightCell);
            }
            if (y > 0)
            {
                var belowCell = Cells[x, y-1, z];
                var allowedTiles = GetAllowedTiles(cell, tile => tile.ValidBelowNeighbours);
                var changed = NarrowOptions(belowCell, allowedTiles);
                if (changed) UpdateNeighbours(belowCell);
            }
            if (y < _dimensions.y - 1)
            {
                var aboveCell = Cells[x, y+1, z];
                var allowedTiles = GetAllowedTiles(cell, tile => tile.ValidAboveNeighbours);
                var changed = NarrowOptions(aboveCell, allowedTiles);
                if (changed) UpdateNeighbours(aboveCell);
            }
            if (z > 0)
            {
                var downCell = Cells[x, y, z-1];
                var allowedTiles = GetAllowedTiles(cell, tile => tile.ValidDownNeighbours);
                var changed = NarrowOptions(downCell, allowedTiles);
                if (changed) UpdateNeighbours(downCell);
            }
            if (z < _dimensions.z - 1)
            {
                var upCell = Cells[x, y, z+1];
                var allowedTiles = GetAllowedTiles(cell, tile => tile.ValidUpNeighbours);
                var changed = NarrowOptions(upCell, allowedTiles);
                if (changed) UpdateNeighbours(upCell);
            }
        }

        private static HashSet<TileType> GetAllowedTiles(CellData cell, Func<TileData, TileType[]> getValid)
        {
            var allowed = new HashSet<TileType>();
            
            foreach (var option in cell.TileOptions)
                allowed.UnionWith(getValid(TileDefinitions.Get(option)));
            
            return allowed;
        }

        // returns true if the options changed
        private static bool NarrowOptions(CellData cell, HashSet<TileType> allowedTiles)
        {
            if (cell.CollapsedTile is not null) return false; // already collapsed
            
            var newOptions = cell.TileOptions.Where(allowedTiles.Contains).ToArray();
            if (newOptions.Length == cell.TileOptions.Length) return false;
            cell.TileOptions = newOptions;
            
            return true;
        }
    }
