using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class UnitController : MonoBehaviour
{
	[SerializeField] private GridController mGridController;
	 public List<Person> peopleUnderControl = new List<Person>();

	 




	public void FixedUpdate() {
		if(mGridController.curFlowField == null) {return;}

		foreach (var person in peopleUnderControl) {
			Cell cellBelow = mGridController.curFlowField.GetCellAtPositionFromWorldPosition(person.transform.position);
			Vector2 movewDirection = new Vector3(cellBelow.mBestDirection.vector.x,  cellBelow.mBestDirection.vector.y);
			person.Move(movewDirection);



		}
	}
}
