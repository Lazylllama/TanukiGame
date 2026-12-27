using System;
using System.Collections;
using JetBrains.Annotations;
using Player;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace Logic {
	public class SceneTransition : MonoBehaviour {
		[SerializeField] private RawImage transitionImage;
		[SerializeField] private float    coverTime = 1f;
		[SerializeField] private float    holdTime  = 0.5f;
		[SerializeField] private float    flashTime = 0.2f;
		[SerializeField] private bool     enableTestKeys;

		public float SceneTransitionTime => coverTime + holdTime + flashTime;

		private CinemachinePositionComposer positionComposer;
		private Vector3                     cameraDamping;

		public static SceneTransition Instance;

		private static readonly int ProgressPropId      = Shader.PropertyToID("_Progress");
		private static readonly int ReversedPropId      = Shader.PropertyToID("_Reversed");
		private static readonly int FlashStrengthPropId = Shader.PropertyToID("_FlashStrength");

		private Material mat;
		private bool     busy;
		public  bool     Busy => busy;

		private void Awake() {
			if (Instance != null) {
				Destroy(gameObject);
				return;
			}

			Instance = this;

			mat                      = new Material(transitionImage.material);
			transitionImage.material = mat;

			mat.SetFloat(ProgressPropId,      0f);
			mat.SetFloat(FlashStrengthPropId, 0f);

			if (Camera.main != null)
				positionComposer = Camera.main.GetComponentInChildren<CinemachinePositionComposer>();

			DontDestroyOnLoad(gameObject);
		}

		private void OnDestroy() {
			if (mat) Destroy(mat);
		}

		private void Update() {
			if (!enableTestKeys) return;
			if (Keyboard.current.tKey.wasPressedThisFrame) TestTransition();
			if (Keyboard.current.rKey.wasPressedThisFrame) TestTransitionReverse();
		}

		public void TransitionToScene(string sceneName, [CanBeNull] Action onScreenCovered = null) {
			if (busy) return;
			StartCoroutine(TransitionCoroutine(sceneName, onScreenCovered));
		}

		public void CoverTransition(Action onScreenCovered = null) {
			if (busy) return;
			StartCoroutine(CoverTransitionCoroutine(coverTime, onScreenCovered));
		}

		private void TweenProgress(bool newState, float duration) {
			var target = newState ? 1 : 0;
			var from   = mat.GetFloat(ProgressPropId);

			//? if already transitioned, return
			if (Mathf.Approximately(from, target)) return;

			LeanTween.cancel(gameObject);
			mat.SetFloat(ReversedPropId, newState ? 0 : 1);
			LeanTween.value(gameObject, from, target, duration)
			         .setEase(LeanTweenType.easeInOutSine)
			         .setOnUpdate(value => mat.SetFloat(ProgressPropId, value))
			         .setIgnoreTimeScale(true);
		}

		private void Flash() {
			mat.SetFloat(FlashStrengthPropId, 0.1f);

			LeanTween.value(transitionImage.gameObject, 0.1f, 0f, flashTime)
			         .setEase(LeanTweenType.easeOutExpo)
			         .setOnUpdate(value => mat.SetFloat(FlashStrengthPropId, value))
			         .setIgnoreTimeScale(true);
		}

		private void SetCameraDampened(bool dampen) {
			if (!positionComposer) return;

			if (dampen) {
				positionComposer.Damping = cameraDamping;
			} else {
				cameraDamping            = positionComposer.Damping;
				positionComposer.Damping = Vector3.zero;
			}
		}

		private IEnumerator TransitionCoroutine(string sceneName, Action onScreenCovered) {
			if (PlayerController.Instance) PlayerController.Instance.MovementDisabled = true;
			busy = true;

			TweenProgress(true, coverTime);
			yield return new WaitForSecondsRealtime(coverTime);

			var loadScene = SceneManager.LoadSceneAsync(sceneName);

			if (loadScene != null) {
				loadScene.allowSceneActivation = false;

				yield return new WaitForSecondsRealtime(holdTime);

				while (loadScene.progress < 0.9f) yield return null;

				Flash();
				SetCameraDampened(false);

				onScreenCovered?.Invoke();
				yield return null; // render frame

				loadScene.allowSceneActivation = true;

				var followObject = FindAnyObjectByType<CameraFollowObject>();
				if (followObject) followObject.FlingCamera();


				TweenProgress(false, coverTime);
				yield return new WaitForSecondsRealtime(coverTime);

				SetCameraDampened(true);

				busy = false;
				if (PlayerController.Instance) PlayerController.Instance.MovementDisabled = false;
			}
		}

		private IEnumerator CoverTransitionCoroutine(float duration, Action onScreenCovered = null) {
			if (PlayerController.Instance) PlayerController.Instance.MovementDisabled = true;
			busy = true;

			TweenProgress(true, duration);

			yield return new WaitForSecondsRealtime(duration);
			SetCameraDampened(false);
			onScreenCovered?.Invoke();

			yield return new WaitForSecondsRealtime(duration);
			TweenProgress(false, duration);
			SetCameraDampened(true);

			busy = false;
			if (PlayerController.Instance) PlayerController.Instance.MovementDisabled = false;
		}

		private void TestTransition()        => TransitionToScene("PreGameScene", () => { });
		private void TestTransitionReverse() => TweenProgress(false, coverTime);
	}
}