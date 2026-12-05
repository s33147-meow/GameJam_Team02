using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;
using System.Diagnostics;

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


    void Start()
    {
        m_moveInput = m_inputActionAsset["Move"];
        m_commandLeft = m_inputActionAsset["CommandLeft"];

    }

    void Update()
    {
       m_movementVector = m_moveInput.ReadValue<Vector2>();

        if(m_commandLeft.WasPressedThisFrame()){
            eventCommandLeft.Invoke();
            UnityEngine.Debug.Log("H");
        }

    }

}
