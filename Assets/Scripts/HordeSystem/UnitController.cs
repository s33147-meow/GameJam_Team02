using System.Collections.Generic;
using UnityEngine;

public class UnitController : MonoBehaviour {
	public enum HordeState {

	}

	[SerializeField] private GridController m_gridController;
	[SerializeField] private List<Person> m_peopleUnderControl = new List<Person>();

	[SerializeField] private float m_rebuildInterval;
	private float m_untilNextRebuild;

	public GridDebug s;

	public void FixedUpdate() {
		m_untilNextRebuild -= Time.fixedDeltaTime;

		if(m_untilNextRebuild < 0) {
			SetFollow(Game.Player.transform.position);
			m_untilNextRebuild = m_rebuildInterval;
		}

		if(m_gridController.CurrentFlowField == null) {
			return;
		}

		foreach (var person in m_peopleUnderControl) {
			var cellBelow = m_gridController.CurrentFlowField.GetCellAtPositionFromWorldPosition(person.transform.position);
			var moveDirection = new Vector3(cellBelow.bestDirection.Vector.x,  cellBelow.bestDirection.Vector.y);
			person.Move(moveDirection);
		}
	}

	private void SetFollow(Vector2 followPosition) {
		var target = m_gridController.CurrentFlowField.GetCellAtPositionFromWorldPosition(followPosition);

		m_gridController.CurrentFlowField.CreateIntegrationField(target);
		m_gridController.CurrentFlowField.CreateFlowField();

		foreach (var person in m_peopleUnderControl) {
			person.SwitchState(PersonState.FOLLOWING);
		}

		if(s != null) s.DrawFlowField();
	}

	public void SendAttack(Vector2 attackPosition) {
		var cellToAttack = m_gridController.CurrentFlowField.GetCellAtPositionFromWorldPosition(attackPosition);
		m_gridController.CurrentFlowField.CreateIntegrationField(cellToAttack);
		m_gridController.CurrentFlowField.CreateFlowField();

		foreach (var person in m_peopleUnderControl) {
			person.SwitchState(PersonState.ATTACKING);
		}

	}
}
