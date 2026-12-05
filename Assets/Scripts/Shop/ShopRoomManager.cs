using System;
using System.Collections.Generic;
using System.Linq;
using Logic;
using Player;
using UnityEngine;

namespace Shop {
	public class ShopRoomManager : MonoBehaviour {
		private Upgrade[] rawAllUpgrades;
		private Upgrade[] unlockableUpgrades;


		private void Awake() {
			var userUpgrades = GameManager.Instance.PlayerStats.GetAllUpgrades();
			rawAllUpgrades = Enum.GetValues(typeof(Upgrade)) as Upgrade[];

			unlockableUpgrades = rawAllUpgrades.Where(upgrade => !userUpgrades.Contains(upgrade)).ToArray();
		}
	}
}