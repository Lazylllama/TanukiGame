using System;
using UnityEngine;

namespace Room {
	[Serializable]
	public struct RoomConfigurationData {
		public string         name;
		public string         description;
		public Texture        roomIcon;
		public GameObject     levelPrefab;
		public GameObject     specificManager;
		public GameObject     specificUI;
		public RoomDifficulty difficulty;
		public RoomType       type;
		public int            secondLimit;
		public bool           isShop;
	}

	public enum RoomDifficulty {
		Easy,
		Medium,
		Hard
	}

	public enum RoomType {
		Parkour,
		Combat,
		Shop,
		Arena
	}

	[Serializable]
	[CreateAssetMenu(fileName = "RoomConfigurations", menuName = "Scriptable Objects/RoomConfigurations")]
	public class RoomConfigurations : ScriptableObject {
		[SerializeField] private RoomConfigurationData[] data;

		public RoomConfigurationData[] Data => data;
	}
}