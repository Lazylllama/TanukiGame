using System.Collections;
using Enemy;
using Logic;
using UI;
using UnityEngine;

namespace Player.Combat {
	public static class PlayerCombatUpgrades {
		public static IEnumerator ParryBarActivate() {
			const float effectDuration = 5f;
			var         effectTimer    = effectDuration;
			const float flatSpeed      = 5f;
			const float flatDamage     = 1f;

			GameManager.Instance.PlayerStats.AddStatModifier(new StatModifier() {
				flat    = flatSpeed,
				percent = 1f,
				stat    = Stat.MoveSpeed
			});
			GameManager.Instance.PlayerStats.AddStatModifier(new StatModifier() {
				flat    = flatDamage,
				percent = 1f,
				stat    = Stat.MeleeDamage
			});

			while (effectTimer > 0) {
				effectTimer                                 -= Time.deltaTime;
				PlayerCombat.Instance.IsParryBarActive      =  true;
				GameUIManager.Instance.parryBarSlider.value =  effectTimer / effectDuration;
				yield return null;
			}

			GameUIManager.Instance.parryBarSlider.value = 0f;
			PlayerCombat.Instance.IsParryBarActive      = false;

			GameManager.Instance.PlayerStats.AddStatModifier(new StatModifier() {
				flat    = -flatSpeed,
				percent = 1f,
				stat    = Stat.MoveSpeed
			});
			GameManager.Instance.PlayerStats.AddStatModifier(new StatModifier() {
				flat    = -flatDamage,
				percent = 1f,
				stat    = Stat.MeleeDamage
			});
		}

		public static IEnumerator MolotovDamage(EnemyHealth enemyHealth) {
			const float tickDamage   = 0.2f;
			const float tickInterval = 1.5f;
			const int   tickAmount   = 3;
			var         tickCounter  = 0;

			while (tickCounter < tickAmount) {
				yield return new WaitForSeconds(tickInterval);
				for (var i = 0; i < tickAmount; i++) {
					Debug.Log("Burn tick");
					tickCounter++;
					enemyHealth.ChangeHealth(-tickDamage);
				}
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
			var multiplier = Random.Range(0, 3);
			return multiplier;
		}
	}
}