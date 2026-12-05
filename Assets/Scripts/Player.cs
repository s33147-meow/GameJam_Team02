using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    private PlayerInput m_playerInput;
    [Header("Movement")]
    [SerializeField] private float m_moveSpeed;
    [SerializeField] private Rigidbody2D m_playerRigidbody;

    void Start()
    {
       m_playerRigidbody.gravityScale = 0;
       m_playerInput = Game.Instance.PlayerInput;
    }
    
    void Update()
    {
        
    }

    void FixedUpdate(){
        m_playerRigidbody.linearVelocity = new Vector2(
            m_playerInput.MovementVector.x * m_moveSpeed,
            m_playerInput.MovementVector.y * m_moveSpeed);
    }
}
