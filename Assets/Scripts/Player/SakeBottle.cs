using Enemy;
using Logic;
using UnityEngine;

namespace Player {
	public class SakeBottle : MonoBehaviour {
		[Header("ThrowObject Settings")]
		[SerializeField] private float damage;
		[SerializeField] private float knockbackForce;
		[SerializeField] private float knockbackLength;

		private void OnTriggerEnter2D(Collider2D enemy) {
			if (enemy.gameObject.layer == LayerMask.NameToLayer("Enemy")) {
				Debug.Log("Enemy hit with sake bottle");
				enemy.GetComponent<EnemyHealth>()
				     .ChangeHealth(-GameManager.Instance.PlayerStats.Get(Stat.ThrowDamage, damage));
				if (GameManager.Instance.PlayerStats.HasUpgrade(Upgrade.Molotov)) {
					StartCoroutine(Combat.PlayerCombatUpgrades.MolotovDamage(enemy.GetComponent<EnemyHealth>()));
				}

				var knockbackDirection = Mathf.Sign(enemy.transform.position.x - transform.position.x);
				FindAnyObjectByType<PlayerController>()
					.StartCoroutine(Lib.Combat.PreformedKnockback(enemy.GetComponent<Rigidbody2D>(), enemy.gameObject,
					                                              knockbackDirection,
					                                              knockbackForce, knockbackLength));

				ParticleManager.Instance.PlayParticleEffect(ParticleManager.Instance.SakeBottleParticle, transform,
				                                            0);
				Destroy(gameObject);
			} else {
				ParticleManager.Instance.PlayParticleEffect(ParticleManager.Instance.SakeBottleParticle, transform, 0);
				Destroy(gameObject);
			}
		}
	}
}