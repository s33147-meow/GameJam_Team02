using UnityEngine;

public class GridController : MonoBehaviour {
	public Vector2Int m_gridSize;
	public float cellRadius = 0.5f;
	public FlowField curFlowField;

	private void InitializeFlowField() {
		curFlowField = new FlowField(cellRadius, m_gridSize);
		curFlowField.CreateGrid();

	}

	private void Update() {

		if (Input.GetMouseButtonDown(0)) {
			InitializeFlowField();
			curFlowField.CreateCostField();
		}

	}
}
