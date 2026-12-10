using SaintsField.Playa;
using Unity.Cinemachine;
using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
	[SerializeField] private CinemachineCamera m_camera;
	[SerializeField] private float m_baseSize;
	[SerializeField] private float m_maxSize;
	[SerializeField] private int m_peoplePerUnit;

	[ShowInInspector] private float m_desiredCameraSize;

    void Update() {
	    m_desiredCameraSize = Mathf.Min(m_baseSize + (float)Game.UnitController.HordeSize / m_peoplePerUnit, m_maxSize);
    }

    void FixedUpdate() {
	    m_camera.Lens.OrthographicSize = Mathf.Lerp(m_camera.Lens.OrthographicSize, m_desiredCameraSize, Time.deltaTime);
    }

}
