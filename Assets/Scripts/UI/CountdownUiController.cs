using System;
using System.Collections;
using FMODUnity;
using TMPro;
using UnityEngine;

namespace UI {
	public class CountdownUiController : MonoBehaviour {
		public static CountdownUiController Instance { get; private set; }

		[SerializeField] private TextMeshProUGUI countdownUiText;

		[Header("FMOD")]
		[SerializeField] private EventReference countdownLow;
		[SerializeField] private EventReference countdownHigh;


		private void Awake() {
			if (Instance != null && Instance != this) {
				Destroy(gameObject);
				return;
			}

			Instance = this;
		}

		private void Start() {
			countdownUiText.gameObject.SetActive(false);
		}


		public IEnumerator ShowCountdown() {
			countdownUiText.gameObject.SetActive(true);

			// we dont know why but this must be here or everything fucking breaks
			yield return new WaitForEndOfFrame();

			countdownUiText.text = "3";
			Lib.Feel.Punch(countdownUiText.transform, Vector3.one, 0.5f);
			RuntimeManager.PlayOneShot(countdownLow);
			yield return new WaitForSeconds(1f);

			countdownUiText.text = "2";
			Lib.Feel.Punch(countdownUiText.transform, Vector3.one, 0.5f);
			RuntimeManager.PlayOneShot(countdownLow);
			yield return new WaitForSeconds(1f);

			countdownUiText.text = "1";
			Lib.Feel.Punch(countdownUiText.transform, Vector3.one, 0.5f);
			RuntimeManager.PlayOneShot(countdownLow);
			yield return new WaitForSeconds(1f);

			countdownUiText.gameObject.SetActive(false);
			RuntimeManager.PlayOneShot(countdownHigh);
		}
	}
}