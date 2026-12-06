using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour {
	private PlayerInput m_playerInput;

	[Header("Movement")]
	[SerializeField] private float m_moveSpeed;
	[SerializeField] private Rigidbody2D m_playerRigidbody;

	public  Rigidbody2D PlayerRigidbody => m_playerRigidbody;
	private CircleCollider2D m_playerRangeCollider;

	private void Start() {
		m_playerRigidbody.gravityScale = 0;
		m_playerInput = Game.PlayerInput;


	}

	private void Update() {







	}

	public void DoAttack(BreakableObject breakableObject) {

			Game.UnitController.BeginAttack(breakableObject);

	}

	private BreakableObject GetClosestObject() {
		BreakableObject closestObj = null;
		float minDist = float.MaxValue;

		List<Collider2D> colliding = new List<Collider2D>();
		m_playerRangeCollider.GetContacts(new ContactFilter2D().NoFilter(), colliding);
		foreach (var obj in colliding.Select(obj => obj.gameObject.GetComponent<BreakableObject>()).Where(obj => obj != null)) {
			float currDust = Vector2.Distance(PlayerRigidbody.position, obj.transform.position);

			if (closestObj == null) {
				closestObj = obj;
				minDist = currDust;
			} else {
				if (currDust < minDist) {
					closestObj = obj;
					minDist = currDust;
				}
			}
		}
		return closestObj;
	}

	private void FixedUpdate() {
		m_playerRigidbody.linearVelocity = new Vector2(
			m_playerInput.MovementVector.x * m_moveSpeed,
			m_playerInput.MovementVector.y * m_moveSpeed
		);
	}


	public void OnTriggerEnter2D(Collider2D collision) {
		if (collision.gameObject.TryGetComponent<CommandTarget>(out CommandTarget target)) {
			Debug.Log(target.command);
			Game.ComboManager.AddCommand
				(target.command);
			target.ShowIconBar();
		}
	}

	public void OnTriggerExit2D(Collider2D collision) {
		if (collision.gameObject.TryGetComponent<CommandTarget>(out CommandTarget target)) {
			Game.ComboManager.RemoveCommand(target.command);
			target.HideIconBar();
		}
	}
}
