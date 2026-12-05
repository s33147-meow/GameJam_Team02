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
        m_cost = 1;
        mBestCost = ushort.MaxValue;

        mBestDirection = GridDirection.NONE;


    }

    public void SetBestDirection(GridDirection direction)
    {
	    mBestDirection = direction;
	    Debug.Log(direction);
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
