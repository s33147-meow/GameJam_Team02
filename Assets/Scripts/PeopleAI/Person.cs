using LitMotion;
using UnityEngine;


public enum PersonState {
	CALM,
	FOLLOWING,
	ATTACKING,
}


public class Person : MonoBehaviour {


	public LayerMask enemy_layer;

	[Header("Stats")]
	[SerializeField] private float moveSpeed = 5f;
    public  float MoveSpeed => moveSpeed;

    [SerializeField] private int damageAttack = 10;
    [SerializeField] private float attackSpeed = 1f;
    [SerializeField] private float attackRange = 0.2f;

    private float attackTimer = 0f;

    private bool m_attackOnCooldown = false;



    [SerializeField] private SpriteRenderer spriteRenderer;



    public PersonState personState = PersonState.CALM;

    [SerializeField] private Rigidbody2D mRigidBody;

    public void Start() {
	    SwitchState(PersonState.FOLLOWING);
	    
    }

    public void Move(Vector3 direction)
    {
	    mRigidBody.linearVelocity = direction * MoveSpeed;
    }


    public void SwitchState(PersonState state)
    {
	    switch (state) {

		    case PersonState.CALM:
			    spriteRenderer.color = Color.white;
			    break;
		    case PersonState.FOLLOWING:
			    spriteRenderer.color = Color.blue;
			    break;

		    case PersonState.ATTACKING:
			    spriteRenderer.color = Color.red;
			    break;

	    }


	    personState = state;

    }

    private void FixedUpdate() {
	    if (personState == PersonState.ATTACKING) {
		    Attack();
	    }

	    if (attackTimer >= 0)
	    {
		    attackTimer -= Time.fixedDeltaTime;
		    if (attackTimer <= 0) {
			    m_attackOnCooldown = false;
		    }
	    }

    }


    private void Attack()
    {
	    Debug.Log("Attack");
	    if (m_attackOnCooldown) {
		    return;
	    }
	    mRigidBody.linearVelocity = Vector2.zero;


	    Collider2D collider = Physics2D.OverlapCircle(transform.position, attackRange,enemy_layer);

	    if (collider != null) {

		    if (collider.gameObject.TryGetComponent<BreakableObject>(out BreakableObject breakableObject)) {
			    breakableObject.TakeDamage(damageAttack);



			    attackTimer = attackSpeed;
			    m_attackOnCooldown = true;


		    }
	    }
    }


}
