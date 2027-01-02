using System;
using System.Collections;
using Enemy;
using FMODUnity;
using Logic;
using Player.Combat;
using UI;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Player {
	public class PlayerCombat : MonoBehaviour {
		public static PlayerCombat Instance;

		#region Fields

		[SerializeField] private Transform  mouseCircle;
		[SerializeField] private GameObject parryShockwavePrefab;

		[Header("Slash Settings")]
		[SerializeField] private float slashRadius;
		[SerializeField] private float slashDistance;
		[SerializeField] private float slashCooldown;

		[Header("Slash Recoil/Knockback Settings")]
		[SerializeField] private float slashRecoilForce;
		[SerializeField] private float slashRecoilDuration;
		[SerializeField] private float slashKnockbackForce;
		[SerializeField] private float slashKnockbackLength;
		[SerializeField] private int   slashDamage;

		[Header("Throw Settings")]
		[SerializeField] private float throwChargeSpeed;
		[SerializeField] private float throwMinForce;
		[SerializeField] private float throwMaxForce;
		[SerializeField] private float throwCooldown;
		[SerializeField] private float throwInputActivationAmount;
		[SerializeField] private float inAirTimeSlowLength;

		[Header("Throw Recoil Settings")]
		[SerializeField] private float throwRecoilForce;
		[SerializeField] private float throwRecoilLength;

		[Header("Parry Settings")]
		[SerializeField] private float parryLength;
		[SerializeField] private float parryRadius;
		[SerializeField] private float parryCooldown;
		[SerializeField] private float parryRecoilForce;
		[SerializeField] private float parryRecoilDuration;
		[SerializeField] private float parryBarFillAmount;

		[Header("Drag and Drop")]
		[SerializeField] private GameObject slashVFX;
		[SerializeField] private Camera     mainCamera;
		[SerializeField] public  GameObject throwObject;

		[Header("FMOD")]
		[SerializeField] private EventReference meleeSound, throwSound;

		public bool    IsChargingThrow => throwAttackCoroutine != null;
		public float   ThrowCharge     => Mathf.InverseLerp(throwMinForce, throwMaxForce, currentThrowForce);
		public Vector2 ThrowImpulse    => ((Vector2)(mouseVector - transform.position)).normalized * currentThrowForce;
		public float   ThrowDirectionX => (mouseVector.x - transform.position.x);
		//public Vector2 ThrowImpulse    => transform.position.normalized                   * currentThrowForce;

		//? Private floats
		private float slashTimer;
		private float parryTimer;
		private float throwTimer;
		private float throwHeldInputTimer;
		private float currentThrowForce;

		//? Getters and setters
		public bool IsParrying       { get; private set; }
		public bool IsParryBarActive { get; set; }

		//? Private bools
		private bool throwInputHeld;
		private bool throwReady;

		//? Private vectors
		private Vector3 mousePositionInput;
		private Vector3 mouseVector;
		private Vector2 aimInput;
		private Vector2 aimDirection = Vector2.right;

		//? Private layers
		private LayerMask enemyLayer;
		private LayerMask parriableLayer;

		//? Components
		private Rigidbody2D playerRb;
		private Rigidbody2D rangedObjectRb;
		private PlayerInput playerInput;

		//? Coroutines
		private Coroutine parryCoroutine;
		private Coroutine throwAttackCoroutine;
		private Coroutine parryBarVisualCoroutine;

		#endregion

		#region Unity Functions

		private void Awake() {
			if (Instance != null) {
				Destroy(this.gameObject);
			} else {
				Instance = this;
			}

			enemyLayer     = LayerMask.GetMask("Enemy");
			parriableLayer = LayerMask.GetMask("Parriable");
			playerRb       = GetComponent<Rigidbody2D>();
			playerInput    = GetComponent<PlayerInput>();
		}


		private void Update() {
			UpdateAim();
			UpdateTimers();
			InputHeldChecker();
			ThrowAttack();
		}

		private void LateUpdate() {
			mouseCircle.transform.position = mouseVector;
		}

		#endregion

		#region Functions

		private void UpdateTimers() {
			slashTimer -= Time.deltaTime;
			parryTimer -= Time.deltaTime;
			throwTimer -= Time.deltaTime;
		}

		private void InputHeldChecker() {
			if (throwInputHeld) {
				if (throwHeldInputTimer < throwInputActivationAmount) {
					throwHeldInputTimer += Time.unscaledDeltaTime;
				}

				if (throwHeldInputTimer >= throwInputActivationAmount) {
					throwReady = true;
				}
			} else {
				throwHeldInputTimer = 0f;
				throwReady          = false;
			}
		}

		#endregion

		#region Attack

		private void SlashAttack() {
			RuntimeManager.PlayOneShot(meleeSound, transform.position);
			PlayerController.Instance.playerAnimator.SetTrigger("IsSlashing");

			var slashPosition =
				new Vector2((PlayerController.Instance.IsLookingRight
					             ? slashDistance
					             : -slashDistance) + transform.position.x,
				            transform.position.y);

			var spawnedVfx = Instantiate(slashVFX, slashPosition, slashVFX.transform.rotation);
			spawnedVfx.transform.parent = transform;
			spawnedVfx.SetActive(true);
			Destroy(spawnedVfx, 0.15f);

			var enemies = Physics2D.OverlapCircleAll(slashPosition, slashRadius, enemyLayer);

			if (enemies.Length == 0f) return;
			var recoilDirection = new Vector2(PlayerController.Instance.IsLookingRight ? -1 : 1, 0f);

			StartCoroutine(ExtraForce(slashRecoilForce, recoilDirection, slashRecoilDuration));
			StartCoroutine(Lib.Feel.TimeStop(0.08f));

			InputHandler.Instance.Rumble(0.5f, 0.5f, 0.1f);
			CameraManager.Instance.ShakeCamera(0.8f, CameraManager.CameraShakeType.Bounce);

			var playerDamage = GameManager.Instance.PlayerStats.Get(Stat.MeleeDamage, slashDamage) *
			                   (GameManager.Instance.PlayerStats.HasUpgrade(Upgrade.CursedSword)
				                    ? PlayerCombatUpgrades.CursedSwordDamageMultiplier()
				                    : 1);
			Debug.Log(playerDamage);
			foreach (var enemy in enemies) {
				enemy.GetComponent<EnemyHealth>().ChangeHealth(-playerDamage);
				var knockbackDirection = Mathf.Sign(enemy.transform.position.x - transform.position.x);
				StartCoroutine(Lib.Combat.PreformedKnockback(enemy.GetComponent<Rigidbody2D>(), enemy.gameObject,
				                                             knockbackDirection,
				                                             slashKnockbackForce, slashKnockbackLength));

				ParticleManager.Instance.PlayParticleEffect(ParticleManager.Instance.SlashHitParticle, enemy.transform,
				                                            PlayerController.Instance.IsLookingRight ? 0 : 180);
			}
		}

		private void ActivateParryBar() {
			if (!Mathf.Approximately(GameUIManager.Instance.parryBarValue, 1)) return;
			StartCoroutine(ActivateParryBarIEnumerator());
			if (GameManager.Instance.PlayerStats.HasUpgrade(Upgrade.RiskyGamble))
				StartCoroutine(PlayerCombatUpgrades.ParryBarEffectActivate());
		}

		private void UpdateAim() {
			if (playerInput.currentControlScheme != "Gamepad") {
				mouseVector = mainCamera.ScreenToWorldPoint(mousePositionInput);
				return;
			}

			if (aimInput.sqrMagnitude > 0.1f) aimDirection = aimInput.normalized;
			else if (!IsChargingThrow)
				aimDirection = PlayerController.Instance.IsLookingRight ? Vector2.right : -Vector2.right;

			mouseVector = transform.position + (Vector3)aimDirection * 5f;
		}

		private void ThrowAttack() {
			if (!(throwTimer <= 0f) || !throwReady) return;
			throwAttackCoroutine ??= StartCoroutine(ThrowAttackIEnumerator());
		}

		private IEnumerator ThrowAttackIEnumerator() {
			currentThrowForce = throwMinForce;
			var inAriTimeSlowTimer = inAirTimeSlowLength;
			var stopTimeScaling    = false;

			while (throwInputHeld) {
				inAriTimeSlowTimer -= Time.unscaledDeltaTime;
				if (Time.timeScale > 0.1 && !stopTimeScaling) {
					Time.timeScale = Mathf.Max(Time.timeScale - Time.unscaledDeltaTime * 10f, 0.01f);
				} else if (inAriTimeSlowTimer <= 0f) {
					stopTimeScaling = true;
				}

				if (stopTimeScaling && Time.timeScale < 1) {
					Time.timeScale += Time.unscaledDeltaTime * 5;
				}

				if (currentThrowForce < throwMaxForce) {
					currentThrowForce += throwChargeSpeed * Time.fixedDeltaTime;
				}

				yield return null;
			}

			Time.timeScale = 1f;

			var instantiatedObject   = Instantiate(throwObject, transform.position, Quaternion.identity);
			var instantiatedObjectRb = instantiatedObject.GetComponent<Rigidbody2D>();

			RuntimeManager.PlayOneShot(throwSound, transform.position);
			instantiatedObjectRb.AddForce(ThrowImpulse, ForceMode2D.Impulse);
			//StartCoroutine(ExtraForce(throwRecoilForce, direction * -1, throwRecoilLength));
			throwTimer = throwCooldown;

			throwAttackCoroutine = null;
			yield return null;
		}

		#endregion


		#region Coroutines

		private IEnumerator ExtraForce(float force, Vector2 direction, float duration) {
			playerRb.linearVelocity = Vector2.zero;
			while (duration > 0) {
				duration                             -= Time.deltaTime;
				PlayerController.Instance.ExtraForce =  force * direction;
				yield return null;
			}

			PlayerController.Instance.ExtraForce = Vector2.zero;
			yield return null;
		}

		private IEnumerator Parry() {
			var parryHit         = false;
			var parryLengthTimer = parryLength;

			IsParrying = true;
			PlayerController.Instance.playerAnimator.SetTrigger("IsParrying");

			while (parryLengthTimer > 0f) {
				parryLengthTimer -= Time.deltaTime;
				var parriedColliders = Physics2D.OverlapCircleAll(transform.position, parryRadius);


				foreach (var parriedCollider in parriedColliders) {
					if (parriedCollider.GetComponent<IParriable>() == null) continue;
					if (parriedColliders.Length                    <= 0) continue;
					if (!IsParryBarActive)
						GameUIManager.Instance.UpdateParryBottle(GameUIManager.Instance.parryBarValue +
						                                         parryBarFillAmount);

					GameManager.Instance.GameData.Parry();
					CameraManager.Instance.ShakeCamera(1f, CameraManager.CameraShakeType.Bounce);
					InputHandler.Instance.Rumble(0.7f, 0.9f, 0.15f);

					Instantiate(parryShockwavePrefab, transform.position, Quaternion.identity);

					parryHit         = true;
					parryLengthTimer = 0f;

					parriedCollider.GetComponent<IParriable>().OnParry();
				}

				yield return null;
			}

			IsParrying = false;
			if (!PlayerController.Instance.GetIsGrounded() && parryHit)
				StartCoroutine(ExtraForce(parryRecoilForce, Vector2.up, parryRecoilDuration));

			yield return null;
		}

		private IEnumerator ActivateParryBarIEnumerator() {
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
				effectTimer                            -= Time.deltaTime;
				PlayerCombat.Instance.IsParryBarActive =  true;
				GameUIManager.Instance.UpdateParryBottle(effectTimer / effectDuration);
				yield return null;
			}

			GameUIManager.Instance.UpdateParryBottle(0f);
			PlayerCombat.Instance.IsParryBarActive = false;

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

		#endregion

		#region Input Callback

		private void OnSlash(InputValue value) {
			if (!value.isPressed || !(slashTimer <= 0f)) return;

			slashTimer = slashCooldown;
			SlashAttack();
		}

		private void OnParry(InputValue value) {
			if (!value.isPressed || !(parryTimer <= 0f) || throwInputHeld) return;
			parryCoroutine = StartCoroutine(Parry());
			parryTimer     = parryCooldown;
		}

		private void OnThrow(InputValue value) {
			throwInputHeld = value.isPressed;
		}

		private void OnMousePosition(InputValue value) {
			mousePositionInput = value.Get<Vector2>();
		}

		private void OnAim(InputValue value) {
			aimInput = value.Get<Vector2>();
		}

		private void OnParryBar(InputValue value) {
			ActivateParryBar();
		}

		private void OnDrawGizmos() {
			Gizmos.color = Color.red;
			if (!PlayerController.Instance) return;

			Gizmos.DrawLine(transform.position, mouseVector);
		}

		#endregion
	}
}