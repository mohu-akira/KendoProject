using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;


public class EnemyAttackHit : Singleton<EnemyAttackHit>
{

	[SerializeField] private Volume postProccesing;
	private Vignette vignette;
	private Animator anim;
	//重複を許さないコレクション
	private HashSet<GameObject> hitCollider = new HashSet<GameObject>();
	//攻撃してきた敵
	private GameObject guardHitEnemy = null;

	void Start()
	{
		postProccesing.profile.TryGet(out vignette);
		anim = GetComponent<Animator>();
	}

	private void OnTriggerEnter(Collider other)
	{

		
		//登録されたコライダーの場合、ブロックする
		if(other.CompareTag("AttackCollider") && !hitCollider.Contains(other.transform.root.gameObject))
		{
			//当たったコライダーを登録
			hitCollider.Add(other.transform.root.gameObject);
			//ガードヒットしているかつガード中に攻撃してきた敵と同じ
			bool isGuardHitEnemy = MyCharacter_Moves.Instance.isGuardHitting && other.transform.root.gameObject == guardHitEnemy;

			Debug.Log("攻撃ヒット時のisGuard：" + MyCharacter_Moves.Instance.isGuard);
			//ガード中またはガードヒットしているかつガード中に攻撃してきた敵と同じ敵が攻撃してきた場合
			//ガードヒット中に同じ敵からの攻撃は防ぐが、違う敵からの攻撃は受け付ける
			if( MyCharacter_Moves.Instance.isGuard == true || isGuardHitEnemy)
			{
				guardHitEnemy = other.transform.root.gameObject;
				AudioPlay.Instance.SoundEffectPlaying(AudioPlay.Instance.audio[2]);
				//ガードヒットのエフェクトを再生
				EffectManager.Instance.Play(EffectManager.EffectType.Guard, other.transform.position);
				Debug.Log("ガード成功！");
				//MyCharacter＿Movesのガードヒットのフラグをオンにする
				MyCharacter_Moves.Instance.isGuardHitting = true;
				//ガードヒットのアニメーションを再生
				MyCharacter_Moves.Instance.GetComponent<Animator>().SetTrigger("GuardHit");
				guardHitEnemy.GetComponent<Animator>().Play("Hit");
				//ガードが成功したのでダメージは食らわない
				return;
			}
			Debug.Log("Hit");
			TakingDamage();
		}
		else if(other.CompareTag("CannotGuardCollider") && !hitCollider.Contains(other.transform.root.gameObject))
		{
			hitCollider.Add(other.transform.root.gameObject);
			TakingDamage();
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if(other.CompareTag("AttackCollider") || other.CompareTag("CannotGuardCollider"))
		{
			hitCollider.Remove(other.transform.root.gameObject);
		}
	}

	void TakingDamage()
	{
		AudioPlay.Instance.SoundEffectPlaying(AudioPlay.Instance.audio[1]);
		MyCharacter_State.Instance.TakeDamage();
		Debug.Log("NOW HP : " + MyCharacter_State.Instance.hp);
		StartCoroutine("ChangeVignette");
	}

	private IEnumerator ChangeVignette()
	{
		vignette.intensity.value = 1.0f;
		yield return new WaitForSeconds(1f);
		vignette.intensity.value = 0f;
	}
	

}
