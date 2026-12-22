using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Logic;
using Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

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

		[Header("Experience")]
		[SerializeField] private TextMeshProUGUI expEarnedText;
		[SerializeField] private Image           maxExp, currentExp, previousExp;
		[SerializeField] private float           progressBarWidth;
		[SerializeField] private TextMeshProUGUI oldLvlText, nextLvlText;

		private void Start() {
			var gameDataStats = GameManager.Instance.GameData.GetStats();
			var roomsCleared  = GameManager.Instance.GameData.currentRoom;
			var oldXp         = SaveSystem.Data.totalXp;
			var gained        = Progression.AddExpPlayerDamage(gameDataStats.totalDamageDealt);


			//* Receipt
			roomsClearedText.text   = $"{roomsCleared} rooms";
			totalParriesText.text   = $"{gameDataStats.totalParries}x";
			totalChipsText.text     = "0x";
			incomingDamageText.text = gameDataStats.totalDamageTaken.ToString(CultureInfo.InvariantCulture);
			outgoingDamageText.text = gameDataStats.totalDamageDealt.ToString(CultureInfo.InvariantCulture);
			killedByText.text       = GameManager.Instance.GameData.deathReason;

			//* Right Col
			roomDescText.text = $"you only made it to room {roomsCleared + 1}?";

			//* Experience
			currentExp.rectTransform.sizeDelta  = new Vector2(0, currentExp.rectTransform.sizeDelta.y);
			previousExp.rectTransform.sizeDelta = new Vector2(0, previousExp.rectTransform.sizeDelta.y);

			StartCoroutine(UpdateExperience(gained, oldXp));
		}

		private void SaveExperience(float damage) {
			Progression.AddExpPlayerDamage(damage);
		}

		private void TweenCurrentProgress(float from, float target, float duration) {
			LeanTween.cancel(currentExp.gameObject);
			LeanTween.value(currentExp.gameObject, from, target, duration)
			         .setEase(LeanTweenType.easeInOutSine)
			         .setOnUpdate(value => SetWidth(currentExp, value))
			         .setIgnoreTimeScale(true);
		}

		private void TweenPreviousProgress(float from, float target, float duration) {
			LeanTween.cancel(previousExp.gameObject);
			LeanTween.value(previousExp.gameObject, from, target, duration)
			         .setEase(LeanTweenType.easeInOutSine)
			         .setOnUpdate(value => SetWidth(previousExp, value))
			         .setIgnoreTimeScale(true);
		}

		private IEnumerator UpdateExperience(int gained, float oldXp) {
			var newXp    = oldXp + gained;
			var level    = Progression.LevelFromXp(oldXp);
			var newLevel = Progression.LevelFromXp(newXp);

			SetLevelLabels(level);
			UpdateXpText(3.5f, gained);

			yield return new WaitForSecondsRealtime(0.5f);
			TweenPreviousProgress(0f, Progression.LevelProgress(oldXp) * progressBarWidth, 1f);
			yield return new WaitForSecondsRealtime(1f);

			for (; level < newLevel; level++) {
				TweenCurrentProgress(0f, progressBarWidth, 0.6f);
				yield return new WaitForSecondsRealtime(0.6f);

				SetLevelLabels(level + 1);
				Lib.Feel.Punch(oldLvlText.transform, Vector3.one, 0.3f);
				SetWidth(previousExp, 0f);
				SetWidth(currentExp,  0f);
				yield return new WaitForSecondsRealtime(0.2f);
			}

			TweenCurrentProgress(0f, Progression.LevelProgress(newXp) * progressBarWidth, 1f);
		}

		private void SetLevelLabels(int level) {
			oldLvlText.text  = $"Level {level}";
			nextLvlText.text = $"Level {level + 1}";
		}

		private static void SetWidth(Image img, float width) =>
			img.rectTransform.sizeDelta = new Vector2(width, img.rectTransform.sizeDelta.y);

		private void UpdateXpText(float duration, float newXp) {
			LeanTween.cancel(gameObject);
			LeanTween.value(gameObject, 0f, newXp, duration) // tween lives on the manager, not the text
			         .setEase(LeanTweenType.easeInOutSine)
			         .setOnUpdate((float value) => expEarnedText.text = $"EXP Earned +{value:N0}")
			         .setOnComplete(() => Lib.Feel.Punch(expEarnedText.transform, Vector3.one, 0.25f))
			         .setIgnoreTimeScale(true);
		}
	}
}