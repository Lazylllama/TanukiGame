using Logic;
using UnityEngine;

public class ArenaManager : MonoBehaviour {
	[Header("Enemy/SpawnPositions")]
	[SerializeField] private GameObject[] flyingEnemies;
	[SerializeField] private GameObject[] groundedEnemies;
	[SerializeField] private GameObject[] flyingEnemySpawnPositions;
	[SerializeField] private GameObject[] groundedEnemySpawnPositions;

	// Private floats 
	private float enemyHealthMultiplierIncrement;
	private float currentEnemyHealthMultiplier =>
		enemyHealthMultiplierIncrement * GameManager.Instance.GameData.challengesCompleted;

	private void SpawnEnemies() {
		Transform[] chosenFlyingEnemyPositions;
		for (var i = 0; i < 2; i++) {
			/*
			chosenFlyingEnemyPositions[i] =
				flyingEnemySpawnPositions[Random.Range(0, flyingEnemySpawnPositions.Length)];*/
		}
	}
}