using System.Collections.Generic;
using SaintsField;
using SaintsField.Playa;
using UnityEngine;

public class UnitController : MonoBehaviour {
	public enum HordeState {
		Following,
		Attacking
	}

	private bool m_enableDrain = false;

	[SerializeField] private GridController m_gridController;
	[SerializeField] private List<Person> m_peopleUnderControl = new List<Person>();
	[SerializeField, ReadOnly] private HordeState m_state;
	[SerializeField] private float m_rebuildInterval;
	private float m_untilNextRebuild;
	public GridDebug s;

	[SerializeField] private GameObject m_endScreen;

	[SerializeField, ReadOnly] private BreakableObject m_attacked;

	[LayoutStart("Attack", ELayout.TitleBox)]
	[SerializeField] private float m_attackTime;
	[SerializeField] private int m_damageBase;
	[SerializeField] private int m_damagePerPerson;
	[SerializeField] private float m_damageBaseRate;
	[SerializeField] private AnimationCurve m_damageRatePerPerson;

	[SerializeField] private float m_powerDrain = 1;

	[SerializeField] private float m_power;
	[SerializeField] private float m_minPersonPower = 100;
	[SerializeField] private float m_powerPerUnit = 0.3f;
	[SerializeField] private float m_maxPower;
	public float Power => m_power;

	private Vector2 m_averagePosition;

	[SerializeField] private float m_loseInterestTime = 1;
	private float m_timeSinceLastAttack;

	private int m_lastBeat = -1;


	private void DoUnitMovement() {
		if(m_gridController.CurrentFlowField == null) {
			return;
		}

		m_averagePosition = Vector2.zero;

		foreach (var person in m_peopleUnderControl) {
			var cellBelow = m_gridController.CurrentFlowField.GetCellAtPositionFromWorldPosition(person.transform.position);
			var moveDirection = new Vector3(cellBelow.bestDirection.Vector.x,  cellBelow.bestDirection.Vector.y);
			person.Move(moveDirection);

			m_averagePosition += (Vector2)person.transform.position;
		}

		m_averagePosition /= m_peopleUnderControl.Count;

	}

	private void FixedUpdate() {
		DoUnitMovement();

		if(m_enableDrain)
			m_power -= Time.fixedDeltaTime * m_powerDrain;

		switch(m_state) {
			case HordeState.Following: {
				m_untilNextRebuild -= Time.fixedDeltaTime;

				if(m_untilNextRebuild < 0) {
					SetFollow(Game.Player.transform.position);
					m_untilNextRebuild = m_rebuildInterval;
				}
				Game.MusicManager.m_musicFactor = Mathf.Lerp(Game.MusicManager.m_musicFactor, 0f, Time.deltaTime);
			} break;

			case HordeState.Attacking: {
				Game.MusicManager.m_musicFactor = Mathf.Lerp(Game.MusicManager.m_musicFactor, 1f, Time.deltaTime);
				if(m_attacked != null && !m_attacked.IsDestroyed) {
					if(Vector2.Distance(m_averagePosition, m_attacked.transform.position) < m_attacked.MaxAttackRange * 3f) {
						m_attackTime -= Time.fixedDeltaTime;

						if(Game.BeatManager.CurrentBeat != m_lastBeat) {
							m_attacked.TakeDamage(
								m_damageBase + m_peopleUnderControl.Count * m_damagePerPerson
							);
							m_lastBeat = Game.BeatManager.CurrentBeat;
							m_attackTime = 1f / (m_damageBaseRate * m_damageRatePerPerson.Evaluate(m_peopleUnderControl.Count));
						}
					}

				} else {
					CancelAttack();
				}
			} break;
		}

		if(m_power < m_minPersonPower) {
			m_timeSinceLastAttack += Time.fixedDeltaTime;
		}

		if(m_power <= 0) {
			m_power = 0;

			if(m_peopleUnderControl.Count == 0) {
				m_endScreen.SetActive(true);
			}
		} else {
			m_timeSinceLastAttack = 0;
		}

		if(m_timeSinceLastAttack >= m_loseInterestTime && m_power <= 0) {
			RemoveFromHorde(m_peopleUnderControl[Random.Range(0, m_peopleUnderControl.Count)]);
			m_timeSinceLastAttack = 0;
		}

		Game.PlayerHUD.BeatBar.SetFill(m_power / m_maxPower);
	}

	public void FuelPower(float power) {
		float val = power * m_peopleUnderControl.Count * m_powerPerUnit;
		m_power += val;
		m_power = Mathf.Clamp(m_power, 0, m_maxPower);
		Game.PlayerHUD.BeatBar.SetFill(m_power / m_maxPower);
		Game.PlayerHUD.BeatBar.Bop(val);
	}

	public void AddToHorde(Person person) {
		person.SwitchState(m_state switch {
			HordeState.Attacking => Person.PersonState.Attacking,
			HordeState.Following => Person.PersonState.Following,
			_ => Person.PersonState.Calm
		});

		m_peopleUnderControl.Add(person);
	}

	private void SetState(HordeState state) {
		m_state = state;
	}

	public void RemoveFromHorde(Person person) {
		m_peopleUnderControl.Remove(person);
		person.SwitchState(Person.PersonState.LostInterest);
	}

	public void BeginAttack(BreakableObject target) {
		m_attacked = target;
		SendAttack(target.transform.position);
		SetState(HordeState.Attacking);
	}

	public void CancelAttack() {
		SetState(HordeState.Following);
		m_attacked = null;
	}

	private void SetFollow(Vector2 followPosition) {
		var target = m_gridController.CurrentFlowField.GetCellAtPositionFromWorldPosition(followPosition);

		m_gridController.CurrentFlowField.CreateIntegrationField(target);
		m_gridController.CurrentFlowField.CreateFlowField();

		foreach (var person in m_peopleUnderControl) {
			person.SwitchState(Person.PersonState.Following);
		}

		if(s != null) s.DrawFlowField();
	}

	private void SendAttack(Vector2 attackPosition) {
		var cellToAttack = m_gridController.CurrentFlowField.GetCellAtPositionFromWorldPosition(attackPosition);

		m_gridController.CurrentFlowField.CreateIntegrationField(cellToAttack);
		m_gridController.CurrentFlowField.CreateFlowField();

		foreach (var person in m_peopleUnderControl) {
			person.SwitchState(Person.PersonState.Attacking);
		}

		if(s != null) s.DrawFlowField();
	}

	public void EnableDrain() {
		m_enableDrain = true;
	}
}
