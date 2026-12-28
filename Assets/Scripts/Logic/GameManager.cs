using System;
using Data.Skills;
using Player;
using RNG;
using Room;
using Scratch;
using UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using Random = System.Random;

namespace Logic {
	public class GameManager : MonoBehaviour {
		public static GameManager Instance;
		public        PlayerStats PlayerStats;
		public        RngHandler  RngHandler;
		public        GameData    GameData;

		public Action OnPlayerDamaged;

		public  float MaxHearts      => PlayerStats.Get(Stat.ExtraHearts, defaultHearts);
		private bool  IsInvulnerable => invulnerabilityTimer > 0;

		[SerializeField] private RoomConfigurationData currentRoomConfiguration;
		public RoomConfigurationData CurrentRoomConfiguration {
			get => currentRoomConfiguration;
			set => currentRoomConfiguration = value;
		}
		[SerializeField] private SkillObject[] skillObjects;
		[SerializeField] private RngTables     rngTables;
		[SerializeField] public  int           defaultHearts           = 3;
		[SerializeField] public  float         invulnerabilityDuration = 0.5f;
		[SerializeField] private bool          useDeathShatter;
		[SerializeField] private int           rerollsPerRoom;
		[SerializeField] private int           maxExtraRerolls;
		[SerializeField] public  int           roomsUntilChallenge = 4;

		// state
		public  bool  isInRoomSelector;
		public  bool  inRoom, dead;
		public  float roomTimeLeft;
		public  float playerHealth;
		public  int   rerollAmount;
		public  int   cardCount;
		public  bool  shieldActive;
		private float invulnerabilityTimer;

		public bool GameActive { get; set; }

		#region Unity Functions

		private void Awake() {
			if (Instance != null && Instance != this) {
				Destroy(gameObject);
				return;
			}

			Instance = this;

			PlayerStats = new PlayerStats();
			RngHandler  = new RngHandler(rngTables);
			GameData    = new GameData();

			ApplySkills();
		}

		private void Start() {
			PlayerStats.OnStatsChanged += OnStatsChangedHandler;

			playerHealth = MaxHearts;
			if (GameUIManager.Instance != null) GameUIManager.Instance.UpdateHeartsUI();
		}

		private void FixedUpdate() {
			if (invulnerabilityTimer > 0)
				invulnerabilityTimer -= Time.fixedDeltaTime;
			if (isInRoomSelector || !inRoom) return;
			if (roomTimeLeft > 0) {
				roomTimeLeft -= Time.deltaTime;
				if (GameUIManager.Instance) GameUIManager.Instance.UpdateTimerUI(roomTimeLeft);
			} else {
				LoadRoom();
			}
		}

		#endregion

		#region Functions

		//? game state
		private void LooseGame() {
			dead = true;

			if (useDeathShatter) DeathShatterManager.instance.GrabScreenshot(Transition);
			else Transition();
			return;

			void Transition() {
				SceneTransition.Instance.TransitionToScene(
				                                           "PreGameScene",
				                                           () => {
					                                           Time.timeScale = 1f; //? in case we died mid throw-slowmo
					                                           PlayerStats = new PlayerStats();
					                                           PlayerStats.OnStatsChanged += OnStatsChangedHandler;
					                                           playerHealth = MaxHearts;
					                                           cardCount = 0;
					                                           /*GameUIManager.Instance
					                                                        .UpdateScratchCardUI();*/

					                                           KeepOnLoad.DestroyAll();
					                                           PlayerController.Instance.transform
					                                                           .position = new Vector3(0f, 1f, 0f);
					                                           dead = false;

					                                           ApplySkills();
				                                           });
			}
		}

		//? player health
		[ContextMenu("Damage Player")]
		public void DebugDamagePlayer() => DamagePlayer(100f, "Orbital cannon type shit");

		public void DamagePlayer(float damage, string source = "Unknown") {
			if (IsInvulnerable || dead || (SceneTransition.Instance && SceneTransition.Instance.Busy)) return;
			if (shieldActive) {
				shieldActive = false;
				return;
			}

			playerHealth -= damage;

			GameData.TakeDamage(damage);
			GameUIManager.Instance.UpdateHeartsUI();
			OnPlayerDamaged?.Invoke();

			invulnerabilityTimer = invulnerabilityDuration;

			if (playerHealth <= 0) {
				LooseGame();
				GameData.PlayerDied(source);
			}
		}

		//? rooms
		public void LoadRoom() {
			if (dead) return;
			cardCount = 0;
			//GameUIManager.Instance.UpdateScratchCardUI();
			SceneTransition.Instance.TransitionToScene("RoomSelectorScene",
			                                           () => { inRoom = false; });
		}

		public void FinishRoom() {
			if (dead) return;

			/*if (cardCount > 0 && ScratchCard.Instance) {
				cardCount--;
				GameUIManager.Instance.UpdateScratchCardUI();
				ScratchCard.Instance.ShowScratchCard(FinishRoom);
				return;
			}*/

			roomsUntilChallenge--;
			rerollAmount += RerollRewardHandler();
			GameUIManager.Instance.UpdateRerollUI();

			inRoom = false;
			GameUIManager.Instance.ShowCardUI(LoadRoom);
		}

		private void ApplySkills() {
			foreach (var skill in skillObjects) {
				var level = Progression.SkillLevel(skill.name);
				if (level > 0) PlayerStats.AddStatModifier(skill.levelStatModifiers[level - 1]);
			}
		}

		#endregion

		//? handlers
		private int RerollRewardHandler() {
			var flatRerollsToGive  = rerollsPerRoom;
			var extraRerollsToGive = UnityEngine.Random.Range(1, maxExtraRerolls);
			flatRerollsToGive *= currentRoomConfiguration.difficulty switch {
				RoomDifficulty.Easy   => 1,
				RoomDifficulty.Medium => 2,
				RoomDifficulty.Hard   => 3,
				_                     => throw new ArgumentOutOfRangeException()
			};
			return flatRerollsToGive + extraRerollsToGive;
		}

		public void OnEnemyDeath(Vector3 enemyPosition) {
			if (RoomController.Instance) RoomController.Instance.OnEnemyDeath(enemyPosition);
		}

		private void OnStatsChangedHandler(Stat stat) {
			print($"PlayerStats changed: {stat}");
			switch (stat) {
				case Stat.ExtraHearts: {
					//? If they gain the extra heart, increase the health
					playerHealth = Mathf.Min(playerHealth + 1f, MaxHearts);
				}
					break;
				case Stat.HealthBoost: {
					playerHealth = Mathf.Min(playerHealth + 0.5f, MaxHearts);
				}
					break;
				case Stat.XpGain:
				case Stat.Luck:
				case Stat.CritChance:
				case Stat.MoveSpeed:
				case Stat.ThrowDamage:
				case Stat.MeleeDamage:
					break;
				default:
					throw new ArgumentOutOfRangeException(nameof(stat), stat, null);
			}

			if (GameUIManager.Instance != null) {
				GameUIManager.Instance.UpdateHeartsUI();
			}
		}
	}
}