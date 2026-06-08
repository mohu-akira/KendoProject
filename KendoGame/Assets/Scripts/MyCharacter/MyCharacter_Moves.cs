using UnityEngine;

public class MyCharacter_Moves : Singleton<MyCharacter_Moves>
{
    [SerializeField] private float moveSpeed = 5.0f;
    private Rigidbody rb;
	private Vector2 moveinput;
	private Animator animator;
	public bool isGuard;
	public bool isGuardHitting = false;
	private bool isAttacking = false;

	private void Start()
	{
		rb = GetComponent<Rigidbody>();
		animator = GetComponent<Animator>();
		
	}

	void Update()
	{
		if(MyCharacter_State.Instance.isGameOver)
		{
			moveSpeed = 0f;
			return;
		}
			

        if(InputManager.Instance.IsTrigger(InputManager.BtnType.Attack_Men))
        {
			if(isGuardHitting)
				return;
            Debug.Log("Attack_Men");
			OnAttack_MEN();
        }
		if(InputManager.Instance.IsTrigger(InputManager.BtnType.Attack_DOU))
		{
			if(isGuardHitting)
				return;
			Debug.Log("Attack_DOU");
			OnAttack_DOU ();
		}

		
		//ガードヒットのフラグがオンの時はガードは無効
		if(isGuardHitting)
		{
			isGuard = false;
			animator.SetBool("Guard_MEN", false);
		}
		//ガードヒットしていなければガードしてもいい
		else if(InputManager.Instance.IsPressed(InputManager.BtnType.Guard))
		{
			if(isAttacking)
				return;
			isGuard = true;
			if(!animator.GetBool("Guard_MEN"))
			{
			animator.SetBool("Guard_MEN", true);
			}
		}
		else
		{
			isGuard = false;
			animator.SetBool("Guard_MEN", false);
		}




		moveinput = InputManager.Instance.GetStick(InputManager.BtnType.Move);
	}

	private void FixedUpdate()
	{
		//前後左右の移動処理
		if(rb != null)
		{

			//前後左右の入力
			//normalizedで正規化して斜め移動が早くならないようにする
			Vector3 direction = (transform.forward * moveinput.y + transform.right * moveinput.x).normalized;
			//方向ベクトル×スピード　＝　移動量
			Vector3 horizontalVelocity = direction * moveSpeed;
			//XとZは計算した速度。YはRigidBodyを使う
			rb.linearVelocity = new Vector3(horizontalVelocity.x, rb.linearVelocity.y, horizontalVelocity.z);
		}
	}


	void OnAttack_MEN()
	{
		if(isAttacking)
			return;
		if(animator != null)
		{
			if(InputManager.Instance.IsPressed(InputManager.BtnType.Guard))
				return;
			Debug.Log("攻撃");
			// 現在のアニメーションが "Attack" かチェック
			bool isPlayingAttack = animator.GetCurrentAnimatorStateInfo(0).IsName("Attack_MEN");

			// 次に移ろうとしているアニメーションが "Attack" かチェック（遷移中のガード）
			bool isTransitioningToAttack = animator.GetNextAnimatorStateInfo(0).IsName("Attack_MEN");


			//攻撃中ならなにもしない
			//攻撃モーション中にボタンを押して意図しない連打を防ぐ、予約をしない
			if(isPlayingAttack || isTransitioningToAttack)
			{
				
				return;
			}
			animator.SetTrigger("Attack_MEN");
			isAttacking = true;
		}
	}

	void OnAttack_DOU()
	{
		if(isAttacking)
			return;
		if(animator != null)
		{
			if(InputManager.Instance.IsPressed(InputManager.BtnType.Guard))
				return;

				Debug.Log("攻撃");
			// 現在のアニメーションが "Attack" かチェック
			bool isPlayingAttack = animator.GetCurrentAnimatorStateInfo(0).IsName("Attack_DOU");

			// 次に移ろうとしているアニメーションが "Attack" かチェック（遷移中のガード）
			bool isTransitioningToAttack = animator.GetNextAnimatorStateInfo(0).IsName("Attack_DOU");


			//攻撃中ならなにもしない
			//攻撃モーション中にボタンを押して意図しない連打を防ぐ、予約をしない
			if(isPlayingAttack || isTransitioningToAttack)
			{
				
				return;
			}
			animator.SetTrigger("Attack_DOU");
			isAttacking = true;
		}
	}

	//アニメーションの終わりにガードヒットのフラグをFalseにする
	public void OnGuardHitEnd()
	{
		isGuardHitting = false;
	}

	public void OnAttackEnd()
	{
		Debug.Log("AttackReset");
		isAttacking = false;
	}

}
