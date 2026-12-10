using UnityEngine;

public class BreakableBarrier : BreakableObject
{
    [SerializeField] private Collider2D m_collider;

    protected override void DestroyObject() {
	    base.DestroyObject();
	    m_collider.enabled = false;
	    Game.UnitController.EnableDrain();
	    gameObject.layer = LayerMask.NameToLayer("Enemy");
    }
}
