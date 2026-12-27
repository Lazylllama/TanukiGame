using System;
using UnityEngine;

namespace Room {
	public class RoomRefs : MonoBehaviour {
		[SerializeField] public GameObject playerSpawnPointStart;
		[SerializeField] public GameObject playerSpawnPointEnd;
		[SerializeField] public RoomDoor   roomDoor;

		private void Awake() {
			if (playerSpawnPointStart == null || playerSpawnPointEnd == null) {
				Debug.LogError($"Player spawn point is not assigned in RoomRefs of {gameObject.name}.");
			}

			if (roomDoor == null) {
				Debug.LogError($"Room door is not assigned in RoomRefs of {gameObject.name}.");
			}
		}
	}
}