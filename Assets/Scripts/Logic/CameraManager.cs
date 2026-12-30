using System;
using System.Collections;
using Player;
using UI;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering;

namespace Logic {
	public class CameraManager : MonoBehaviour {
		#region Fields

		public static CameraManager Instance;

		[SerializeField] public Camera uiCamera;

		[Header("Fall/jump dampening")]
		[SerializeField] private float fallPanAmount = 0.25f;
		[SerializeField] private float fallPanTime = 0.35f;

		[Header("Effects")]
		[SerializeField] private float hurtPulseDuration = 0.5f;
		[SerializeField] private float throwSlowmoSpeed = 6f;

		[Header("Last Kill")]
		[SerializeField] private float lastKillSlowestSpeed = 0.15f;
		[SerializeField] private float lastKillDuration = 1.9f;
		[SerializeField] private float lastKillZoom     = 0.75f;

		[Header("Letterbox Bars")]
		[SerializeField] private float letterboxBarHeight;
		[SerializeField] private float         letterboxBarDuration;
		[SerializeField] private RectTransform topLetterboxBar, bottomLetterboxBar;

		[Header("Settings")]
		public float fallSpeedDampingChangeThreshold = -15f;

		private CinemachineCamera           currentCinemachineCamera;
		private CinemachineCamera[]         allCinemachineCameras;
		private CinemachinePositionComposer currentPositionComposer;

		[Header("Impulse Source")]
		[SerializeField] private CinemachineImpulseSource recoilImpulseSource;
		[SerializeField] private CinemachineImpulseSource bounceImpulseSource;

		[Header("Volumes")]
		[SerializeField] private Volume hurtVolume;
		[SerializeField] private Volume throwSlowmoVolume;
		[SerializeField] private Volume lastKillVolume;

		private Vector3      normalTargetOffset;
		private Vector3      normalCameraDamping;
		private CameraTarget normalTargetGroup;
		private float        normPanYAmount;
		private float        normalLensSize;

		[Header("Data")]
		public bool isLerpingYDamping;
		public bool lerpedFromPlayerFall;

		#endregion

		#region Unity Functions

		private void Awake() {
			if (Instance == null) {
				Instance = this;
			} else {
				Destroy(this);
			}

			allCinemachineCameras = GetComponentsInChildren<CinemachineCamera>();

			foreach (var camera in allCinemachineCameras) {
				if (!camera.enabled) continue;

				currentCinemachineCamera = camera;
				currentPositionComposer  = currentCinemachineCamera.GetComponent<CinemachinePositionComposer>();
				break;
			}
		}

		private void Start() {
			if (currentPositionComposer)
				normPanYAmount = currentPositionComposer.Damping.y;

			if (!currentCinemachineCamera) return;
			normalTargetOffset = currentPositionComposer.TargetOffset;
			normalTargetGroup  = currentCinemachineCamera.Target;
			normalLensSize     = currentCinemachineCamera.Lens.OrthographicSize;
		}

		private void Update() {
			var chargingThrow = PlayerCombat.Instance && PlayerCombat.Instance.IsChargingThrow;
			throwSlowmoVolume.weight = Mathf.MoveTowards(throwSlowmoVolume.weight, chargingThrow ? 1f : 0f,
			                                             Time.unscaledDeltaTime * throwSlowmoSpeed);
		}

		#endregion

		#region Functions

		public void LerpYDamping(bool isPlayerFalling) {
			if (isLerpingYDamping) return;
			if (lerpedFromPlayerFall == isPlayerFalling) return;

			var endDampAmount = isPlayerFalling ? fallPanAmount : normPanYAmount;
			isLerpingYDamping = true;

			LeanTween.cancel(gameObject);
			LeanTween.value(gameObject, currentPositionComposer.Damping.y, endDampAmount, fallPanTime)
			         .setOnUpdate((value) => {
				                      var damping = currentPositionComposer.Damping;
				                      damping.y                       = value;
				                      currentPositionComposer.Damping = damping;
			                      })
			         .setOnComplete(() => {
				                        isLerpingYDamping    = false;
				                        lerpedFromPlayerFall = isPlayerFalling;
			                        });
		}

		public enum CameraShakeType {
			Bounce,
			Recoil
		}

		public void ShakeCamera(float force, CameraShakeType type = CameraShakeType.Recoil) {
			switch (type) {
				case CameraShakeType.Bounce:
					bounceImpulseSource.GenerateImpulseWithForce(force);
					break;
				case CameraShakeType.Recoil:
					recoilImpulseSource.GenerateImpulseWithForce(force);
					break;
				default:
					throw new ArgumentOutOfRangeException(nameof(type), type, null);
			}
		}

		public void ShakeCamera(Vector3 velocity, CameraShakeType type = CameraShakeType.Recoil) {
			switch (type) {
				case CameraShakeType.Bounce:
					bounceImpulseSource.GenerateImpulseWithVelocity(velocity);
					break;
				case CameraShakeType.Recoil:
					recoilImpulseSource.GenerateImpulseWithVelocity(velocity);
					break;
				default:
					throw new ArgumentOutOfRangeException(nameof(type), type, null);
			}
		}

