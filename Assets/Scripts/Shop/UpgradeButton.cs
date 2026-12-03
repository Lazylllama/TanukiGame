using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeButton : MonoBehaviour {
	[Header("UI")]
	[SerializeField] private Image upgradeIcon;
	[SerializeField] private TextMeshProUGUI UpgradeName;
	[SerializeField] private TextMeshProUGUI UpgradeDescription;

	[SerializeField] private int rerollCost;

	[SerializeField] private GameObject upgrade; // Change to actual upgrade when it is implemented
}