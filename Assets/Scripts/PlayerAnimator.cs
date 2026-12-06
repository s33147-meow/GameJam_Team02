using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{




    [SerializeField] private Animator m_playerAnimator;

    [SerializeField] private Player player;
    [SerializeField] private SpriteRenderer m_spriteRenderer;


    bool m_isWalking => player.PlayerRigidbody.linearVelocity.magnitude > 0;





    private void Update() {
	    m_playerAnimator.SetBool("isWalking", m_isWalking);
	   // m_spriteRenderer.localScale = new Vector3(player.PlayerRigidbody.velocity.x, player.PlayerRigidbody.velocity.y, 1);
    }






}