		public void HurtPulse() {
			LeanTween.cancel(hurtVolume.gameObject);
			LeanTween.value(hurtVolume.gameObject, 1f, 0f, hurtPulseDuration)
			         .setOnUpdate((value) => hurtVolume.weight = value)
			         .setEaseOutQuad();
		}

		public void LastKill(Vector3 position) => StartCoroutine(LastKillCoroutine(position));

		public void SetLetterboxBars(bool state) {
			if (!topLetterboxBar || !bottomLetterboxBar) {
				Debug.Log("No letterbox bars assigned to CameraFXController.");
				return;
			}

			LeanTween.cancel(topLetterboxBar.gameObject);
			LeanTween.value(topLetterboxBar.gameObject, topLetterboxBar.sizeDelta.y, state ? letterboxBarHeight : 0f,
			                letterboxBarDuration)
			         .setIgnoreTimeScale(true)
			         .setEaseInOutQuad()
			         .setOnUpdate(value => topLetterboxBar.sizeDelta =
				                               new Vector2(topLetterboxBar.sizeDelta.x, value));

			LeanTween.cancel(bottomLetterboxBar.gameObject);
			LeanTween.value(bottomLetterboxBar.gameObject, bottomLetterboxBar.sizeDelta.y,
			                state ? letterboxBarHeight : 0f,
			                letterboxBarDuration)
			         .setIgnoreTimeScale(true)
			         .setEaseInOutQuad()
			         .setOnUpdate(value => bottomLetterboxBar.sizeDelta =
				                               new Vector2(bottomLetterboxBar.sizeDelta.x, value));
		}

		public void SetCameraDampened(bool dampen) {
			if (!currentPositionComposer) return;

			if (dampen) {
				currentPositionComposer.Damping = normalCameraDamping;
			} else {
				normalCameraDamping             = currentPositionComposer.Damping;
				currentPositionComposer.Damping = Vector3.zero;
			}
		}

		private void SetCameraTargetOffset(Vector3 offset) {
			if (!currentPositionComposer) return;
			currentPositionComposer.TargetOffset = offset;
		}

		private void SetCameraTarget(Transform target) => currentCinemachineCamera.Target.TrackingTarget = target;

		private void SetCameraZoom(float size, float duration = 0f) {
			var zoomTarget = currentCinemachineCamera.gameObject;

			LeanTween.cancel(zoomTarget);
			LeanTween.value(zoomTarget, currentCinemachineCamera.Lens.OrthographicSize / normalLensSize, size, duration)
			         .setIgnoreTimeScale(true)
			         .setEaseOutQuad()
			         .setOnUpdate((value) => currentCinemachineCamera.Lens.OrthographicSize = normalLensSize * value);
		}

		private void ResetCameraTarget() => currentCinemachineCamera.Target = normalTargetGroup;
		private void ResetCameraZoom()   => currentCinemachineCamera.Lens.OrthographicSize = normalLensSize;
		private void ResetTargetOffset() => currentPositionComposer.TargetOffset = normalTargetOffset;

		#endregion

		#region Coroutines

		private IEnumerator LastKillCoroutine(Vector3 position) {
			yield return new WaitUntil(() => Time.timeScale > 0f);

			// dumb trick to make camera look at enemy :)
			transform.position = position;

			SetLetterboxBars(true);
			uiCamera.enabled = false;

			var timer = 0f;

			while (timer < lastKillDuration) {
				timer += Time.unscaledDeltaTime;
				var t = timer / lastKillDuration;

				Time.timeScale        = Mathf.Lerp(lastKillSlowestSpeed, 1f, t * t * t);
				lastKillVolume.weight = Mathf.Lerp(1f,                   0f, t * t * t);

				SetCameraTarget(transform);
				SetCameraTargetOffset(Vector3.zero);
				SetCameraZoom(Mathf.Lerp(1f, lastKillZoom, MathF.Sin(t * Mathf.PI)));
				yield return null;
			}

			lastKillVolume.weight = 0f;
			Time.timeScale        = 1f;

			uiCamera.enabled = true;

			ResetTargetOffset();
			ResetCameraTarget();
			ResetCameraZoom();
			SetLetterboxBars(false);
		}

		/// <summary>
		/// Moves the camera to the position and enables cinema mode
		/// </summary>
		/// <param name="position">where to put camera</param>
		/// <returns></returns>
		public IEnumerator EnterRoomCoroutine(Vector3 position) {
			var walkIn = StartCoroutine(PlayerController.Instance.PlayerWalkIn(position));

			SetCameraTargetOffset(new Vector3(0f, 4f, 0f));
			SetLetterboxBars(true);
			SetCameraZoom(0.5f);

			if (uiCamera) uiCamera.enabled = false;
			yield return walkIn;

			if (CountdownUiController.Instance) {
				var countdown = StartCoroutine(CountdownUiController.Instance.ShowCountdown());
				yield return countdown;
			}

			GameUIManager.Instance.ShowBanner(GameManager.Instance.CurrentRoomConfiguration.name);
			if (uiCamera) uiCamera.enabled = true;

			SetLetterboxBars(false);
			ResetCameraZoom();
			ResetTargetOffset();
			yield return new WaitForSecondsRealtime(letterboxBarDuration);

			PlayerController.Instance.MovementDisabled = false;
		}

		#endregion
	}
}