using UnityEngine;

public class Cell : MonoBehaviour
{
    public Vector3 m_worldPos;
    public Vector2Int m_gridIndex;
    public byte m_cost;

    public Cell(Vector3 _worldPos, Vector2Int _gridIndex)
    {
        m_worldPos = _worldPos;
        m_gridIndex = _gridIndex;
        m_cost = 0;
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
