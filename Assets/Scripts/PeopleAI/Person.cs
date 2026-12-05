using UnityEngine;


public enum PersonState {
	CALM,
	FOLLOWING,
	ATTACKING,
}


public class Person : MonoBehaviour {
    [SerializeField] private Rigidbody2D m_rb;
    [SerializeField] private SpriteRenderer m_spriteRenderer;
	[SerializeField] private LayerMask m_enemyLayer;

    public float MoveSpeed => m_moveSpeed;
	[SerializeField] private float m_moveSpeed = 5f;
    [SerializeField] private int m_damageAttack = 10;
    [SerializeField] private float m_attackSpeed = 1f;
    [SerializeField] private float m_attackRange = 0.2f;

    private float m_attackTimer = 0f;
    private bool m_attackOnCooldown = false;

    public PersonState personState = PersonState.CALM;

    public void Start() {
	    SwitchState(PersonState.FOLLOWING);
    }

    public void Move(Vector3 direction) {
	    m_rb.linearVelocity = direction * MoveSpeed;
    }


    public void SwitchState(PersonState state) {
	    switch (state) {
		    case PersonState.CALM:
			    m_spriteRenderer.color = Color.white;
			    break;

		    case PersonState.FOLLOWING:
			    m_spriteRenderer.color = Color.blue;
			    break;

		    case PersonState.ATTACKING:
			    m_spriteRenderer.color = Color.red;
			    break;

	    }
	    personState = state;
    }

    private void FixedUpdate() {
	    if (personState == PersonState.ATTACKING) {
		    Attack();
	    }

	    if (m_attackTimer >= 0) {
		    m_attackTimer -= Time.fixedDeltaTime;
		    if (m_attackTimer <= 0) {
			    m_attackOnCooldown = false;
		    }
	    }

    }


    private void Attack() {
	    Debug.Log("Attack");
	    if (m_attackOnCooldown) {
		    return;
	    }

	    var collider = Physics2D.OverlapCircle(transform.position, m_attackRange, m_enemyLayer);

	    if (collider != null) {
		    if (collider.gameObject.TryGetComponent<BreakableObject>(out BreakableObject breakableObject)) {
			    breakableObject.TakeDamage(m_damageAttack);
			    m_attackTimer = m_attackSpeed;
			    m_attackOnCooldown = true;
		    }
	    }
    }


}
