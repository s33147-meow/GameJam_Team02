using SaintsField.Playa;
using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
	[Header("Objects")]
    [SerializeField] private Camera m_camera;
    [SerializeField] private GameObject m_playerObject;

    [Header("Follow Speed")]
    [SerializeField] private float m_initialFollowSpeed;
    [SerializeField] private float m_maxFollowSpeed;
    [SerializeField] private float m_currFollowSpeed;

    [Header("LookAhead")]
    [SerializeField] private float m_lookAheadModifier;
	private Vector3 m_targetPos;

	[SerializeField] private float m_maxAccelerationTime;
	[ShowInInspector] private float m_timeFollowing;

    void Update()
    {
	    var playerPos = m_playerObject.transform.position;
	    m_targetPos = new Vector3(playerPos.x, playerPos.y, m_camera.gameObject.transform.position.z);

	    m_targetPos.x += Game.PlayerInput.MovementVector.x * m_lookAheadModifier;
	    m_targetPos.y += Game.PlayerInput.MovementVector.y * m_lookAheadModifier;

	    if (Game.PlayerInput.MovementVector == Vector2.zero) {
		    m_timeFollowing = 0;
	    } else if(m_timeFollowing < m_maxAccelerationTime) {
		    m_timeFollowing += Time.deltaTime;
	    }
	    m_currFollowSpeed = Mathf.Lerp(m_initialFollowSpeed, m_maxFollowSpeed, m_timeFollowing/m_maxAccelerationTime);
    }
    void FixedUpdate() {
	    m_camera.gameObject.transform.position = Vector3.Lerp(m_camera.gameObject.transform.position, m_targetPos, Time.deltaTime * m_currFollowSpeed);

    }
}
