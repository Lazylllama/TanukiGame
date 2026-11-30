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

		private void OnTriggerEnter2D(Collider2D player) {
			if (player.gameObject.layer != LayerMask.NameToLayer("Player")) return;

			var knockbackDirection = Mathf.Sign(player.transform.position.x - transform.position.x);
			FindAnyObjectByType<PlayerController>()
				.StartCoroutine(Lib.Combat.PreformedKnockback(player.GetComponent<Rigidbody2D>(), player.gameObject,
				                                              knockbackDirection,
				                                              knockbackForce, knockbackLength));
			GameManager.Instance.DamagePlayer(damage, "Lantern");
			Destroy(gameObject);
		}

		public void OnParry() {
			Destroy(gameObject);
		}
	}
}