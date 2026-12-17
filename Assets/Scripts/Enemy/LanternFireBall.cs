using Logic;
using Player;
using UnityEngine;

namespace Enemy {
	public class LanternFireBall : MonoBehaviour, IParriable {
		[Header("Fireball Settings")]
		[SerializeField] private float damage;
		[SerializeField] private float knockbackForce;
		[SerializeField] private float knockbackLength;

		private void Start() => Destroy(gameObject, 5f);

		private void OnTriggerEnter2D(Collider2D other) {
			if (other.gameObject.layer == LayerMask.NameToLayer("Player")) {
				var knockbackDirection = Mathf.Sign(GetComponent<Rigidbody2D>().linearVelocity.x);
				FindAnyObjectByType<PlayerController>()
					.StartCoroutine(Lib.Combat.PreformedKnockback(other.GetComponent<Rigidbody2D>(), other.gameObject,
					                                              knockbackDirection,
					                                              knockbackForce, knockbackLength));
				GameManager.Instance.DamagePlayer(damage, "Lantern");
				Debug.Log("Hit" + other.gameObject.tag);
				Destroy(gameObject);
			}

			if (other.gameObject.layer == LayerMask.NameToLayer("Ground")) {
				Debug.Log("Hit" + other.gameObject.tag);
				Destroy(gameObject);
			}
		}

		public void OnParry() {
			Destroy(gameObject);
		}
	}
}