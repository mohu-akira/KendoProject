using UnityEngine;

public class AttackColl : Singleton<AttackColl>
{ 
	[SerializeField] private Collider attackCollider;
	[SerializeField] private Collider cannotGuardCollider;

	void OnColliderAttack()
	{
		attackCollider.enabled = true;
	}

	void OffColliderAttack()
	{
		attackCollider.enabled = false;
	}

	void OnCannotGuardCollider()
	{
		cannotGuardCollider.enabled = true;
	}
	
	void OffCannotGuardCollider()
	{
		cannotGuardCollider.enabled = false;
	}

}
