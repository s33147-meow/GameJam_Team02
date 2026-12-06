using UnityEngine;
using UnityEngine.InputSystem;

public class ParallaxMenu : MonoBehaviour {
	[SerializeField] private float offsetMultiplier = 1;
	[SerializeField] private float smoothTime = 0.3f;


	private Vector2 startPosition;
	private Vector3 velocity;

	public void Start() {
		startPosition = transform.position;

	}
	public void Update()
	{
		Vector2 offset = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
		transform.position = Vector3.SmoothDamp(transform.position, startPosition + (offset * offsetMultiplier), ref velocity, smoothTime);
	}



}
