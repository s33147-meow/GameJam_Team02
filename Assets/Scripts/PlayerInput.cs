using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;

public class PlayerInput : MonoBehaviour
{
    [SerializeField] private InputActionAsset m_inputActionAsset;

    [Header("Player Movement")]
    private InputAction m_moveInput;

    private Vector2 m_movementVector;
    public Vector2 MovementVector => m_movementVector;

    [Header("Commands")]
    private InputAction m_commandLeft;
    public UnityEvent eventCommandLeft;


    private void Start()
    {
        m_moveInput = m_inputActionAsset["Move"];
        m_commandLeft = m_inputActionAsset["CommandLeft"];
    }

    private void Update()
    {
        m_movementVector = m_moveInput.ReadValue<Vector2>();

        if (m_commandLeft.WasPressedThisFrame())
        {
            eventCommandLeft.Invoke();
            UnityEngine.Debug.Log("H");
        }

    }
}
