using System.Collections.Generic;
using UnityEngine;

public class FlowField {
    public Cell[,] Grid { get; private set; }
    public Vector2Int GridSize { get; private set; }
    public float CellRadius { get; private set; }
    public Cell FinalDestinationCell { get; private set; }
    private float m_cellDiameter;
	private LayerMask m_obstacleMask;

    public FlowField(float cellRadius, Vector2Int gridSize, LayerMask obstacleMask) {
        CellRadius = cellRadius;
        GridSize = gridSize;
        m_cellDiameter = CellRadius * 2f;
		m_obstacleMask = obstacleMask;
    }

    public void CreateGrid() {
	    Grid = new Cell[GridSize.x, GridSize.y];
	    for (int x = 0; x < GridSize.x; x++) {
		    for (int y = 0; y < GridSize.y; y++) {
			    var cellPos = new Vector2(x * m_cellDiameter +CellRadius,  y * m_cellDiameter + CellRadius);
			    Grid[x,y] = new Cell(cellPos, new Vector2Int(x, y));
		    }
	    }

    }

    public void CreateCostField() {
	    Vector3 cellHalfExtents = Vector3.one * CellRadius;
	    int terrainMask = m_obstacleMask;

	    foreach (var cell in Grid) {
		    var obstacles = Physics2D.OverlapBoxAll(cell.worldPos, cellHalfExtents, 0, terrainMask);
		    foreach (var obstacle in obstacles) {
				cell.SetCost(255);
		    }
	    }
    }

    public void CreateIntegrationField(Cell destinationCell) {
	    FinalDestinationCell = destinationCell;
	    foreach (var cell in Grid) {
			cell.ResetCell();
	    }

	    FinalDestinationCell.SetCost(0);
	    FinalDestinationCell = destinationCell;

		// Debug.Log("Final Destination: " + FinalDestinationCell.worldPos + " " + FinalDestinationCell.gridIndex);
		FinalDestinationCell.SetCost(0);
		FinalDestinationCell.bestCost = 0;

		var cellsToCheck = new Queue<Cell>();

		cellsToCheck.Enqueue(FinalDestinationCell);

		while (cellsToCheck.Count > 0) {
			var curCell = cellsToCheck.Dequeue();
			var neighbours = GetNeighborCells(curCell.gridIndex, GridDirection.CARDINAL_DIRECTIONS);

			foreach (var neighbour in neighbours) {
				if(neighbour.Cost == byte.MaxValue) { continue; }

				if (neighbour.Cost + curCell.bestCost < neighbour.bestCost) {
					neighbour.bestCost = (ushort)(neighbour.Cost + curCell.bestCost);
					cellsToCheck.Enqueue(neighbour);
				}
			}
		}
    }


    public void CreateFlowField() {
	    foreach (var cell in Grid) {
		    var neighbours = GetNeighborCells(cell.gridIndex, GridDirection.ALL_DIRECTIONS);

		    int bestCost = cell.bestCost;

		    foreach (var neighbour in neighbours) {
			    if (neighbour.bestCost < bestCost) {
				    bestCost = neighbour.bestCost;
				    cell.SetBestDirection(GridDirection.GetDirectionFromV2I(neighbour.gridIndex - cell.gridIndex));
			    }
		    }
	    }
    }


    public List<Cell> GetNeighborCells(Vector2Int cellIndex, List<GridDirection> directions) {
	    var neighborCells = new List<Cell>();
	    foreach (var curDirection in directions) {
		    var newNeighbor = GetCellAtRelativePosition(cellIndex, curDirection);
		    if (newNeighbor != null) {
			    neighborCells.Add(newNeighbor);
		    }
	    }
	    return neighborCells;
    }

    public Cell GetCellAtRelativePosition(Vector2Int originPosition,Vector2Int relativePosition) {
	    var cellPosition = originPosition + relativePosition;
	    if (IsInside(cellPosition, GridSize.x, GridSize.y)) {
			return Grid[cellPosition.x, cellPosition.y];
	    }
	    return null;
    }

    private bool IsInside(Vector2Int pos, int maxX, int maxY) {
	    return pos.x > 0 && pos.x < maxX && pos.y > 0 && pos.y < maxY;
    }

    public Cell GetCellAtPositionFromWorldPosition(Vector3 position) {
	    float percentX =  position.x / (GridSize.x * m_cellDiameter);
	    float percentY =  position.y / (GridSize.y * m_cellDiameter);

	    percentX = Mathf.Clamp01(percentX);
	    percentY = Mathf.Clamp01(percentY);

	    int x = Mathf.Clamp(Mathf.FloorToInt( percentX * GridSize.x), 0, GridSize.x - 1);
	    int y = Mathf.Clamp(Mathf.FloorToInt( percentY * GridSize.y), 0, GridSize.y - 1);

	    return Grid[x, y];
    }

}
