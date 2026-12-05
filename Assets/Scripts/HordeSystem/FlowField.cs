using System.Collections.Generic;
using UnityEngine;

public class FlowField : MonoBehaviour
{
    public Cell[,] m_grid {get; private set;}
    public Vector2Int m_gridSize {get; private set;}
    public float m_cellRadius {get; private set;}


    public Cell m_finalDestinationCell {get; private set;}

    private float cellDiameter;


    public FlowField(float _cellRadius, Vector2Int _gridSize)
    {
        m_cellRadius = _cellRadius;
        cellDiameter = _cellRadius +2f;
        m_gridSize = _gridSize;


    }

    public void CreateGrid() {
	    m_grid = new Cell[m_gridSize.x, m_gridSize.y];
	    for (int x = 0; x < m_gridSize.x; x++) {
		    for (int y = 0; y < m_gridSize.y; y++) {

			    Vector3 cellPos = new Vector3(x * cellDiameter, 0, y * cellDiameter);
			    m_grid[x,y] =new Cell(cellPos,new Vector2Int(x,y));




		    }
	    }

    }

    public void CreateCostField() {
	    Vector3 cellHalfExtents = Vector3.one * m_cellRadius;
	    int terrainMask = LayerMask.GetMask("Wall");
	    foreach (Cell cell in m_grid) {
		    Collider[] obstacles =
			    Physics.OverlapBox(cell.m_worldPos ,cellHalfExtents, Quaternion.identity , terrainMask);

		    bool hasIncreasedCost = false;
		    foreach (Collider obstacle in obstacles) {
			    if (obstacle.gameObject.layer == terrainMask) {
				    cell.IncreaseCost(255);
			    }

		    }
	    }
    }

    public void CreateIntegrationField(Cell _destinationCell) {
	   m_finalDestinationCell = _destinationCell;

	   m_finalDestinationCell.m_cost = 0;
	   m_finalDestinationCell.m_bestCost = 0;

	   Queue<Cell> cellsToCheck = new Queue<Cell>();

	   cellsToCheck.Enqueue(m_finalDestinationCell);

	   while (cellsToCheck.Count > 0) {
		   Cell curCell = cellsToCheck.Dequeue();
		  // List<Cell> neighbours =  curNeighboursCells(curCell.grid, GridDirection.CardinalDirection);
	   }
    }


    public List<Cell> GetNeigborCells(Vector2Int cellIndex, List<GridDirection> directions) {

	    return null;
    }

}
