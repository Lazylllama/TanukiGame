using System;
using System.Collections;
using System.Linq;
using Enemy;
using FMODUnity;
using Logic;
using Player;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;
using Button = UnityEngine.UIElements.Button;
using Random = UnityEngine.Random;

namespace Room {
	public class RoomController : MonoBehaviour {
		public static RoomController Instance;

		[Header("Wheel Spin settings")]
		[SerializeField] private float startChangeSpeed;
		[SerializeField] private float wheelSpinningTime;
		[SerializeField] private float uiChangeTime;


		[SerializeField] private RoomConfigurations roomConfigurations;

		[Header("UI Elements")]
		[SerializeField] private GameObject rerollCanvasGameObject;
		[SerializeField] private TextMeshProUGUI roomName;
		[SerializeField] private TextMeshProUGUI roomDescription;
		[SerializeField] private RawImage        roomIcon;
		[SerializeField] private TextMeshProUGUI rerollAmount;
		[SerializeField] private TextMeshProUGUI roomsLeftUntilChallengeAmount;
		[SerializeField] private GameObject skipButton;

		private int selectedRoomType; // 0 = combat 1 = parkour 2 = shop 3 = arena

		[Header("FMOD")]
		[SerializeField] private EventReference spinSoundEffect;

		[Header("Refs")]
		public RoomConfigurationData selectedRoomConfiguration;
		public RoomRefs selectedRoomRefs;

		// Private bools
		private bool isRerolling;
		private bool isStarting;

		//private wheel bool
		private bool isOnCombat = true;
		private bool isOnParkour;
		private bool isOnShop;
		private bool skipWheel;

		// private coroutines 
		private Coroutine wheelSpinningCoroutine;


		private void Awake() {
			if (Instance != null && Instance != this) {
				Destroy(gameObject);
				return;
			}

			Instance = this;
		}

		private void Start() {
			skipButton.SetActive(false);
			GameManager.Instance.isInRoomSelector = true;
			GameManager.Instance.inRoom           = false;
			selectedRoomConfiguration             = GeneratedRoomConfig();

			roomName.text        = selectedRoomConfiguration.name;
			roomDescription.text = selectedRoomConfiguration.description;
			roomIcon.texture     = selectedRoomConfiguration.roomIcon;
			rerollAmount.text    = GameManager.Instance.rerollAmount.ToString();
			roomsLeftUntilChallengeAmount.text =
				"Rooms left until the challenge: " + GameManager.Instance.roomsUntilChallenge;
			GameUIManager.Instance.uiCanvas.gameObject.SetActive(false);
		}

		public void OnRoomReroll() {
			if (GameManager.Instance.rerollAmount <= 0 || GameManager.Instance.roomsUntilChallenge == 0 ||
			    isRerolling                            || isStarting) return;
			GameManager.Instance.rerollAmount--;

			wheelSpinningCoroutine ??= StartCoroutine(SpinWheelEffect());
		}

		public void OnStartGame() {
			if (isRerolling || isStarting) return;
			isStarting                            = true;
			GameManager.Instance.isInRoomSelector = false;
			if (!selectedRoomConfiguration.isShop) {
				void OnTransitionComplete() {
					{
						if (selectedRoomConfiguration.specificUI) {
							Instantiate(selectedRoomConfiguration.specificUI);
						}

						GameManager.Instance.inRoom = true;
						var levelGameObject = Instantiate(selectedRoomConfiguration.levelPrefab, new Vector3(0, 0, 0),
						                                  Quaternion.identity);
						selectedRoomRefs = levelGameObject.GetComponent<RoomRefs>();

						PlayerController.Instance.transform.position =
							selectedRoomRefs.playerSpawnPointStart.transform.position;

						var endPos = selectedRoomRefs.playerSpawnPointEnd.transform.position;

						StartCoroutine(CameraManager.Instance.EnterRoomCoroutine(endPos));

						GameManager.Instance.CurrentRoomConfiguration = selectedRoomConfiguration;
						GameManager.Instance.roomTimeLeft             = selectedRoomConfiguration.secondLimit;

						rerollCanvasGameObject.SetActive(false);

						GameUIManager.Instance.uiCanvas.gameObject.SetActive(true);
						GameUIManager.Instance.UpdateRerollUI();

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


		private IEnumerator SpinWheelEffect() {
			skipButton.SetActive(true);
			var currentWheelSpinningTimer = wheelSpinningTime;
			var uiChangeAmount            = uiChangeTime;
			var currentUiChangeAmount     = 0f;
			isRerolling = true;

			while (currentWheelSpinningTimer > 0) {
				currentWheelSpinningTimer -= Time.deltaTime;
				currentUiChangeAmount     += Time.deltaTime;

				if (currentUiChangeAmount > uiChangeAmount) {
					RuntimeManager.PlayOneShot(spinSoundEffect);
					currentUiChangeAmount =  0;
					uiChangeAmount        += uiChangeTime * 0.75f;
					selectedRoomType      =  NextWheelSpinRoom();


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

					roomName.text        = selectedRoomConfiguration.name;
					roomDescription.text = selectedRoomConfiguration.description;
					roomIcon.texture     = selectedRoomConfiguration.roomIcon;
				}

				if (skipWheel) break;
				yield return null;
			}
			skipButton.SetActive(false);

			selectedRoomConfiguration = GeneratedRoomConfig();
			roomName.text             = selectedRoomConfiguration.name;
			roomDescription.text      = selectedRoomConfiguration.description;
			roomIcon.texture          = selectedRoomConfiguration.roomIcon;
			rerollAmount.text         = GameManager.Instance.rerollAmount.ToString();

			skipWheel = false;

			isRerolling = false;


			wheelSpinningCoroutine = null;
		}

		private RoomConfigurationData GeneratedRoomConfig() {
			if (GameManager.Instance.roomsUntilChallenge == 0) {
				selectedRoomType = 3;
				var roomConfigs = roomConfigurations.Data.Where(roomData => roomData.type == RoomType.Arena).ToArray();
				return roomConfigs[Random.Range(0, roomConfigs.Length)];
			} else {
				selectedRoomType = Random.Range(0, 3);


				var roomConfigs = selectedRoomType switch {
					0 => roomConfigurations.Data
					                       .Where(roomData => roomData.type == RoomType.Combat).ToArray(),
					1 => roomConfigurations.Data
					                       .Where(roomData => roomData.type == RoomType.Parkour).ToArray(),
					2 => roomConfigurations.Data
					                       .Where(roomData => roomData.type == RoomType.Shop).ToArray(),
					_ => throw new ArgumentOutOfRangeException()
				};
				return roomConfigs[Random.Range(0, roomConfigs.Length)];
			}
		}

		private int NextWheelSpinRoom() {
			var nextRoom = 0;
			var valueGot = false;
			if (isOnCombat && !valueGot) {
				nextRoom    = 1;
				isOnCombat  = false;
				isOnParkour = true;
				valueGot    = true;
				return nextRoom;
			}

			if (isOnParkour && !valueGot) {
				nextRoom    = 2;
				isOnParkour = false;
				isOnShop    = true;
				valueGot    = true;
				return nextRoom;
			}

			if (isOnShop && !valueGot) {
				nextRoom   = 0;
				isOnShop   = false;
				isOnCombat = true;
				valueGot   = true;
				return nextRoom;
			}

			return nextRoom;
		}

		public void SkipWheel() {
			if (!isRerolling) return;
			skipWheel = true;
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