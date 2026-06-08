using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.AI;

public class AttackHit : MonoBehaviour
{
	private bool attackFlg = false;
	private TMP_Text scoreUpText;
	private Animator animator;
	private NavMeshAgent agent;
	private EnemyState data;
	

	void Start()
	{
		animator = GetComponent<Animator>();
		scoreUpText = GameObject.Find("ScoreUpText").GetComponent<TMP_Text>();
		scoreUpText.enabled = false;
		agent = GetComponent<NavMeshAgent>();
	}

	public void EnemyScoreSet(EnemyState enemy)
	{
		data = enemy;
	}


	private void OnTriggerEnter(Collider other)
	{
		if(!attackFlg&&other.CompareTag("MenAttack"))
		{
			AudioPlay.Instance.SoundEffectPlaying(AudioPlay.Instance.audio[1]);
			attackFlg = true;
			//当たった座標にエフェクト再生
			EffectManager.Instance.Play(EffectManager.EffectType.AttackHit, other.transform.position);
			
			ScoreManager.Instance.AddScore(data.score,1);
			EnemySpawn.Instance.killsCount++;
			//攻撃やられのアニメーションを再生
			animator.Play("DETH");
			//死んだ後についてこないようにする。AIの停止
			agent.velocity = Vector3.zero;
			agent.isStopped = true;
			//コルーチンで敵が消えるまでを遅らせる
			StartCoroutine(ScoreUp());
			Debug.Log("敵を倒した");

		}
	}

	IEnumerator ScoreUp()
	{
		scoreUpText.enabled = true;
		scoreUpText.text = "+" + data.score;
		yield return new WaitForSeconds(0.8f);
		scoreUpText.enabled = false;
		
		Destroy(gameObject);
	}
}
