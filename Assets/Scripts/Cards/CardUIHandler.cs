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

			foreach (var modifier in (isHolographic ? selectedCard.StatHoloModifiers : selectedCard.StatModifiers)) {
				GameManager.Instance.PlayerStats.AddStatModifier(modifier);
			}

			//? statistics
			GameManager.Instance.GameData.SelectCard(selectedCard);

			var cards = FindObjectsByType<CardTilt>(FindObjectsSortMode.None);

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