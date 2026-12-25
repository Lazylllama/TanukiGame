using System.Collections;
using System.Collections.Generic;
using Enemy;
using Logic;
using Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.UI;
using UnityEngine.UIElements;

public static class Lib {
	public static class Combat {
		public static IEnumerator PreformedKnockback(Rigidbody2D rigidBody, GameObject gameObject,
		                                             float       knockbackDirectionX,
		                                             float       knockbackForce,
		                                             float       knockbackLength) {
			if (gameObject.TryGetComponent<LanternEnemy>(out var lanternEnemy1))
				lanternEnemy1.IsKnockbackActive = true;
			else if (gameObject.TryGetComponent<PlayerController>(out var playerController1))
				playerController1.KnockbackActive = true;

			var knockbackTimer = knockbackLength;

			while (knockbackTimer > 0f) {
				knockbackTimer -= Time.deltaTime;

				if (!rigidBody) break;
				rigidBody.linearVelocity =
					new Vector2(knockbackDirectionX, 1f) * knockbackForce;

				yield return new WaitForEndOfFrame();
			}

			// edge case: you beat the shit out of the enemy and this runs after its been despawned
			if (!gameObject) yield break;

			if (gameObject.TryGetComponent<LanternEnemy>(out var lanternEnemy2))
				lanternEnemy2.IsKnockbackActive = false;
			else if (gameObject.TryGetComponent<PlayerController>(out var playerController2))
				playerController2.KnockbackActive = false;


			yield return null;
		}

		public static void CollisionDamage() {
			GameManager.Instance.DamagePlayer(0.5f, "CollisionDamage");
		}
	}

	public static class UI {
		public static void UpdateExpUI(VisualElement root) {
			var xp     = SaveSystem.Data.totalXp;
			var level  = Progression.Level;
			var start  = Progression.XpForLevel(level);
			var end    = Progression.XpForLevel(level + 1);
			var points = Progression.SkillPoints;

			root.Q<Label>("ExpLabel").text         = $"{xp - start}/{end - start}";
			root.Q<Label>("LevelLabel").text       = level.ToString();
			root.Q<Label>("SkillPointsLabel").text = points > 0 ? $"{points} skill points available" : "";

			var bar = root.Q<ProgressBar>("ExpBar");
			bar.lowValue  = 0;
			bar.highValue = end - start;
			bar.value     = xp  - start;
		}
	}

	public static class Feel {
		public static IEnumerator TimeStop(float timeStopLength) {
			var timeStopTimer = timeStopLength;

			while (timeStopTimer > 0f) {
				timeStopTimer  -= Time.unscaledDeltaTime;
				Time.timeScale =  0f;
				yield return null;
			}

			Time.timeScale = 1f;
			yield return null;
		}

		public static void Punch(Transform target, Vector3 baseScale, float amount, float time = 0.4f,
		                         bool      ignoreTimeScale = true) {
			LeanTween.cancel(target.gameObject);
			LeanTween.value(target.gameObject, 0f, 1f, time)
			         .setIgnoreTimeScale(ignoreTimeScale)
			         .setOnUpdate(value => {
				                      target.localScale = baseScale * (1f + amount * LeanTween.punch.Evaluate(value));
			                      });
		}
	}

	public static class Input {
		public enum InputType {
			PlayStation,
			Xbox,
			KeyboardMouse,
		}

		public static InputType RevealDevice(InputDevice inputDevice) =>
			inputDevice switch {
				DualShockGamepad => InputType.PlayStation,
				Gamepad          => InputType.Xbox,
				_                => InputType.KeyboardMouse
			};
	}

	public static class Math {
		public static (Vector3 pos, Quaternion rot)[] GetCardFan(
			Vector3 pivot, float r, int n, float maxSpread = 60f, float maxStep = 10f) {
			var   cards = new (Vector3 pos, Quaternion rot)[Mathf.Max(n, 0)];
			float step  = n > 1 ? Mathf.Min(maxStep, maxSpread / (n - 1)) : 0f;

			for (int i = 0; i < cards.Length; i++) {
				// left to right, centered on straight up
				float angle = ((n - 1) / 2f - i) * step;
				var   rot   = Quaternion.Euler(0f, 0f, angle);
				cards[i] = (pivot + rot * Vector3.up * r, rot);
			}

			return cards;
		}
	}
}