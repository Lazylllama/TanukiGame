using System;
using Enemy;
using Logic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player {
	public class SakeBottle : MonoBehaviour {
		[Header("ThrowObject Settings")]
		[SerializeField] private float damage;
		[SerializeField] private float knockbackForce;
		[SerializeField] private float knockbackLength;
		[SerializeField] private float rotateDirection;

		private void Start() {
			rotateDirection = Mathf.Sign(PlayerCombat.Instance.ThrowDirectionX);
		}

		private void Update() {
			transform.Rotate(0, 0, rotateDirection * 2 * -1);
		}

		private void OnTriggerEnter2D(Collider2D other) {
			if (other.gameObject.layer != LayerMask.NameToLayer("Ground") &&
			    other.gameObject.layer != LayerMask.NameToLayer("Enemy")) return;
			if (other.gameObject.layer == LayerMask.NameToLayer("Enemy")) {
				var enemyHealth = other.GetComponent<EnemyHealth>();
				enemyHealth
					.ChangeHealth(-GameManager.Instance.PlayerStats.Get(Stat.ThrowDamage, damage));
				if (GameManager.Instance.PlayerStats.HasUpgrade(Upgrade.Molotov)) {
					enemyHealth
						.StartCoroutine(Combat.PlayerCombatUpgrades.MolotovDamage(enemyHealth));
					var knockbackDirection = Mathf.Sign(other.transform.position.x - transform.position.x);
					FindAnyObjectByType<PlayerController>()
						.StartCoroutine(Lib.Combat.PreformedKnockback(other.GetComponent<Rigidbody2D>(),
						                                              other.gameObject,
						                                              knockbackDirection,
						                                              knockbackForce, knockbackLength));
				}
			}

			ParticleManager.Instance.PlayParticleEffect(ParticleManager.Instance.SakeBottleParticle, transform, 0);
			Destroy(gameObject);
		}
	}
}