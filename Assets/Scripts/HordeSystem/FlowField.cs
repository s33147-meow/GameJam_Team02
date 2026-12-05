using System;
using System.Collections.Generic;
using UnityEngine;

public class FlowField
{
    public Cell[,] Grid {get; private set;}
    public Vector2Int GridSize {get; private set;}
    public float CellRadius {get; private set;}


    public Cell MFinalDestinationCell {get; private set;}

    private readonly float m_cellDiameter;


    public FlowField(float cellRadius, Vector2Int gridSize)
    {
        CellRadius = cellRadius;
        m_cellDiameter = CellRadius *2f;
        GridSize = gridSize;

        Debug.Log("Cell Radius: " + m_cellDiameter);

    }

    public void CreateGrid() {
	    Grid = new Cell[GridSize.x, GridSize.y];
	    for (int x = 0; x < GridSize.x; x++) {
		    for (int y = 0; y < GridSize.y; y++) {

			    Vector2 cellPos = new Vector2(x * m_cellDiameter +CellRadius,  y * m_cellDiameter +CellRadius);
			    Grid[x,y] =new Cell(cellPos,new Vector2Int(x,y));




		    }
	    }

    }

    public void CreateCostField() {
	    Vector3 cellHalfExtents = Vector3.one * CellRadius;
	    int terrainMask = LayerMask.GetMask("Wall");
	    foreach (Cell cell in Grid) {
		    Collider2D[] obstacles = Physics2D.OverlapBoxAll(cell.mWorldPos, cellHalfExtents, 0, terrainMask);


		    foreach (Collider2D obstacle in obstacles) {

			    if (obstacle.gameObject.layer == LayerMask.NameToLayer("Wall")) {
				    Debug.Log(obstacle.name);
				    cell.IncreaseCost(255);
			    }

		    }
	    }
    }

    public void CreateIntegrationField(Cell destinationCell) {

	    MFinalDestinationCell = destinationCell;
	    foreach (var cell in Grid)
	    {
		   cell.ResetCell();
	    }

	    MFinalDestinationCell.IncreaseCost(0);
	    MFinalDestinationCell = destinationCell;

	   Debug.Log("Final Destination: " + MFinalDestinationCell.mWorldPos + " " + MFinalDestinationCell.mGridIndex);
	   MFinalDestinationCell.IncreaseCost(0);
	   MFinalDestinationCell.mBestCost = 0;

	   Queue<Cell> cellsToCheck = new Queue<Cell>();

	   cellsToCheck.Enqueue(MFinalDestinationCell);

	   while (cellsToCheck.Count > 0) {
		   Cell curCell = cellsToCheck.Dequeue();
		  List<Cell> neighbours =  GetNeighborCells(curCell.mGridIndex, GridDirection.CARDINAL_DIRECTIONS);
		  foreach (Cell neighbour in neighbours) {
			  if(neighbour.Cost == byte.MaxValue) { continue; }

			  if (neighbour.Cost + curCell.mBestCost < neighbour.mBestCost) {
				  neighbour.mBestCost = (ushort)(neighbour.Cost + curCell.mBestCost);
				  cellsToCheck.Enqueue(neighbour);
			  }

		  }
	   }
    }


    public void CreateFlowField() {
	    foreach (var cell  in Grid) {
		    List<Cell> neighbours = GetNeighborCells(cell.mGridIndex, GridDirection.ALL_DIRECTIONS);

		    int bestCost = cell.mBestCost;

		    foreach (Cell neighbour in neighbours) {
			    if (neighbour.mBestCost < bestCost) {
				    bestCost = neighbour.mBestCost;
				    cell.SetBestDirection(GridDirection.GetDirectionFromV2I(neighbour.mGridIndex - cell.mGridIndex));

			    }
		    }
	    }
    }


    public List<Cell> GetNeighborCells(Vector2Int cellIndex, List<GridDirection> directions) {

	    List<Cell> neighborCells = new List<Cell>();
	    foreach (var curDirection in directions) {
		    Cell newNeighbor = GetCellAtRelativePosition(cellIndex, curDirection);
		    if (newNeighbor != null) {
			    neighborCells.Add(newNeighbor);
		    }
	    }
	    return neighborCells;
    }

    private Cell GetCellAtRelativePosition(Vector2Int originPosition,Vector2Int relativePosition)
    {
	    Vector2Int cellPosition = originPosition + relativePosition;
	    if (IsInside(cellPosition, GridSize.x, GridSize.y))
	    {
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
