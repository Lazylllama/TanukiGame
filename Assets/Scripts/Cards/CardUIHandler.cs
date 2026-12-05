using Audio;
using Effects;
using Logic;
using UI;
using UnityEngine;

namespace Cards {
	public class CardUIHandler : MonoBehaviour {
		public CardData selectedCard;
		public bool     isHolographic;

		static bool cardSelected = false;

		public void SelectCard() {
			if (cardSelected) return;

			if (selectedCard.StatModifiers is { Length: > 0 } || selectedCard.StatHoloModifiers is { Length: > 0 }) {
			}

			foreach (var modifier in (isHolographic ? selectedCard.StatHoloModifiers : selectedCard.StatModifiers)) {
				Debug.Log($"adding {modifier.stat} with flat {modifier.flat} and percent {modifier.percent}");
				GameManager.Instance.PlayerStats.AddStatModifier(modifier);
			}

			GameManager.Instance.GameData.SelectCard(selectedCard);

			var cards = FindObjectsByType<CardTilt>(FindObjectsSortMode.None);
			Debug.Log(cards.Length);

			cardSelected = true;
			var firstCard = true;
			foreach (var card in cards) {
				if (gameObject == card.gameObject) continue;
				if (firstCard) {
					card.Burn(() => {
						          if (GameUIManager.Instance) GameUIManager.Instance.HideCardUI();
						          cardSelected = false;
					          });
					firstCard = false;
				} else {
					card.Burn(null);
				}
			}

			firstCard = true;
		}
	}
}