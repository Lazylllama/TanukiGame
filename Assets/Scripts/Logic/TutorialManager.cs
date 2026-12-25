using System.Linq;
using Room;
using UnityEngine;

namespace Logic {
	public class TutorialManager : MonoBehaviour {
		private GameObject[] tutorialEnemies;
		private RoomDoor     roomDoor;
		private Lever        lever;

		private bool doorUnlocked;

		private void Awake() {
			tutorialEnemies = GameObject.FindGameObjectsWithTag("Enemy");
			roomDoor        = FindAnyObjectByType<RoomDoor>();
			lever           = FindAnyObjectByType<Lever>();
		}

		private void FixedUpdate() {
			tutorialEnemies = tutorialEnemies.Where(e => e).ToArray();

			if (doorUnlocked || !lever.isActivated) return;
			roomDoor.UnlockDoor();
			doorUnlocked = true;
		}
	}
}