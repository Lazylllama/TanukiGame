using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeButton : MonoBehaviour {
	[Header("UI")]
	[SerializeField] public Image upgradeIcon;
	[SerializeField] public TextMeshProUGUI UpgradeName;
	[SerializeField] public TextMeshProUGUI UpgradeDescription;
	[SerializeField] public TextMeshProUGUI UpgradeCost;
	[SerializeField] public Button          button;

	[SerializeField] public int rerollCost;
}