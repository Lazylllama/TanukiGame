using System;
using Effects;
using FMODUnity;
using Logic;
using Player;
using Room;
using UnityEngine;

namespace Enemy {
	public class EnemyHealth : MonoBehaviour {
		private static readonly int FlashAmount = Shader.PropertyToID("_FlashAmount");

		[Header("General settings")]
		[SerializeField] private float maxEnemyHealth;
		[SerializeField] private float flashDuration = 0.15f;

		[SerializeField] private DamageIndicator damageIndicatorPrefab;
		[SerializeField] private EventReference  hitSound;

		public  Action                OnDeathEvent;
		private SpriteRenderer[]      spriteRenderers;
		private MaterialPropertyBlock propertyBlock;
		private float                 flash;

		public  bool  IsDead => currentEnemyHealth <= 0;
		public float currentEnemyHealth;

		private void Awake() {
			currentEnemyHealth = maxEnemyHealth;
			spriteRenderers    = GetComponentsInChildren<SpriteRenderer>();
			propertyBlock      = new MaterialPropertyBlock();
		}

		private void Start() {
			HealthDifficultyScale(GameManager.Instance.CurrentRoomConfiguration);
		}

		private void Update() {
			if (flash <= 0f) return;
			flash = Mathf.MoveTowards(flash, 0f, Time.deltaTime / flashDuration);
			SetFlash(flash);
		}

		private void SetFlash(float amount) {
			foreach (var renderer in spriteRenderers) {
				renderer.GetPropertyBlock(propertyBlock);
				propertyBlock.SetFloat(FlashAmount, amount);
				renderer.SetPropertyBlock(propertyBlock);
			}
		}

		public void ChangeHealth(float difference) {
			if (IsDead) return;
			if (difference < 0f) GameManager.Instance.GameData.DealDamage(-difference);
			currentEnemyHealth += difference;

			if (difference < 0f && damageIndicatorPrefab)
				DamageIndicator.Spawn(damageIndicatorPrefab, transform.position, difference);
			flash = 1f;

			RuntimeManager.PlayOneShot(hitSound, transform.position);
			if (GetComponent<LanternEnemy>()) GetComponent<LanternEnemy>().isAwakened = true;

			if (currentEnemyHealth <= 0) {
				GameManager.Instance.OnEnemyDeath(maxEnemyHealth);
				if (GetComponentInChildren<Destructible>() != null) {
					var dest = GetComponentInChildren<Destructible>();
					dest.gameObject.transform.parent = null;
					dest.Shatter((transform.position - PlayerController.Instance.transform.position).normalized);
				}

				OnDeathEvent?.Invoke();

				Destroy(gameObject);
			}

			if (currentEnemyHealth > maxEnemyHealth) currentEnemyHealth = maxEnemyHealth;
		}

		public void HealthDifficultyScale(RoomConfigurationData roomConfig) {
			var healthMultiplier = roomConfig.difficulty switch {
				RoomDifficulty.Easy   => 1,
				RoomDifficulty.Medium => 2,
				RoomDifficulty.Hard   => 3,
				_                     => throw new ArgumentOutOfRangeException()
			};
			maxEnemyHealth     *= healthMultiplier;
			currentEnemyHealth =  maxEnemyHealth;
		}
	}
}