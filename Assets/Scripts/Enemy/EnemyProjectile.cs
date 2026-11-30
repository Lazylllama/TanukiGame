using System;
using UnityEngine;

namespace Enemy {
	public class EnemyProjectile : MonoBehaviour, IParriable {
		[SerializeField] private float timeToLive = 2f;
		[SerializeField] private float damage     = 1f;
		[SerializeField] private float speed      = 5f;

		private float aliveTimer;


		private void FixedUpdate() {
			aliveTimer += Time.deltaTime;
			transform.Translate(Vector3.forward * (speed * Time.deltaTime));

			if (aliveTimer >= timeToLive) Destroy(gameObject);
		}

		public void OnParry() {
		}
	}
}