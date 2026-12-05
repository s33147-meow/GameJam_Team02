using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    [SerializeField] private InputActionAsset m_inputActionAsset;

    [Header("Player Movement")]
    private InputAction m_moveInput;

    private Vector2 m_movementVector;
    public Vector2 MovementVector => m_movementVector;

    void Start()
    {
        m_moveInput = m_inputActionAsset["Move"];

    }

    void Update()
    {
       m_movementVector = m_moveInput.ReadValue<Vector2>();
    }

}
