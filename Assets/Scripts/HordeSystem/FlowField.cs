using UnityEngine;

public class FlowField : MonoBehaviour
{
    public Cell[,] m_grid {get; private set;}
    public Vector2Int m_gridSize {get; private set;}
    public float m_cellRadius {get; private set;}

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

}
