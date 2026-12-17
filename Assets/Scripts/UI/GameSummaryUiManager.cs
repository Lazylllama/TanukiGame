using System;
using System.Globalization;
using Logic;
using TMPro;
using UnityEngine;

namespace UI {
	public class GameSummaryUiManager : MonoBehaviour {
		[Header("Receipt")]
		[SerializeField] private TextMeshProUGUI roomsClearedText;
		[SerializeField] private TextMeshProUGUI totalParriesText;
		[SerializeField] private TextMeshProUGUI totalChipsText;
		[SerializeField] private TextMeshProUGUI incomingDamageText;
		[SerializeField] private TextMeshProUGUI outgoingDamageText;
		[SerializeField] private TextMeshProUGUI killedByText;

		[Header("Right Col")]
		[SerializeField] private TextMeshProUGUI titleText;
		[SerializeField] private TextMeshProUGUI roomDescText;

		private void Start() {
			var gameDataStats = GameManager.Instance.GameData.GetStats();
			var roomsCleared  = GameManager.Instance.GameData.currentRoom;

			// Receipt
			roomsClearedText.text   = roomsCleared.ToString();
			totalParriesText.text   = gameDataStats.totalParries.ToString();
			totalChipsText.text     = "";
			incomingDamageText.text = gameDataStats.totalDamageTaken.ToString(CultureInfo.InvariantCulture);
			outgoingDamageText.text = gameDataStats.totalDamageDealt.ToString(CultureInfo.InvariantCulture);
			killedByText.text       = GameManager.Instance.GameData.deathReason;

			// Right Col
			roomDescText.text = $"you only made it to room {roomsCleared}?";
		}
	}
}