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




	private float CircleRadius = 7;



	private void Start() {
		m_playerRigidbody.gravityScale = 0;
		m_playerInput = Game.PlayerInput;


	}

	private void Update() {

	}

	public void DoAttack(BreakableObject breakableObject) {
		Game.UnitController.BeginAttack(breakableObject);
	}

	private void FixedUpdate() {
		m_playerRigidbody.linearVelocity = new Vector2(
			m_playerInput.MovementVector.x * m_moveSpeed,
			m_playerInput.MovementVector.y * m_moveSpeed
		);
	}


	public void OnTriggerEnter2D(Collider2D collision) {
		Debug.Log("OnTriggerEnter2D" + collision.gameObject.name);
		if (collision.gameObject.TryGetComponent<CommandTarget>(out CommandTarget target) && target.enabled) {
			Game.ComboManager.AddCommand(target.command);
			target.ShowIconBar();
		}
	}

	public void OnTriggerExit2D(Collider2D collision) {
		if (collision.gameObject.TryGetComponent<CommandTarget>(out CommandTarget target) && target.enabled) {
			Game.ComboManager.RemoveCommand(target.command);
			target.HideIconBar();
		}
	}

	public void RecruteAll() {

		Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, CircleRadius);
		foreach (Collider2D collider in colliders) {
			if (collider.gameObject.TryGetComponent<Person>(out Person person)) {
				person.RecruteMe();
			}
		}

	}



}
