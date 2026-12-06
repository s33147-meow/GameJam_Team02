// using UnityEditor;
using UnityEngine;

public enum FlowFieldDisplayType { None, AllIcons, DestinationIcon, CostField, IntegrationField };

public class GridDebug : MonoBehaviour {
	public GridController gridController;
	public bool displayGrid;

	public FlowFieldDisplayType curDisplayType;

	private Vector2Int gridSize;
	private float cellRadius;
	private FlowField curFlowField;

	public Sprite[] ffIcons;

	private void Start() {
		//ffIcons = Resources.LoadAll<Sprite>("Sprites/FFicons");
	}

	public void SetFlowField(FlowField newFlowField) {
		curFlowField = newFlowField;
		cellRadius = newFlowField.CellRadius;
		gridSize = newFlowField.GridSize;
	}

	public void DrawFlowField() {
		ClearCellDisplay();

		switch (curDisplayType)
		{
			case FlowFieldDisplayType.AllIcons:
				DisplayAllCells();
				break;

			case FlowFieldDisplayType.DestinationIcon:
				DisplayDestinationCell();
				break;

			default:
				break;
		}
	}

	private void DisplayAllCells()
	{
		if (curFlowField == null) { return; }
		foreach (Cell curCell in curFlowField.Grid)
		{
			DisplayCell(curCell);
		}
	}

	private void DisplayDestinationCell()
	{
		if (curFlowField == null) { return; }
		DisplayCell(curFlowField.FinalDestinationCell);
	}

	private void DisplayCell(Cell cell)
	{
		GameObject iconGO = new GameObject();
		SpriteRenderer iconSR = iconGO.AddComponent<SpriteRenderer>();
		iconGO.transform.parent = transform;
		iconGO.transform.position = cell.worldPos;

		if (cell.Cost == 0)
		{
			iconSR.sprite = ffIcons[3];
			Quaternion newRot = Quaternion.Euler(0, 0, 0);
			iconGO.transform.rotation = newRot;
		}
		else if (cell.Cost == byte.MaxValue)
		{
			iconSR.sprite = ffIcons[2];
			Quaternion newRot = Quaternion.Euler(0, 0, 0);
			iconGO.transform.rotation = newRot;
		}
		else if (cell.bestDirection == GridDirection.NORTH)
		{
			iconSR.sprite = ffIcons[0];
			Quaternion newRot = Quaternion.Euler(0, 0, 180);
			iconGO.transform.rotation = newRot;
		}
		else if (cell.bestDirection == GridDirection.SOUTH)
		{
			iconSR.sprite = ffIcons[0];
			Quaternion newRot = Quaternion.Euler(0, 0, 0);
			iconGO.transform.rotation = newRot;
		}
		else if (cell.bestDirection == GridDirection.EAST)
		{
			iconSR.sprite = ffIcons[0];
			Quaternion newRot = Quaternion.Euler(0,0,  90);
			iconGO.transform.rotation = newRot;
		}
		else if (cell.bestDirection == GridDirection.WEST)
		{
			iconSR.sprite = ffIcons[0];
			Quaternion newRot = Quaternion.Euler(0, 0, 270);
			iconGO.transform.rotation = newRot;
		}
		else if (cell.bestDirection == GridDirection.NORTH_EAST)
		{
			iconSR.sprite = ffIcons[0];
			Quaternion newRot = Quaternion.Euler(0, 0, 135);
			iconGO.transform.rotation = newRot;
		}
		else if (cell.bestDirection == GridDirection.NORTH_WEST)
		{
			iconSR.sprite = ffIcons[0];
			Quaternion newRot = Quaternion.Euler(0, 0, 225);
			iconGO.transform.rotation = newRot;
		}
		else if (cell.bestDirection == GridDirection.SOUTH_EAST)
		{
			iconSR.sprite = ffIcons[0];
			Quaternion newRot = Quaternion.Euler(0, 0, 45);
			iconGO.transform.rotation = newRot;
		}
		else if (cell.bestDirection == GridDirection.SOUTH_WEST)
		{
			iconSR.sprite = ffIcons[0];
			Quaternion newRot = Quaternion.Euler(0, 0, 315);
			iconGO.transform.rotation = newRot;
		}
		else
		{
			iconSR.sprite = ffIcons[0];
		}
	}

	public void ClearCellDisplay()
	{
		foreach (Transform t in transform)
		{
			GameObject.Destroy(t.gameObject);
		}
	}

	private void OnDrawGizmos()
	{
		if (displayGrid)
		{
			if (curFlowField == null)
			{
				DrawGrid(gridController.CurrentFlowField.GridSize, Color.yellow, gridController.CurrentFlowField.CellRadius);
			}
			else
			{
				DrawGrid(gridSize, Color.green, cellRadius);
			}
		}

		if (curFlowField == null) { return; }

		GUIStyle style = new GUIStyle(GUI.skin.label);
		style.alignment = TextAnchor.MiddleCenter;

		switch (curDisplayType)
		{
			case FlowFieldDisplayType.CostField:

				foreach (Cell curCell in curFlowField.Grid)
				{
					// Handles.Label(curCell.worldPos, curCell.Cost.ToString(), style);
				}
				break;

			case FlowFieldDisplayType.IntegrationField:

				foreach (Cell curCell in curFlowField.Grid)
				{
					// Handles.Label(curCell.worldPos, curCell.bestCost.ToString(), style);
				}
				break;

			default:
				break;
		}

	}

	private void DrawGrid(Vector2Int drawGridSize, Color drawColor, float drawCellRadius)
	{
		Gizmos.color = drawColor;
		for (int x = 0; x < drawGridSize.x; x++)
		{
			for (int y = 0; y < drawGridSize.y; y++)
			{
				Vector3 center = new Vector3(drawCellRadius * 2 * x + drawCellRadius, drawCellRadius * 2 * y + drawCellRadius,0);
				Vector3 size = Vector3.one * drawCellRadius * 2;
				Gizmos.DrawWireCube(center, size);
			}
		}
	}
}
