using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour {
	private PlayerInput m_playerInput;

	[Header("Movement")]
	[SerializeField] private float m_moveSpeed;
	[SerializeField] private Rigidbody2D m_playerRigidbody;

	private  Rigidbody2D PlayerRigidbody => m_playerRigidbody;

	private void Start() {
		m_playerRigidbody.gravityScale = 0;
		m_playerInput = Game.PlayerInput;
	}

	private void Update() {
		if(Keyboard.current?.spaceKey.wasPressedThisFrame ?? false) {
			Game.UnitController.BeginAttack(GameObject.FindFirstObjectByType<BreakableObject>());
		}
	}

	private void FixedUpdate() {
		m_playerRigidbody.linearVelocity = new Vector2(
			m_playerInput.MovementVector.x * m_moveSpeed,
			m_playerInput.MovementVector.y * m_moveSpeed
		);
	}
}
