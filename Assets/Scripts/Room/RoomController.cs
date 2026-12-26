using System;
using System.Linq;
using Enemy;
using Logic;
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

		[Header("UI Elements")]
		[SerializeField] private GameObject rerollCanvasGameObject;
		[SerializeField] private TextMeshProUGUI roomName;
		[SerializeField] private TextMeshProUGUI roomDescription;
		[SerializeField] private RawImage        roomIcon;
		[SerializeField] private TextMeshProUGUI rerollAmount;
		[SerializeField] private TextMeshProUGUI roomsLeftUntilChallengeAmount;

		private int selectedRoomType; // 0 = combat 1 = parkour 2 = shop 3 = arena

		[Header("Refs")]
		public RoomConfigurationData selectedRoomConfiguration;
		public RoomRefs selectedRoomRefs;


		private void Awake() {
			if (Instance != null && Instance != this) {
				Destroy(gameObject);
				return;
			}

			Instance = this;
		}

		private void Start() {
			if (GameManager.Instance.roomsUntilChallenge == 0) {
				selectedRoomType          = 3;
				selectedRoomConfiguration = roomConfigurations.Data.First(roomData => roomData.type == RoomType.Arena);
			} else
				selectedRoomType = Random.Range(0, 2);


			var roomConfigs = selectedRoomType switch {
				0 => roomConfigurations.Data
				                       .Where(roomData => roomData.type == RoomType.Combat).ToArray(),
				1 => roomConfigurations.Data
				                       .Where(roomData => roomData.type == RoomType.Parkour).ToArray(),
				2 => roomConfigurations.Data
				                       .Where(roomData => roomData.type == RoomType.Shop).ToArray(),
				_ => throw new ArgumentOutOfRangeException()
			};
			selectedRoomConfiguration = roomConfigs[Random.Range(0, roomConfigs.Length)];

			/*selectedRoomConfiguration =
				roomConfigurations.Data
					[Random.Range(0, roomConfigurations.Data.Length - 1)]*/ // make the arena filter better

			roomName.text        = selectedRoomConfiguration.name;
			roomDescription.text = selectedRoomConfiguration.description;
			roomIcon.texture     = selectedRoomConfiguration.roomIcon;
			rerollAmount.text    = GameManager.Instance.rerollAmount.ToString();
			roomsLeftUntilChallengeAmount.text =
				"Rooms left until the challenge: " + GameManager.Instance.roomsUntilChallenge;
			GameUIManager.Instance.uiCanvas.gameObject.SetActive(false);
		}

		public void OnRoomReroll() {
			if (GameManager.Instance.rerollAmount <= 0 || GameManager.Instance.roomsUntilChallenge == 0) return;
			GameManager.Instance.rerollAmount--;

			selectedRoomConfiguration =
				roomConfigurations.Data[Random.Range(0, roomConfigurations.Data.Length - 1)];

			roomName.text        = selectedRoomConfiguration.name;
			roomDescription.text = selectedRoomConfiguration.description;
			roomIcon.texture     = selectedRoomConfiguration.roomIcon;
			rerollAmount.text    = GameManager.Instance.rerollAmount.ToString();
		}

		public void OnStartGame() {
			if (selectedRoomConfiguration.specificUI == null) {
				void OnTransitionComplete() {
					{
						var levelGameObject = Instantiate(selectedRoomConfiguration.levelPrefab, new Vector3(0, 0, 0),
						                                  Quaternion.identity);
						selectedRoomRefs = levelGameObject.GetComponent<RoomRefs>();

						GameUIManager.Instance.ShowBanner(selectedRoomConfiguration.name, 1f);

						PlayerController.Instance.transform.position =
							selectedRoomRefs.playerSpawnPoint.transform.position;
						GameManager.Instance.CurrentRoomConfiguration = selectedRoomConfiguration;
						GameManager.Instance.roomTimeLeft             = selectedRoomConfiguration.secondLimit;

						rerollCanvasGameObject.SetActive(false);

						GameUIManager.Instance.uiCanvas.gameObject.SetActive(true);
						GameUIManager.Instance.UpdateRerollUI();
						GameUIManager.Instance.UpdateParryBarUI();

						if (selectedRoomConfiguration.type != RoomType.Parkour) return;

						selectedRoomRefs.roomDoor.UnlockDoor();
						selectedRoomRefs.roomDoor.OnEnterDoor +=
							() => {
								GameManager.Instance.GameData
								           .FinishRoom(selectedRoomConfiguration,
								                       selectedRoomConfiguration
									                       .secondLimit -
								                       GameManager.Instance
								                                  .roomTimeLeft);
							};
					}
				}

				SceneTransition.Instance.CoverTransition(OnTransitionComplete);
			} else {
				rerollCanvasGameObject.SetActive(false);

				Instantiate(selectedRoomConfiguration.specificManager);
				Instantiate(selectedRoomConfiguration.specificUI);
			}
		}

		public void OnEnemyDeath(Vector3 position) {
			if (!FindObjectsByType<EnemyHealth>().All(enemy => enemy.IsDead)) return;

			CameraManager.Instance.LastKill(position);
			selectedRoomRefs.roomDoor.UnlockDoor();
			GameManager.Instance.GameData.FinishRoom(selectedRoomConfiguration,
			                                         selectedRoomConfiguration.secondLimit -
			                                         GameManager.Instance.roomTimeLeft);
			GameUIManager.Instance.ShowBanner("VICTORY", 0.7f);
		}
	}
}