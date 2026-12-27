using System.Linq;
using Effects;
using Logic;
using Player;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Cards {
	public class CardUpgradeManager : MonoBehaviour {
		#region Fields

		[SerializeField] private GameObject[] fakeCards;
		[SerializeField] private GameObject[] selectableCards;

		[SerializeField] private CardBackgrounds cardBackgrounds;
		[SerializeField] private CardData[]      cardUpgrades;

		[SerializeField] private Material holographicCardMaterial;
		[SerializeField] private Material normalCardMaterial;

		[Header("Deal/Fan")]
		[SerializeField] private float dealTime = 0.45f;
		[SerializeField] private float dealStagger = 0.08f;
		[SerializeField] private float fanRadius   = 1800f;
		[SerializeField] private float fanHeight   = -450f;
		[SerializeField] private float fanHold     = 0.6f;

		private GameObject[] allCards;
		private Vector3[]    homes;
		private float[]      homeAngles;

		#endregion

		#region Unity Functions

		private void Start() {
			allCards = selectableCards.Concat(fakeCards).ToArray();
			foreach (var card in allCards) card.transform.SetParent(transform, true);

			homes      = allCards.Select(c => c.transform.localPosition).ToArray();
			homeAngles = allCards.Select(c => Mathf.DeltaAngle(0f, c.transform.localEulerAngles.z)).ToArray();

			HideCards();

			if (fakeCards.Length == 0 || selectableCards.Length == 0) {
				Debug.LogWarning("missing something arent you");
			}
		}

		#endregion

		#region Functions

		/// <summary>
		/// Rolls all cards in the game.
		/// </summary>
		[ContextMenu("Roll All Cards")]
		public void RollAllCards() {
			foreach (var card in fakeCards)
				RollCardWithLuck(card, 10f);

			foreach (var card in selectableCards)
				RollCardWithLuck(card, GameManager.Instance.PlayerStats.Get(Stat.Luck, 1f));


			var order = Enumerable.Range(0, allCards.Length).OrderBy(_ => Random.value).ToArray();
			var pivot = new Vector3(0f, fanHeight - fanRadius, 0f);
			var fan   = Lib.Math.GetCardFan(pivot, fanRadius, order.Length);

			for (var i = 0; i < order.Length; i++) {
				var index = order[i];
				var card  = allCards[index].transform;
				var angle = Mathf.DeltaAngle(0f, fan[i].rot.eulerAngles.z);

				card.localPosition = fan[i].pos;
				card.SetAsLastSibling();
				SetAngle(card, angle);

				DealTo(card, index, angle, fanHold + i * dealStagger);
			}
		}

		/// <summary>
		///	Hide all cards in the game.
		/// </summary>
		public void HideCards() {
			foreach (var card in fakeCards) {
				card.SetActive(false);
			}

			foreach (var card in selectableCards) {
				card.SetActive(false);
			}
		}

		/// <summary>
		/// Rolls one card with a given a luck value. Higher luck increases chance of a better upgrade, defaults to 1.
		/// </summary>
		/// <param name="card"></param>
		/// <param name="luck"></param>
		private void RollCardWithLuck(GameObject card, float luck = 1) {
			var type = GameManager.Instance.RngHandler.RollTable("CardUpgrade", luck);
			var bg   = cardBackgrounds.GetCardBackground(type.name);

			var upgradesWithType = cardUpgrades.Where(u => u.CardType == type.name).ToArray();
			var refs             = card.GetComponent<UpgradeCardRefs>();
			var randUpgrade      = Random.Range(0, upgradesWithType.Length);

			var oneInChance   = upgradesWithType[randUpgrade].OneInEveryHolo;
			var isHolographic = oneInChance >= 1 && Random.Range(1, oneInChance + 1) == 1;

			refs.cardName.text    = upgradesWithType[randUpgrade].CardName;
			refs.cardImage.sprite = upgradesWithType[randUpgrade].CardImage;
			refs.cardDescription.text = isHolographic
				                            ? upgradesWithType[randUpgrade].CardHoloDescription
				                            : upgradesWithType[randUpgrade].CardDescription;
			refs.cardBackground.sprite = bg.cardBackgroundImage;

			refs.cardBackground.material = isHolographic ? holographicCardMaterial : normalCardMaterial;
			refs.cardImage.material      = isHolographic ? holographicCardMaterial : normalCardMaterial;

			refs.cardName.color        = bg.titleColor;
			refs.cardDescription.color = bg.descriptionColor;

			if (refs.cardUIHandler != null) {
				refs.cardUIHandler.isHolographic = isHolographic;
				refs.cardUIHandler.selectedCard  = upgradesWithType[randUpgrade];
			}
			
			card.SetActive(true);
		}

		private void DealTo(Transform card, int index, float fromAngle, float delay) {
			var isFake = card.GetComponent<UpgradeCardRefs>().cardUIHandler == null;

			LeanTween.moveLocal(card.gameObject, homes[index], dealTime)
			         .setDelay(delay).setEaseOutBack().setIgnoreTimeScale(true)
			         .setOnStart(() => {
				                     if (!isFake) card.SetAsLastSibling();
				                     else card.SetAsFirstSibling();
			                     });

			LeanTween.value(card.gameObject, a => SetAngle(card, a), fromAngle, homeAngles[index], dealTime)
			         .setDelay(delay).setEaseOutQuad().setIgnoreTimeScale(true);
		}

		private static void SetAngle(Transform card, float angle) {
			if (card.TryGetComponent<CardTilt>(out var tilt)) tilt.BaseAngle = angle;
			else card.localRotation                                          = Quaternion.Euler(0f, 0f, angle);
		}

		#endregion
	}
}