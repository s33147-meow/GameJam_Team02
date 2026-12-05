using UnityEngine;

public enum PersonState {
	CALM,
	FOLLOWING,
	ATTACKING,
}


public class Person : MonoBehaviour {
	[SerializeField] private float moveSpeed = 5f;
    public  float MoveSpeed => moveSpeed;

    [SerializeField] private Rigidbody2D mRigidBody;



    public void Move(Vector3 direction)
    {
	    mRigidBody.linearVelocity = direction * MoveSpeed;
    }


}
