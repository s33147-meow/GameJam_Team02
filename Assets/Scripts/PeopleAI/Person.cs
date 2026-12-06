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
	[SerializeField] private float m_moveSpeedRandom = 0.4f;
	[SerializeField] private float m_turningSpeed = 5f;
	[SerializeField] private float m_lostInterestTime = 2f;

	[SerializeField] private float m_convincePower = 200f;

	[SerializeField] private string[] m_calloutsGainInterest, m_calloutsLooseInterest;

	[SerializeField] private CommandTarget m_commandTarget;

    public float MoveSpeed => m_moveSpeed;
	private PersonState m_state;
	public PersonState State => m_state;

	[SerializeField] private Animator m_personAnimator;

	private float m_lostInterestTimeLeft;

	private void Start() {
		m_moveSpeed = m_moveSpeed + m_moveSpeedRandom * Random.Range(-1f, 1f);
	}

    public void Move(Vector3 direction) {
		if(m_state == PersonState.LostInterest) direction = -direction;
	    m_rb.linearVelocity = Vector2.Lerp(m_rb.linearVelocity, direction * MoveSpeed, Time.fixedDeltaTime * m_turningSpeed);
    }

    public void SwitchState(PersonState state) {
		if(m_state == state) return;
		m_personAnimator.SetBool("isAttacking", false);
	    switch (state) {
		    case PersonState.Calm: {
				if(m_state is not PersonState.Calm or PersonState.LostInterest) SetRandomColor(m_colorDefault);
				m_commandTarget.enabled = true;
		    } break;

		    case PersonState.Following: {
				if(m_state is not PersonState.Attacking or PersonState.Following) SetRandomColor(m_colorHorde);
				m_commandTarget.enabled = false;

				if(Random.Range(0,1f) > 0.5f)
				Game.TextIndicator.Indicate(transform.position, m_calloutsGainInterest[Random.Range(0, m_calloutsGainInterest.Length)], 2f);
			} break;

		    case PersonState.Attacking: {
				if(m_state is not PersonState.Attacking or PersonState.Following) SetRandomColor(m_colorHorde);
				m_personAnimator.SetBool("isAttacking", true);
			} break;

			case PersonState.LostInterest: {
				if(m_state is not PersonState.Calm or PersonState.LostInterest) SetRandomColor(m_colorDefault);

				if(Random.Range(0,1f) > 0.5f)
				Game.TextIndicator.Indicate(transform.position, m_calloutsLooseInterest[Random.Range(0, m_calloutsLooseInterest.Length)], 2f);
			} break;
	    }
	    m_state = state;
    }

	private void Update() {
		m_personAnimator.SetBool("isWalking", m_rb.linearVelocity.magnitude >= m_moveSpeed);
		if (m_rb.linearVelocityX >= 0) {
			m_spriteRenderer.flipX = true;
		} else {
			m_spriteRenderer.flipX = false;
		}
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

	public void Recrute(Player player) {
		player.RecruteAll();
	}

	public void RecruteMe() {
		if(Mathf.Clamp(Game.UnitController.Power / m_convincePower, 0, 1) > Random.Range(0, 0.5f))
			Game.UnitController.AddToHorde(this);
		else {
			Game.TextIndicator.Indicate(transform.position, m_calloutsLooseInterest[Random.Range(0, m_calloutsLooseInterest.Length)], 2f);
		}
	}

}
