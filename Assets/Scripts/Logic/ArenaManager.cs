using System;
using System.Collections.Generic;
using Enemy;
using Logic;
using UnityEngine;
using UnityEngine.UIElements;
using Button = UnityEngine.UI.Button;
using Random = UnityEngine.Random;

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

	// Private bools
	private bool challengeStarted;
	private bool challengeCompleted;

	// Private component references
	private Button startButton;

	private void Awake() {
		startButton = FindAnyObjectByType<Button>();
	}

	private void Start() {
		startButton.onClick.AddListener(StartChallenge);
	}

	private void Update() {
		if (FindAnyObjectByType<EnemyHealth>() || !challengeStarted) return;
		challengeCompleted = true;
		GameManager.Instance.GameData.challengesCompleted++;
		GameManager.Instance.roomsUntilChallenge = 4;
		GameManager.Instance.LoadRoom();
	}
	
	private void StartChallenge() {
		startButton.gameObject.SetActive(false);
		challengeStarted = true;
		SpawnEnemies();
	}

	private void SpawnEnemies() {
		var chosenFlyingEnemyPositions = new List<Transform>();
		for (var i = 0; i < 2; i++) {
			chosenFlyingEnemyPositions.Add(
			                               flyingEnemySpawnPositions[Random.Range(0, flyingEnemySpawnPositions.Length)]
				                               .transform);
			while (true) {
				if (i == 1 && chosenFlyingEnemyPositions[i].transform.position ==
				    chosenFlyingEnemyPositions[0].transform.position) {
					chosenFlyingEnemyPositions[i] =
						flyingEnemySpawnPositions[Random.Range(0, flyingEnemySpawnPositions.Length)].transform;
				} else {
					break;
				}
			}
		}

		foreach (var position in chosenFlyingEnemyPositions) {
			var chosenFlyingEnemy = flyingEnemies[Random.Range(0, flyingEnemies.Length)];
			var spawnedFlyingEnemy =
				Instantiate(chosenFlyingEnemy, position.position, Quaternion.identity);
			spawnedFlyingEnemy.GetComponent<EnemyHealth>().currentEnemyHealth *= currentEnemyHealthMultiplier;
		}
	}
}