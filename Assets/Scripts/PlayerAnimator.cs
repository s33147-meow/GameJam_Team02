using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{




    [SerializeField] private Animator m_playerAnimator;

    [SerializeField] private Player player;
    [SerializeField] private SpriteRenderer m_spriteRenderer;





    bool m_isWalking => player.PlayerRigidbody.linearVelocity.magnitude > 0;





    private void Update() {
	    m_playerAnimator.SetBool("isWalking", m_isWalking);
	    m_spriteRenderer.transform.localScale = new Vector3(1 * Mathf.Sign(player.PlayerRigidbody.linearVelocity.x), 1, 1);
    }

    public void HitAPose(int pose)
    {
	    m_playerAnimator.SetTrigger(("pose_"+pose));
    }




}

