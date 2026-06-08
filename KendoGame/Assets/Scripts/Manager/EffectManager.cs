using UnityEngine;
using UnityEngine.Pool;
using System.Collections.Generic;

public class EffectManager : Singleton<EffectManager>
{
	
	public enum EffectType
	{
		//攻撃ヒットエフェクト
		AttackHit,
		//ガード成功時エフェクト
		Guard
	}

	[System.Serializable]
	public class EffectSetting
	{
		//エフェクトのタイプ
		public EffectType type;
		//プレファブの指定
		public ParticleSystem prefab;
	}
	//リスト
	[SerializeField] private List<EffectSetting> effectSettings;

	private Dictionary<EffectType, IObjectPool<ParticleSystem>> poolDict = new();

	void Awake()
	{
		//オブジェクトプール
		foreach(var setting in effectSettings)
		{
			if(setting.prefab == null)
				continue;
			poolDict[setting.type] = new ObjectPool<ParticleSystem>(
				createFunc: () => Instantiate(setting.prefab, transform),
			actionOnGet: (e) => e.gameObject.SetActive(true),				//オブジェクトプールから取り出す
			actionOnRelease: (e) => e.gameObject.SetActive(false),			//返す、戻す
			actionOnDestroy: (e) => Destroy(e.gameObject),					//最大の値を超えたときは消す
			defaultCapacity: 2,												//デフォルトの容量
			maxSize: 15														//最大値
			);
		}
	}

	//エフェクト再生用関数
	//（エフェクトタイプを指定、エフェクトを発生させる場所の指定）
	public void Play(EffectType type,Vector3 position)
	{
		if(!poolDict.ContainsKey(type))
			return;
		var effect = poolDict[type].Get();
		effect.transform.position = position;
		effect.Play();
		StartCoroutine(ReturnToPool(type, effect));
	}

	//エフェクト再生の初めから終わりまでの感覚を少し開ける
	private System.Collections.IEnumerator ReturnToPool(EffectType type,ParticleSystem effect)
	{
		yield return new WaitForSeconds(effect.main.duration);
		poolDict[type].Release(effect);
	}

}
