using System;
using Player;
using Room;
using UnityEngine;

public class PlayerRespawnArea : MonoBehaviour {
	private void OnTriggerEnter2D(Collider2D other) {
		if (other.gameObject.layer != LayerMask.NameToLayer("Player")) return;
		var respawnPositon = FindAnyObjectByType<RoomRefs>().playerSpawnPoint.transform.position;
		FindAnyObjectByType<PlayerController>().gameObject.transform.position = respawnPositon;
	}
}