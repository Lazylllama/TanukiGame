using System;
using System.Collections;
using System.Collections.Generic;
using Player;
using UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Logic {
	public class InputHandler : MonoBehaviour {
		public static InputHandler Instance;

		private InputDevice currentInputDevice;
		private PlayerInput playerInput;

		private Coroutine rumbleRoutine;

		private Sprite invalidFlairSprite;
		private Dictionary<Lib.Input.InputType, InputSpriteAtlas>
			spriteAtlases = new();

		private void Awake() {
			if (Instance != null && Instance != this) {
				Destroy(gameObject);
				return;
			}

			Instance = this;
		}

		private void Start() {
			playerInput = PlayerController.Instance.PlayerInput;
		}

		public void Rumble(float high, float low, float duration = 0f) {
			var gamepad = playerInput.GetDevice<Gamepad>();
			if (gamepad == null) return;

			if (rumbleRoutine != null) StopCoroutine(rumbleRoutine);
			rumbleRoutine = StartCoroutine(RumbleRoutine(gamepad, high, low, duration));
		}

		private IEnumerator RumbleRoutine(Gamepad gamepad, float high, float low, float duration) {
			var endTime = Time.unscaledTime + duration;

			while (Time.unscaledTime < endTime) {
				gamepad.SetMotorSpeeds(low, high);
				yield return new WaitForSecondsRealtime(0.02f);
			}

			gamepad.SetMotorSpeeds(0f, 0f);
		}

		private void OnDisable() => InputSystem.ResetHaptics();
	}
}