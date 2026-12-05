using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class UnitController : MonoBehaviour {
	[SerializeField] private GridController m_gridController;
	public List<Person> peopleUnderControl = new List<Person>();

	public GridDebug s;

	private void Update() {
		if (UnityEngine.InputSystem.Keyboard.current.kKey.wasPressedThisFrame) {
			var worldPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
			SendAttack(worldPos);
			s.DrawFlowField();
		}
	}


	public void FixedUpdate() {
		if(m_gridController.CurrentFlowField == null) { return; }

		foreach (var person in peopleUnderControl) {
			var cellBelow = m_gridController.CurrentFlowField.GetCellAtPositionFromWorldPosition(person.transform.position);
			var moveDirection = new Vector3(cellBelow.bestDirection.Vector.x,  cellBelow.bestDirection.Vector.y);
			person.Move(moveDirection);
		}
	}

	public void SendAttack(Vector2 attackPosition) {
		var cellToAttack = m_gridController.CurrentFlowField.GetCellAtPositionFromWorldPosition(attackPosition);
		m_gridController.CurrentFlowField.CreateIntegrationField(cellToAttack);
		m_gridController.CurrentFlowField.CreateFlowField();

		foreach (var person in peopleUnderControl) {
			person.SwitchState(PersonState.ATTACKING);
		}

	}
}
