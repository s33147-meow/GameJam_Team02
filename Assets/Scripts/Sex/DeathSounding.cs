using UnityEngine;
using Sound;
public class DeathSounding : MonoBehaviour
{
    [SerializeField] private Sex m_deathSound;
	public void soundDeath(){
		m_deathSound.Play(transform.position);
	}
}
