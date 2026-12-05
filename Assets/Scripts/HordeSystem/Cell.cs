using UnityEngine;

public class Cell {
    public Vector3 worldPos;
    public Vector2Int gridIndex;
    public byte Cost => m_cost;
    public ushort bestCost;
    public GridDirection bestDirection;

    private byte m_cost;

    public Cell(Vector3 worldPos, Vector2Int gridIndex) {
        this.worldPos = worldPos;
        this.gridIndex = gridIndex;
        ResetCell();

        bestDirection = GridDirection.NONE;
    }

    public void SetBestDirection(GridDirection direction) {
	    bestDirection = direction;
    }

    public void ResetCell() {
	    if (m_cost == 0) {
		    m_cost = 1;
	    }

		bestDirection = GridDirection.NONE;
	    bestCost = ushort.MaxValue;
    }

    public void SetCost(int value) {
       if(m_cost == byte.MaxValue) return;

       if (value + m_cost >= 255) {
	       m_cost = byte.MaxValue;
       } else {
	       m_cost = (byte)value;
       }
    }
}
