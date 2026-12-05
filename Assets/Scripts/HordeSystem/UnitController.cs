using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class UnitController : MonoBehaviour
{
	[SerializeField] private GridController mGridController;
	 public List<GameObject> mUnits;

	public float moveSpeed;




	public void FixedUpdate() {
		if(mGridController.curFlowField == null) {return;}

		foreach (GameObject unit in mUnits) {
			Cell cellBelow = mGridController.curFlowField.GetCellAtPositionFromWorldPosition(unit.transform.position);
			Vector2 movewDirection = new Vector3(cellBelow.mBestDirection.vector.x,  cellBelow.mBestDirection.vector.y);
			Rigidbody2D rb = unit.GetComponent<Rigidbody2D>();
			rb.linearVelocity = movewDirection * moveSpeed;

		}
	}
}
