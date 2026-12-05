using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    [SerializeField] private InputActionAsset m_inputActionAsset;
    public Rigidbody2D player_DELETE;

    [Header("Player Movement")]
    private InputAction m_moveInput;

    private Vector2 movementVector;

    [SerializeField] private float m_moveSpeed;

    void Start()
    {
        //m_inputActionAsset = new InputSystem_Actions();
        m_moveInput = m_inputActionAsset["Move"];
    }

    void Update()
    {
       movementVector = m_moveInput.ReadValue<Vector2>();
    }

    void FixedUpdate(){
        player_DELETE.linearVelocity = new Vector2(movementVector.x * m_moveSpeed, movementVector.y * m_moveSpeed);
    }
}
