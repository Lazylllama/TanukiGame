using System;
using System.Collections.Generic;
using System.Linq;
using Cards;
using Logic;
using Player;
using UnityEngine;

public class ShopRoomManager : MonoBehaviour {
	[SerializeField] private List<Upgrade> possibleUpgrades;


	private void Awake() {
		possibleUpgrades = GameManager.Instance.PlayerStats.GetAllUpgrades();
		foreach (var upgrade in possibleUpgrades) {
			if (!GameManager.Instance.PlayerStats.HasUpgrade(upgrade)) {
			}
		}
	}
}