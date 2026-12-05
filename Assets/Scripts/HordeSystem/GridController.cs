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

	private void Update() {



		if (UnityEngine.InputSystem.Keyboard.current.kKey.wasPressedThisFrame) {
			Debug.Log("Boom");
			InitializeFlowField();
			curFlowField.CreateCostField();


			Vector3 worldPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
			Debug.Log(worldPos);
			Cell destinationCell = curFlowField.GetCellAtPositionFromWorldPosition(worldPos);

			curFlowField.CreateIntegrationField(destinationCell);

			curFlowField.CreateFlowField();
				s.DrawFlowField();
		}
	}

}
