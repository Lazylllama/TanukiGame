using System.Collections;
using Enemy;
using Logic;
using UI;
using UnityEngine;

namespace Player.Combat {
	public static class PlayerCombatUpgrades {
		public static IEnumerator ParryBarEffectActivate() {
			var loseHeart = (Random.Range(1, 3) == 1 ? true : false);
			if (loseHeart) GameManager.Instance.DamagePlayer(1, "Gambling");
			yield return null;
		}

		public static IEnumerator MolotovDamage(EnemyHealth enemyHealth) {
			const float tickDamage   = 0.5f;
			const float tickInterval = 0.5f;
			const int   tickAmount   = 6;

			for (var i = 0; i < tickAmount; i++) {
				yield return new WaitForSeconds(tickInterval);
				enemyHealth.ChangeHealth(-tickDamage);
			}
		}

		public static IEnumerator ParryShield() {
			const float shieldDuration = 5f;

			//Rng
			GameManager.Instance.shieldActive = true;
			yield return new WaitForSeconds(shieldDuration);
			GameManager.Instance.shieldActive = false;
		}

		public static void ParryDeflect(GameObject projectileObject) {
			var projectileRb = projectileObject.GetComponent<Rigidbody2D>();
			projectileRb.linearVelocity *= -1;
			var angle    = Mathf.Atan2(projectileRb.linearVelocity.y, projectileRb.linearVelocity.x) * Mathf.Rad2Deg;
			var rotation = Quaternion.Euler(0, 0, angle);
			projectileObject.transform.rotation = Quaternion.Euler(rotation.eulerAngles);
		}

		public static float CursedSwordDamageMultiplier() {
			float multiplier = Random.Range(0, 40);
			multiplier /= 10;
			multiplier =  Mathf.Round(multiplier * 10f) / 10f;
			return multiplier;
		}
	}
}