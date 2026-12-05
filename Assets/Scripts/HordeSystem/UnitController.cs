using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class UnitController : MonoBehaviour
{
	[SerializeField] private GridController mGridController;
	 public List<Person> peopleUnderControl = new List<Person>();

	 public GridDebug s;
	 private void Update() {



		 if (UnityEngine.InputSystem.Keyboard.current.kKey.wasPressedThisFrame) {

			 Vector3 worldPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

				SendAttack(worldPos);

			 	s.DrawFlowField();
		 }
	 }



	public void FixedUpdate() {
		if(mGridController.curFlowField == null) {return;}

		foreach (var person in peopleUnderControl) {
			Cell cellBelow = mGridController.curFlowField.GetCellAtPositionFromWorldPosition(person.transform.position);
			Vector2 moveDirection = new Vector3(cellBelow.mBestDirection.vector.x,  cellBelow.mBestDirection.vector.y);
			person.Move(moveDirection);



		}
	}

	public void SendAttack(Vector2 attackPosition)
	{
		Debug.Log("Attack");
		Cell cellToAttack = mGridController.curFlowField.GetCellAtPositionFromWorldPosition(attackPosition);
		mGridController.curFlowField.CreateIntegrationField(cellToAttack);
		mGridController.curFlowField.CreateFlowField();


		foreach (var person in peopleUnderControl)
		{
			person.SwitchState(PersonState.ATTACKING);
		}

	}
}
