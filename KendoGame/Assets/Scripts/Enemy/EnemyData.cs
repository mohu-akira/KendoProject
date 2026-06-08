using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class EnemyState
{
	public string enemyType;		//敵のタイプ
	public string attackType;		//敵の攻撃タイプ
	public string weekType;			//弱点のタイプ
	public float moveSpeed;			//移動速度
	public GameObject enemyPrefab;  //敵のプレファブ
	public int score;				//敵のスコア
}

[Serializable]
public class WaveState
{
	public string waveName;					//ウェーブの名前
	public List<int> spawnEnemys;	//現在のウェーブで出現する敵
	public int killCountToNextWave;			//次のウェーブに進むために必要なキル数
	public int stageMaxEnemy;				//ステージに出現可能な最大数
}

[CreateAssetMenu(menuName ="ScriptableObject/EnemyData",fileName ="EnemyData")]
public class EnemyData : ScriptableObject
{
	public List<EnemyState> Enemys;
	public List<WaveState> Waves;
}
