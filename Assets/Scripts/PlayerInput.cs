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
	private InputAction m_commandUp;
	public UnityEvent eventCommandUp;
	private InputAction m_commandDown;
	public UnityEvent eventCommandDown;
	private InputAction m_commandRight;
	public UnityEvent eventCommandRight;


	private void Start()
	{
		m_moveInput = m_inputActionAsset["Move"];

		m_commandLeft = m_inputActionAsset["CommandLeft"];
		m_commandUp = m_inputActionAsset["CommandUp"];
		m_commandDown = m_inputActionAsset["CommandDown"];
		m_commandRight = m_inputActionAsset["CommandRight"];
	}

	private void Update()
	{
		m_movementVector = m_moveInput.ReadValue<Vector2>();

		if (m_commandLeft.WasPressedThisFrame())
		{
			eventCommandLeft.Invoke();
			//UnityEngine.Debug.Log("H");
		}
		if (m_commandUp.WasPressedThisFrame())
		{
			eventCommandUp.Invoke();
			//UnityEngine.Debug.Log("U");
		}
		if (m_commandDown.WasPressedThisFrame())
		{
			eventCommandDown.Invoke();
			//UnityEngine.Debug.Log("J");
		}
		if (m_commandRight.WasPressedThisFrame())
		{
			eventCommandRight.Invoke();
			//UnityEngine.Debug.Log("K");
		}

	}
}
