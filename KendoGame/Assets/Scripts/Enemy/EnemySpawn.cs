using System.Collections.Generic;
using System.Diagnostics.Tracing;
using UnityEngine;

public class EnemySpawn : Singleton<EnemySpawn>
{
	[SerializeField] private Transform playerTransform;
	[SerializeField] EnemyData enemydata;
	[SerializeField] private List<Transform> spawnArea;
	[SerializeField] private GameObject indicatorPrefab;
	[SerializeField] private Transform indicatorCanvas;
	private int currentWaveIndex = 0;
	private int areaIndex;
	private Transform spawnPosition;
	private WaveState selectWaveData;
	private int waveEnemyIndex;
	private int enemyIndex;
	private EnemyState selectEnemyData;
	private int enemyCount;
	public int killsCount = 0;

	void Update()
	{
		areaIndex = Random.Range(0, spawnArea.Count);
		spawnPosition = spawnArea[areaIndex];

		if(currentWaveIndex >= enemydata.Waves.Count)
			return;

		//ランダムにデータを選ぶ
		//int index = Random.Range(0, enemydata.Enemys.Count);
		//０番からウェーブデータを取ってくる
		//ウェーブのデータ
		selectWaveData = enemydata.Waves[currentWaveIndex];
	
		//WaveStateのspawnEnemyの中からランダムに取得（番号を取得）
		waveEnemyIndex = Random.Range(0, selectWaveData.spawnEnemys.Count);
		//ランダムに選ばれた番号に対応した、spawnEnemysのデータを取得（データを取得）
		enemyIndex = selectWaveData.spawnEnemys[waveEnemyIndex];
		//敵のデータ[選ばれたspawnEnemys（Int型）]
		selectEnemyData = enemydata.Enemys[enemyIndex];

		enemyCount = GameObject.FindGameObjectsWithTag("Enemy").Length;
		
		//キルカウントが各ウェーブの設定値に達したら
		//次のウェーブに遷移して、キルカウントを初期化
		if(killsCount >= selectWaveData.killCountToNextWave)
		{
			currentWaveIndex++;
			killsCount = 0;
		}		
		WaveSpawn();
		

	}

	public void ResetWave()
	{
		currentWaveIndex = 0;
	}

	private void WaveSpawn()
	{
		if(enemyCount <= selectWaveData.stageMaxEnemy)
		{
			//選ばれたデータの敵のプレファブを持ってきて
			//生成してスポーンエリアにスポーンさせる
			GameObject enemy = Instantiate(selectEnemyData.enemyPrefab, spawnPosition.position, Quaternion.identity);
			//インジケーターのUIを生成
			GameObject indicator = Instantiate(indicatorPrefab, indicatorCanvas);
			//OffScreenIndicatorのターゲットを設定
			OffScreenIndicator offScreenIndicator = indicator.GetComponent<OffScreenIndicator>();
			offScreenIndicator.SetTarget(enemy.transform);

			//選ばれたデータを渡す
			enemy.GetComponent<EnemyAI>().EnemyDataSet(selectEnemyData);
			enemy.GetComponent<AttackHit>().EnemyScoreSet(selectEnemyData);
			EnemyAI ai = enemy.GetComponent<EnemyAI>();
			ai.SetTarget(playerTransform.gameObject);
		}
	}


}
