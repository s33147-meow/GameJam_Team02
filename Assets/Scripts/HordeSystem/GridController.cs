using UnityEngine;
using UnityEngine.InputSystem;

public class GridController : MonoBehaviour {
	public Vector2Int m_gridSize;
	public float cellRadius = 0.5f;
	public FlowField curFlowField;

	public GridDebug s;

	private void InitializeFlowField() {
		curFlowField = new FlowField(cellRadius, m_gridSize);
		curFlowField.CreateGrid();
		s.SetFlowField(curFlowField);
		Debug.Log(curFlowField);



	}

	public void Start() {
		InitializeFlowField();
		curFlowField.CreateCostField();
	}



}
