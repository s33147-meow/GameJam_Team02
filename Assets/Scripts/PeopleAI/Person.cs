using UnityEngine;

public enum PersonState {
	CALM,
	FOLLOWING,
	ATTACKING,
}


public class Person : MonoBehaviour {

	[SerializeField] private float moveSpeed = 5f;
    public  float MoveSpeed => moveSpeed;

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


}
