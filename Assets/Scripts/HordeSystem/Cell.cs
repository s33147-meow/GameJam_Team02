using UnityEngine;

public class Cell
{
    public Vector3 mWorldPos;
    public Vector2Int mGridIndex;
    private byte m_cost;
    public byte Cost => m_cost;
    public ushort mBestCost;

    public GridDirection mBestDirection;


    public Cell(Vector3 worldPos, Vector2Int gridIndex)
    {
        mWorldPos = worldPos;
        mGridIndex = gridIndex;
        ResetCell();

        mBestDirection = GridDirection.NONE;


    }

    public void SetBestDirection(GridDirection direction) {
	    mBestDirection = direction;
    }

    public void ResetCell() {
	    if (m_cost == 0) {
		    m_cost = 1;
	    }

	    mBestCost = ushort.MaxValue;
    }

    public void IncreaseCost(int value)
    {
       if(m_cost == byte.MaxValue) return;
       if (value + m_cost >= 255) {
	       m_cost = byte.MaxValue;
       } else {

	       m_cost = (byte)value;

       }
    }






}
