using System;
using System.Linq;
using Enemy;
using Logic;
using Microsoft.Unity.VisualStudio.Editor;
using Player;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace Room {
	public class RoomController : MonoBehaviour {
		public static RoomController Instance;

		[SerializeField] private RoomConfigurations roomConfigurations;

		[SerializeField] private TextMeshProUGUI roomName;
		[SerializeField] private TextMeshProUGUI roomDescription;
		[SerializeField] private RawImage        roomIcon;

		[Header("Refs")]
		public RoomConfigurationData selectedRoomConfiguration;
		public RoomRefs selectedRoomRefs;

		private void Awake() {
			selectedRoomConfiguration = roomConfigurations.Data[Random.Range(0, roomConfigurations.Data.Length)];
			Debug.Log($"Selected room configuration: {selectedRoomConfiguration.difficulty}");
			roomName.text        = selectedRoomConfiguration.name;
			roomDescription.text = selectedRoomConfiguration.description;
			roomIcon.texture     = selectedRoomConfiguration.roomIcon;

			if (Instance != null && Instance != this) {
				Destroy(gameObject);
				return;
			}

			Instance = this;
		}

		private void Start() {
			/*var levelGameObject = Instantiate(selectedRoomConfiguration.levelPrefab, new Vector3(0, 0, 0),
			                                  Quaternion.identity);
			selectedRoomRefs = levelGameObject.GetComponent<RoomRefs>();

			GameUIManager.Instance.ShowBanner(selectedRoomConfiguration.name, 1f);

			PlayerController.Instance.transform.position = selectedRoomRefs.playerSpawnPoint.transform.position;
			GameManager.Instance.roomTimeLeft            = selectedRoomConfiguration.secondLimit;*/
		}

		public void OnRoomReroll() {
			selectedRoomConfiguration = roomConfigurations.Data[Random.Range(0, roomConfigurations.Data.Length)];
			Debug.Log($"Selected room configuration: {selectedRoomConfiguration.difficulty}");

			roomName.text        = selectedRoomConfiguration.name;
			roomDescription.text = selectedRoomConfiguration.description;
			roomIcon.texture     = selectedRoomConfiguration.roomIcon;
		}

		public void OnStartGame() {
			var levelGameObject = Instantiate(selectedRoomConfiguration.levelPrefab, new Vector3(0, 0, 0),
			                                  Quaternion.identity);
			selectedRoomRefs = levelGameObject.GetComponent<RoomRefs>();

			GameUIManager.Instance.ShowBanner(selectedRoomConfiguration.name, 1f);

			PlayerController.Instance.transform.position = selectedRoomRefs.playerSpawnPoint.transform.position;
			GameManager.Instance.roomTimeLeft            = selectedRoomConfiguration.secondLimit;
		}

		public void OnEnemyDeath() {
			if (FindObjectsByType<EnemyHealth>().All(enemy => enemy.IsDead)) {
				selectedRoomRefs.roomDoor.UnlockDoor();
				GameManager.Instance.GameData.FinishRoom(selectedRoomConfiguration,
				                                         selectedRoomConfiguration.secondLimit -
				                                         GameManager.Instance.roomTimeLeft);
				GameUIManager.Instance.ShowBanner("VICTORY");
				Debug.Log(JsonUtility.ToJson(GameManager.Instance.GameData.GetStats()));
			}
		}
	}
}