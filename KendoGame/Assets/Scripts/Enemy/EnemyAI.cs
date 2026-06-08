using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.AI;

public enum State1
{
	Chase,
	Attack
}

public class EnemyAI : MonoBehaviour
{
	private Animator animator;
	private NavMeshAgent agent;
	private GameObject target;
	private State1 currentState;

	[SerializeField]private float attackDistance = 2.0f;
	[SerializeField] private float attackInterval = 2.0f;

	private float nextAttackTime;
	[SerializeField] private float speed = 4.0f;

	private EnemyState data;
	private Vector3 vec;

	private bool isFung = false;						//牙突中かどうかの判定用フラグ
	[SerializeField] private float fungSpeed = 10f;
	/*private bool hasRotated = false;*/                    //プレイヤーに向いたかどうかの判定フラグ
	private bool isAttacking = false;					//攻撃中かどうかの判定フラグ


	void Awake()
	{
		animator = GetComponent<Animator>();
	}

	public void EnemyDataSet(EnemyState enemy)
	{
		data = enemy;
	}

	void Start()
	{
		agent = GetComponent<NavMeshAgent>();
		if(target == null)
		{
			target = GameObject.FindGameObjectWithTag("Player");
		}

	}

	void Update()
	{
		//ゲームオーバーなら動きを停止
		if(MyCharacter_State.Instance.isGameOver)
		{
			animator.SetFloat("Speed",0f);
			agent.speed = 0f;
			return;
		}
		//牙突の移動処理
		if(isFung)
		{
			agent.Move(transform.forward * fungSpeed * Time.deltaTime);
		}
		//攻撃中は遷移しない
		if(isAttacking)
			return;

		switch(currentState)
		{
			case State1.Chase:
				Chase();
				break;
			case State1.Attack:
				Attack();
				break;
		}
	}

	

	//追いかける処理
	void Chase()
	{
		vec = target.transform.position - transform.position;

		if(data.enemyType == "Normal2")
		{
			agent.speed = data.moveSpeed;
			attackDistance = 6.0f;
		}
		if(data.enemyType == "Normal1")
		{
			agent.speed = data.moveSpeed;
		}
		if(data.enemyType == "Normal3")
		{
			agent.speed = data.moveSpeed;
		}
		if(data.enemyType == "Big")
		{
			agent.speed = data.moveSpeed;
			attackDistance = 4.0f;
		}
		if(data.enemyType == "Small")
		{
			agent.speed = data.moveSpeed;
		}
		if(data.enemyType == "Fung")
		{
			agent.speed = data.moveSpeed;
			attackDistance = 10f;
		}
		animator.SetFloat("Speed", agent.speed);
		//プレイヤーを追いかける
		agent.destination = target.transform.position;


		if(vec.magnitude <= attackDistance)
		{
			
			currentState = State1.Attack;
		}
		
	}

	//攻撃処理
	void Attack()
	{
		Debug.Log("Attack");
		vec = target.transform.position - transform.position;

		vec.y = 0;


		if(vec.magnitude >= attackDistance)
		{
			currentState = State1.Chase;
			return;
		}
		//インターバルで連続攻撃できないようにする
		if(Time.time < nextAttackTime)
		{
			return;
		}

		if(vec != Vector3.zero || !isFung)
		{
			transform.rotation = Quaternion.LookRotation(vec);

		}

		if(data.attackType == "ThrustAttack")
		{
			animator.SetTrigger("ThrustAttack");
		}
		else if(data.attackType == "MenAttack")
		{
			animator.SetTrigger("MenAttack");
		}
		else if(data.attackType == "DouAttack")
		{
			Debug.Log("Dou");
			animator.SetTrigger("DouAttack");
		}
		else if(data.attackType == "FungAttack")
		{
			animator.SetTrigger("FungAttack");
		}
		nextAttackTime = Time.time + attackInterval;
	}

	public void SetTarget(GameObject newTarget)
	{
		target = newTarget;
	}

	public void Fung()
	{
		isFung = true;
		agent.isStopped = true;
	}

	public void FungEnd()
	{
		isFung = false;
		agent.isStopped = false;
	}

	public　void isAttackingTrue()
	{
		Debug.Log("isAttacking : true");
		isAttacking = true;
	}
	public void isAttackingFalse()
	{
		Debug.Log("isAttacking : false");
		isAttacking = false;
	}

}
  