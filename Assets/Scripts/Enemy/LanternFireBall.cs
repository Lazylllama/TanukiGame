using System;
using Logic;
using Player;
using Player.Combat;
using UnityEngine;

namespace Enemy {
	public class LanternFireBall : MonoBehaviour, IParriable {
		[Header("Fireball Settings")]
		[SerializeField] private float damage;
		[SerializeField] private float       knockbackForce;
		[SerializeField] private float       knockbackLength;
		[SerializeField] private int         bounceTimes;
		[SerializeField] private float       raycastLength;
		[SerializeField] private Rigidbody2D lanternRb;

		private int bounceTimesLeft;

		private bool isDeflected;

		private Vector2 reflectedVector;

		private void Start() {
			lanternRb = GetComponent<Rigidbody2D>();
		}

		private void Update() {
			ReflectHandler();
		}

		private void ReflectHandler() {
			var hit = Physics2D.Raycast(transform.position, transform.right, raycastLength,
			                            LayerMask.GetMask("Ground", "Platform"));
			if (hit.collider != null) {
				reflectedVector = Vector3.Reflect(transform.right, hit.normal);
				Debug.Log(hit.collider.gameObject.name);
				var angle    = Mathf.Atan2(reflectedVector.y, reflectedVector.x) * Mathf.Rad2Deg;
				var rotation = Quaternion.Euler(0, 0, angle);
				transform.rotation       = Quaternion.Euler(rotation.eulerAngles);
				lanternRb.linearVelocity = reflectedVector * 10;
				bounceTimesLeft++;
				if (bounceTimesLeft >= bounceTimes) Destroy(gameObject);
			}
		}

		private void OnTriggerEnter2D(Collider2D other) {
			if (other.gameObject.layer == LayerMask.NameToLayer("Player")) {
				var knockbackDirection = Mathf.Sign(GetComponent<Rigidbody2D>().linearVelocity.x);
				FindAnyObjectByType<PlayerController>()
					.StartCoroutine(Lib.Combat.PreformedKnockback(other.GetComponent<Rigidbody2D>(), other.gameObject,
					                                              knockbackDirection,
					                                              knockbackForce, knockbackLength));
				GameManager.Instance.DamagePlayer(damage, "Lantern");
				Destroy(gameObject);
			}else if (other.gameObject.layer == LayerMask.NameToLayer("Enemy") && isDeflected) {
				var knockbackDirection = Mathf.Sign(GetComponent<Rigidbody2D>().linearVelocity.x);
				FindAnyObjectByType<PlayerController>()
					.StartCoroutine(Lib.Combat.PreformedKnockback(other.GetComponent<Rigidbody2D>(), other.gameObject,
					                                              knockbackDirection,
					                                              knockbackForce, knockbackLength));
				other.GetComponent<EnemyHealth>().ChangeHealth(-damage);
				Destroy(gameObject);
				
			}
		}

		public void OnParry() {
			if (GameManager.Instance.PlayerStats.HasUpgrade(Upgrade.ParryDeflect)) {
				PlayerCombatUpgrades.ParryDeflect(gameObject);
				isDeflected = true;
				bounceTimesLeft = 0;
			} else Destroy(gameObject);
		}

		private void OnDrawGizmos() {
			Gizmos.color = Color.red;
			Gizmos.DrawRay(transform.position, transform.right * raycastLength);
		}
	}
}