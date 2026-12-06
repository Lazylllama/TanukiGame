using System.Linq;
using Cards;
using Logic;
using Player;
using UnityEngine;
using UnityEngine.UI;

namespace Shop {
	public class ShopRoomManager : MonoBehaviour {
		[SerializeField] private UpgradeButton[] upgradeButtons;

		[SerializeField] private CardData[] rawAllUpgrades;
		private                  CardData[] unlockableUpgrades;


		private void Start() {
			var userUpgrades = GameManager.Instance.PlayerStats.GetAllUpgrades();
			unlockableUpgrades = rawAllUpgrades.Where(upgrade => !userUpgrades.Contains(upgrade.UpgradeEnum)).ToArray();

			for (var i = 0; i < upgradeButtons.Length; i++) {
				var generatedUpgrade = unlockableUpgrades[UnityEngine.Random.Range(0, unlockableUpgrades.Length)];
				Debug.Log(generatedUpgrade.UpgradeEnum);
				//Lägg till så att generatedUpgrade försvinner från unlockableUpgrades så du inte råkar få samma upgrade i shoppen samtidigt
				var upgradeButton = upgradeButtons[i];
				upgradeButton.UpgradeName.text        = generatedUpgrade.CardName;
				upgradeButton.UpgradeDescription.text = generatedUpgrade.CardDescription;
				upgradeButton.UpgradeCost.text        = generatedUpgrade.RerollCost.ToString();

				upgradeButton.button.onClick.AddListener(() => PurchaseUpgrade(generatedUpgrade.UpgradeEnum,
				                                                               generatedUpgrade));
			}
		}

		private void PurchaseUpgrade(Upgrade upgrade, CardData data) {
			if (GameManager.Instance.rerollAmount < data.RerollCost) {
				Debug.Log("FattigLapp");
				return;
			}

			GameManager.Instance.PlayerStats.UnlockUpgrade(upgrade);
			Debug.Log("Bought" + upgrade);
		}
	}
}