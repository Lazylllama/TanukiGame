using System;
using System.Collections.Generic;
using System.Linq;
using Cards;
using Logic;
using Player;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace UI {
	public class GameUIManager : MonoBehaviour {
		#region Fields

		public static GameUIManager Instance;

		[SerializeField] private TextMeshProUGUI timerText;
		[SerializeField] private Image[]         heartBorderImages;
		[SerializeField] private Image[]         heartFillImages;
		[SerializeField] public  GameObject      uiCanvas;

		[Header("Reroll")]
		[SerializeField] private Image rerollImage;
		[SerializeField] private TextMeshProUGUI rerollAmount;

		[Header("Card counter")]
		[SerializeField] private GameObject cardParent;
		[SerializeField] private TextMeshProUGUI cardCountText;

		[Header("Heart juice")]
		[SerializeField] private float heartDrainTime = 0.4f;
		[SerializeField] private float heartPunch = 0.4f;

		[Header("Banner")]
		[SerializeField] private CanvasGroup bannerGroup;
		[SerializeField] private TextMeshProUGUI bannerText;
		[SerializeField] private RawImage        bannerFade;

		[Header("Parry bar")]
		[SerializeField] public GameObject parryDrip1, parryDrip2;
		[SerializeField] public Image parryBarImage;
		[SerializeField] private float parryBarFillMax, parryBarFillMin;

		private CardUpgradeManager cardUpgradeManager;
		private Action             onCardUpgrade;
		private Color              defaultTimerColor;

		public float parryBarValue;

		#endregion

		#region Unity Functions

		private void Awake() {
			if (Instance != null && Instance != this) {
				Destroy(gameObject);
				return;
			}

			Instance = this;
		}

		private void Start() {
			cardUpgradeManager = FindAnyObjectByType<CardUpgradeManager>();
			timerText.enabled  = false;
			defaultTimerColor  = timerText.color;

			var canvas = GetComponent<Canvas>();
			canvas.worldCamera = CameraManager.Instance.uiCamera;

			UpdateHeartsUI(false);
			UpdateRerollUI();
			UpdateParryBottle(0f);
			ShowBanner("Training Grounds", 3f);
		}

		private void Update() {
			var full = Mathf.Approximately(parryBarValue, 1f);
			var showFirst = Time.time % 1f < 0.5f;
			
			parryDrip1.SetActive(full && showFirst);
			parryDrip2.SetActive(full && !showFirst);	
		}

		#endregion

		#region Public Functions

		[ContextMenu("Show Card UI")]
		public void ShowCardUI(Action callAction = null) {
			cardUpgradeManager.RollAllCards();
			onCardUpgrade = callAction;
		}

		public void HideCardUI() {
			cardUpgradeManager.HideCards();
			onCardUpgrade?.Invoke();
			onCardUpgrade = null;
		}

		public void UpdateParryBottle(float value) {
			parryBarValue = Mathf.Clamp01(value);

			if (Mathf.Approximately(parryBarImage.fillAmount, value)) return;

			var fillAmount = Mathf.Lerp(parryBarFillMin, parryBarFillMax, value);

			LeanTween.cancel(parryBarImage.gameObject);
			LeanTween.value(parryBarImage.gameObject, parryBarImage.fillAmount, fillAmount, 0.5f)
			         .setOnUpdate(amount => parryBarImage.fillAmount = amount)
			         .setIgnoreTimeScale(true)
			         .setEaseOutQuad();
		}

		public void UpdateScratchCardUI() {
			cardParent.SetActive(GameManager.Instance.cardCount > 0);
			cardCountText.text = $"x{GameManager.Instance.cardCount}";
		}

		public void UpdateHeartsUI(bool animate = true) {
			var playerHearts = GameManager.Instance.playerHealth;

			for (var i = 0; i < heartBorderImages.Length; i++) {
				//? Shows always 3 containers, if health is over 3, then show what is needed
				heartBorderImages[i].enabled = i <= 2 || playerHearts > i;
			}

			for (var i = 0; i < heartFillImages.Length; i++) {
				var image  = heartFillImages[i];
				var target = Mathf.Clamp01(playerHearts - i);

				if (!animate) {
					image.fillAmount = target;
					continue;
				}

				if (Mathf.Approximately(image.fillAmount, target)) continue;

				LeanTween.cancel(image.gameObject);
				LeanTween.value(image.gameObject, image.fillAmount, target, heartDrainTime)
				         .setEaseOutQuad()
				         .setOnUpdate(value => image.fillAmount = value);

				Lib.Feel.Punch(image.transform.parent, Vector3.one, heartPunch);
			}
		}

		public void UpdateRerollUI() {
			rerollAmount.text = GameManager.Instance.rerollAmount.ToString();
		}

		public void UpdateTimerUI(float timeLeft) {
			timerText.enabled = true;

			var tenths  = Mathf.CeilToInt(Mathf.Max(0f, timeLeft) * 10f);
			var minutes = tenths / 600;

			var seconds = tenths % 600f / 10f;

			timerText.text  = $"{minutes:00}:{seconds:00.0}";
			timerText.color = tenths == 0 ? new Color(1f, 0.4f, 0.4f) : defaultTimerColor;
		}

		public void ShowBanner(string text, float delay = 0f) {
			var rect = (RectTransform)bannerGroup.transform;

			LeanTween.cancel(bannerGroup.gameObject);

			var layoutGroup = bannerGroup.GetComponentInChildren<HorizontalLayoutGroup>();
			var layoutGroupChildren = layoutGroup.GetComponentsInChildren<RectTransform>()
			                                     .Where(rectTransform => rectTransform != layoutGroup.transform)
			                                     .ToList();

			bannerText.text = text;
			bannerText.rectTransform.sizeDelta =
				new Vector2(bannerText.preferredWidth, bannerText.rectTransform.sizeDelta.y);
			bannerGroup.alpha = 0f;

			var totalWidth = layoutGroupChildren.Sum(layoutGroupChild => layoutGroupChild.sizeDelta.x);

			totalWidth                         += layoutGroup.spacing * (layoutGroupChildren.Count - 1);
			bannerFade.rectTransform.sizeDelta =  new Vector2(totalWidth, bannerFade.rectTransform.sizeDelta.y);

			rect.localScale = Vector3.one * 2f;

			LeanTween.alphaCanvas(bannerGroup, 1f, 0.15f).setDelay(delay).setIgnoreTimeScale(true);
			LeanTween.scale(rect, Vector3.one, 0.35f).setDelay(delay).setEaseOutBack().setIgnoreTimeScale(true);
			LeanTween.alphaCanvas(bannerGroup, 0f, 0.4f).setDelay(delay + 3f).setIgnoreTimeScale(true);
		}

		#endregion
	}
}