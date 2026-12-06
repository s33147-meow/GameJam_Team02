using SaintsField.Playa;
using UnityEngine;


public class Person : MonoBehaviour {
	public enum PersonState {
		Calm,
		Following,
		Attacking,
		LostInterest
	}

    [SerializeField] private Rigidbody2D m_rb;

	[Layout("Color", ELayout.TitleBox), SerializeField] private Gradient m_colorDefault, m_colorHorde;
    [SerializeField] private SpriteRenderer m_spriteRenderer;
	[SerializeField] private LayerMask m_enemyLayer;
	[SerializeField] private float m_moveSpeed = 4f;
	[SerializeField] private float m_turningSpeed = 5f;
	[SerializeField] private float m_lostInterestTime = 2f;
    public float MoveSpeed => m_moveSpeed;
	private PersonState m_state;
	public PersonState State => m_state;

	private float m_lostInterestTimeLeft;

    public void Move(Vector3 direction) {
		if(m_state == PersonState.LostInterest) direction = -direction;
	    m_rb.linearVelocity = Vector2.Lerp(m_rb.linearVelocity, direction * MoveSpeed, Time.fixedDeltaTime * m_turningSpeed);
    }

    public void SwitchState(PersonState state) {
		if(m_state == state) return;

	    switch (state) {
		    case PersonState.Calm: {
				if(m_state is PersonState.Calm or PersonState.LostInterest) SetRandomColor(m_colorDefault);
			} break;

		    case PersonState.Following: {
				if(m_state is PersonState.Attacking or PersonState.Following) SetRandomColor(m_colorHorde);
			} break;

		    case PersonState.Attacking: {
				if(m_state is PersonState.Attacking or PersonState.Following) SetRandomColor(m_colorHorde);
			} break;

			case PersonState.LostInterest: {
				if(m_state is PersonState.Calm or PersonState.LostInterest) SetRandomColor(m_colorDefault);
			} break;
	    }
	    m_state = state;
    }

	private void Update() {
		switch(m_state) {
			case PersonState.LostInterest: {
				m_lostInterestTimeLeft -= Time.deltaTime;
				if(m_lostInterestTimeLeft <= 0) SwitchState(PersonState.Calm);
			} break;

			case PersonState.Calm: {
				m_rb.linearVelocity = Vector2.zero;
			} break;
		}
	}

	private void SetRandomColor(Gradient g) {
		m_spriteRenderer.color = g.Evaluate(Random.Range(0f, 1f));
	}

}
