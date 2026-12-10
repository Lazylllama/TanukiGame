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

			upgradeButtons = FindObjectsOfType<UpgradeButton>();
			Debug.Log("Upgrade buttons" + upgradeButtons.Length);


			for (var i = 0; i <= upgradeButtons.Length; i++) {
				var upgradeButton = upgradeButtons[i];
				Debug.Log("Upgrades left" + unlockableUpgrades.Length);
				if (unlockableUpgrades.Length <= 0) {
					Debug.Log("All upgrades are unlocked");
					upgradeButton.UpgradeName.text        = "Sold out";
					upgradeButton.UpgradeDescription.text = "Thank you for playing Tanuki game!";
					upgradeButton.UpgradeCost.text        = "X";
					return;
				}

				var generatedUpgrade = unlockableUpgrades[Random.Range(0, unlockableUpgrades.Length)];
				Debug.Log(generatedUpgrade.UpgradeEnum);
				upgradeButton.UpgradeName.text        = generatedUpgrade.CardName;
				upgradeButton.UpgradeDescription.text = generatedUpgrade.CardDescription;
				upgradeButton.UpgradeCost.text        = generatedUpgrade.RerollCost.ToString();

				upgradeButton.button.onClick.AddListener(() => PurchaseUpgrade(generatedUpgrade.UpgradeEnum,
				                                                               generatedUpgrade, upgradeButton));

				unlockableUpgrades = rawAllUpgrades
				                     .Where(upgrade => (!userUpgrades.Contains(upgrade.UpgradeEnum)) &&
				                                       !generatedUpgrade).ToArray();
			}
		}

		private void PurchaseUpgrade(Upgrade upgrade, CardData data, UpgradeButton upgradeButton) {
			if (GameManager.Instance.rerollAmount < data.RerollCost) {
				Debug.Log("FattigLapp");
				return;
			}

			GameManager.Instance.PlayerStats.UnlockUpgrade(upgrade);
			upgradeButton.UpgradeName.text        = "Sold out";
			upgradeButton.UpgradeDescription.text = "Thank you for playing Tanuki game!";
			upgradeButton.UpgradeCost.text        = "X";
			Debug.Log("Bought" + upgrade);
		}
	}
}