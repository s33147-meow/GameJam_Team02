using SaintsField.Playa;
using UnityEngine;


public class Person : MonoBehaviour {
	public enum PersonState {
		Calm,
		Following,
		Attacking,
	}

    [SerializeField] private Rigidbody2D m_rb;

	[Layout("Color", ELayout.TitleBox), SerializeField] private Gradient m_colorDefault, m_colorHorde;
    [SerializeField] private SpriteRenderer m_spriteRenderer;
	[SerializeField] private LayerMask m_enemyLayer;
	[SerializeField] private float m_moveSpeed;
    public float MoveSpeed => m_moveSpeed;
	private PersonState m_state;
	public PersonState State => m_state;

    public void Start() {
	    SwitchState(PersonState.Following);
    }

    public void Move(Vector3 direction) {
	    m_rb.linearVelocity = Vector2.Lerp(m_rb.linearVelocity, direction * MoveSpeed, Time.fixedDeltaTime * 4f);
    }

    public void SwitchState(PersonState state) {
		if(m_state == state) return;

	    switch (state) {
		    case PersonState.Calm:
				SetRandomColor(m_colorDefault);
			    break;

		    case PersonState.Following:
				SetRandomColor(m_colorHorde);
			    break;

		    case PersonState.Attacking:
				if(m_state == PersonState.Calm) SetRandomColor(m_colorHorde);
			    break;

	    }
	    m_state = state;
    }

	private void SetRandomColor(Gradient g) {
		m_spriteRenderer.color = g.Evaluate(Random.Range(0f, 1f));
	}

}
