using System;
using System.Collections.Generic;
using Cards;
using FMOD;
using Player;
using Room;

namespace Logic {
	[Serializable]
	public struct RoomDataStats {
		public RoomConfigurationData roomConfiguration;
		public float                 timeSpent;
		public RoomData              roomData;

		public string deathReason;
	}

	public struct RoomData {
		public int   experienceGained;
		public int   lastClearedRoom;
		public int   totalParries;
		public float totalDamageTaken;
		public float totalDamageDealt;
	}

	public class GameData {
		public int    currentRoom;
		public string deathReason;

		public  List<CardData>  unlockedCards = new List<CardData>();
		private RoomDataStats[] GameStats     = new RoomDataStats[100];


		public RoomDataStats GetStats(int roomIndex) {
			return GameStats[roomIndex];
		}

		public void PlayerDied(string reason) {
			deathReason = reason;
		}

		public void FinishRoom(RoomConfigurationData roomConfiguration, float timeSpent) {
			if (!GameManager.Instance.inRoom) return;
			GameStats[currentRoom].timeSpent         = timeSpent;
			GameStats[currentRoom].roomConfiguration = roomConfiguration;

			currentRoom++;
			GameStats[currentRoom] = new RoomDataStats {
				roomConfiguration = new RoomConfigurationData(),
				roomData = new RoomData() {
					totalParries     = 0,
					totalDamageTaken = 0f,
					totalDamageDealt = 0f
				},
			};
		}

		public void SelectCard(CardData cardData) {
			unlockedCards.Add(cardData);
		}

		public void DealDamage(float damage, bool isThrowDamage) {
			if (!GameManager.Instance.inRoom) return;
			damage = GameManager.Instance.PlayerStats.Get(
			                                              isThrowDamage ? Stat.ThrowDamage : Stat.MeleeDamage,
			                                              damage
			                                             );
			GameStats[currentRoom].roomData.totalDamageDealt += damage;
		}

		public void TakeDamage(float damage) {
			if (!GameManager.Instance.inRoom) return;
			GameStats[currentRoom].roomData.totalDamageTaken += damage;
		}

		public void Parry() {
			if (!GameManager.Instance.inRoom) return;
			UnityEngine.Debug.Log(currentRoom);
			GameStats[currentRoom].roomData.totalParries++;
		}

		public void GainExperience(int experience) {
			if (!GameManager.Instance.inRoom) return;
			GameStats[currentRoom].roomData.experienceGained += experience;
		}
	}
}