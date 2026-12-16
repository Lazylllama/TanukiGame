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
		[SerializeField] private int   rotateDirection;

		private void Start() {
			rotateDirection = PlayerController.Instance.IsLookingRight ? -1 : 1;
		}

		private void Update() {
			transform.Rotate(1, 1, rotateDirection * 5);
		}

		private void OnTriggerEnter2D(Collider2D enemy) {
			if (enemy.gameObject.layer == LayerMask.NameToLayer("Enemy")) {
				Debug.Log("Enemy hit with sake bottle");
				var enemyHealth = enemy.GetComponent<EnemyHealth>();
				enemyHealth
					.ChangeHealth(-GameManager.Instance.PlayerStats.Get(Stat.ThrowDamage, damage));
				if (GameManager.Instance.PlayerStats.HasUpgrade(Upgrade.Molotov)) {
					enemyHealth
						.StartCoroutine(Combat.PlayerCombatUpgrades.MolotovDamage(enemyHealth));
				}

				var knockbackDirection = Mathf.Sign(enemy.transform.position.x - transform.position.x);
				FindAnyObjectByType<PlayerController>()
					.StartCoroutine(Lib.Combat.PreformedKnockback(enemy.GetComponent<Rigidbody2D>(), enemy.gameObject,
					                                              knockbackDirection,
					                                              knockbackForce, knockbackLength));
			}

			ParticleManager.Instance.PlayParticleEffect(ParticleManager.Instance.SakeBottleParticle, transform, 0);
			Destroy(gameObject);
		}
	}
}