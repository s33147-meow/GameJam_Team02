using UnityEngine;

public class GridController : MonoBehaviour {
	[SerializeField] private Vector2Int m_gridSize;
	[SerializeField] public float m_cellSize = 0.5f;
	[SerializeField] private LayerMask m_obstacleMask;
	[SerializeField] private GridDebug m_debug;
	public FlowField CurrentFlowField { get; private set; }


	private void InitializeFlowField() {
		CurrentFlowField = new FlowField(m_cellSize, m_gridSize, m_obstacleMask);
		CurrentFlowField.CreateGrid();
		m_debug.SetFlowField(CurrentFlowField);
		Debug.Log(CurrentFlowField);
	}

	public void Start() {
		InitializeFlowField();
		CurrentFlowField.CreateCostField();
	}
}
