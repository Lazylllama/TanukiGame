using System.Collections;
using Enemy;
using UnityEngine;

namespace Player.Combat {
	public static class PlayerCombatUpgrades {
		public static IEnumerator MolotovDamage(EnemyHealth enemyHealth) {
			const float tickDamage   = 0.5f;
			const float tickInterval = 1.5f;
			const int   tickAmount   = 3;
			var   tickCounter  = 0;

			while (tickCounter < tickAmount) {
				yield return new WaitForSeconds(tickInterval);
				for (var i = 0; i < tickAmount; i++) {
					Debug.Log("Burn tick");
					tickCounter++;
					enemyHealth.ChangeHealth(-tickDamage);
				}
			}
		}
	}
}