using System;
using System.Collections;
using Player;
using UnityEngine;

namespace Enemy {
	public class LanternEnemy : MonoBehaviour {
		public enum EnemyStates {
			Idle,
			AwakenedIdle,
			Moving,
			Shooting,
			Knockback
		}

		#region Fields

		[Header("Combat Settings")]
		[SerializeField] private float attackCooldown;
		[SerializeField] private float      fireBallSpeed;
		[SerializeField] private float      attackWindup;
		[SerializeField] private float      detectionRange;
		[SerializeField] private Transform  attackPointTransform;
		[SerializeField] private GameObject fireBall;

		[Header("Movement Settings")]
		[SerializeField] private float moveSpeed;
		[SerializeField] private float acceleration;
		[SerializeField] private float deceleration;
		[SerializeField] private float velPower;
		[SerializeField] private float followRadius;
		[SerializeField] private float fleeRadius;
		[SerializeField] private bool  following;
		[SerializeField] private bool  fleeing;

		[Header("Bobbing Settings")]
		[SerializeField] private float hoverSpeed;
		[SerializeField] private float   bobChangeTime;
		[SerializeField] private float   minPosition;
		[SerializeField] private float   maxPosition;
		[SerializeField] private float   reactionSpeed;
		[SerializeField] private float   upDownBobbingFrequency;
		[SerializeField] private float   upDownBobbingAmount;
		[SerializeField] private Vector2 randomPosition;


		[Header("Recoil Settings")]
		[SerializeField] private float recoilForce;
		[SerializeField] private float recoilLength;
		[SerializeField] private float returnSpeed;

		[SerializeField] private float wallDetectionRadius;

		//? Getters and Setters
		[field: SerializeField] public EnemyStates CurrentEnemyState { get; set; }
		public                         bool        IsKnockbackActive { get; set; }
		public                         bool        isAwakened;


		//? Private floats
		private                  float attackTimer;
		private                  float reactionSpeedTimer;
		[SerializeField] private float bobTimer;
		private                  float speedCurve;
		private                  float CosCurve => Mathf.Cos(speedCurve);

		//? Private bools
		private bool isLookingRight;
		private bool isShooting;
		private bool playerDetected;

		//? Private vectors
		private Vector2 hoverPosition;

		//? Component references
		private                  Rigidbody2D lanternRb;
		private                  Transform   playerTransform;
		[SerializeField] private GameObject  lanternArtGameObject;
		private                  Animator    lanternAnimator;

		//? Coroutines
		private Coroutine shootCoroutine;

		#endregion

		#region Unity Functions

		private void Awake() {
			lanternRb       = GetComponent<Rigidbody2D>();
			lanternAnimator = GetComponentInChildren<Animator>();
			playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
		}

		private void Update() {
			Shooting();
			HandleCooldowns();
			SpriteFlip();
			StateChanger();
			PlayerDetection();
			WallDetection();
		}

		private void FixedUpdate() {
			Movement();
			HandleAnimations();
			UpDownBobbing();
		}

		#endregion

		#region Functions

		private void Movement() {
			if (!isAwakened || CurrentEnemyState == EnemyStates.Knockback) return;
			var playerDirection = (playerTransform.position - gameObject.transform.position).normalized;

			if ((Vector2.Distance(transform.position, playerTransform.position) > followRadius)) {
				if (reactionSpeedTimer > 0f) {
					reactionSpeedTimer -= Time.deltaTime;
				} else following = true;
			} else following = false;

			if (Vector2.Distance(transform.position, playerTransform.position) < followRadius &&
			    Vector2.Distance(transform.position, playerTransform.position) > fleeRadius) {
				playerDirection    = Vector2.zero;
				reactionSpeedTimer = reactionSpeed;
			}

			if ((Vector2.Distance(transform.position, playerTransform.position) < fleeRadius)) {
				if (reactionSpeedTimer > 0f) {
					reactionSpeedTimer -= Time.deltaTime;
				} else {
					following       =  true;
					playerDirection *= -1;
				}
			} else fleeing = false;


			var bobbingVector = new Vector2(PhysicsController(RandomBobbing().x, true,  hoverSpeed),
			                                PhysicsController(RandomBobbing().y, false, hoverSpeed));

			if (fleeing || following) {
				var movementVector = new Vector2(PhysicsController(playerDirection.x, true,  moveSpeed),
				                                 PhysicsController(playerDirection.y, false, moveSpeed));
				lanternRb.AddForce(movementVector);
			}

			lanternRb.AddForce(bobbingVector * 0.2f);
		}

		private float PhysicsController(float playerDirection, bool xMovement, float speed) {
			var targetSpeed = playerDirection * speed;

			var speedDif = targetSpeed - (xMovement ? lanternRb.linearVelocity.x : lanternRb.linearVelocity.y);

			var accelRate = (Mathf.Abs(targetSpeed) > 0.01f) ? acceleration : deceleration;

			var movement = Mathf.Abs(speedDif) * accelRate * Mathf.Sign(speedDif);
			return movement;
		}

		private Vector2 RandomBobbing() {
			if (bobTimer <= 0f) bobTimer = bobChangeTime;
			if (!Mathf.Approximately(bobTimer, bobChangeTime)) return randomPosition;
			Debug.Log("Bob direction change");
			randomPosition = new Vector2(UnityEngine.Random.Range(minPosition, maxPosition),
			                             UnityEngine.Random.Range(minPosition, maxPosition));

			return randomPosition;
		}

		private void UpDownBobbing() {
			speedCurve += Time.deltaTime * upDownBobbingFrequency;

			lanternArtGameObject.transform.localPosition = new Vector3(0, CosCurve * upDownBobbingAmount, 0);
		}


		private void Shooting() {
			if (!isAwakened || following || fleeing) return;
			if (attackTimer <= 0f && shootCoroutine == null) {
				shootCoroutine = StartCoroutine(Shoot());
			}
		}

		private void SpriteFlip() {
			if (!isAwakened) return;
			var playerDirectionX = playerTransform.position.x - transform.position.x;
			isLookingRight = playerDirectionX switch {
				> 0 => true,
				< 0 => false,
				_   => isLookingRight
			};
			var rotator = new Vector3(transform.rotation.x, isLookingRight ? 0f : 180f, transform.rotation.z);
			transform.rotation = Quaternion.Euler(rotator);
		}

		private void HandleCooldowns() {
			attackTimer -= Time.deltaTime;
			bobTimer    -= Time.deltaTime;
		}

		private void OnCollisionEnter2D(Collision2D other) {
			if (!other.gameObject.CompareTag("Player")) return;
			Lib.Combat.CollisionDamage();

			// run on player to avoid enemy dying mid routine
			other.gameObject.GetComponent<PlayerController>()
			     .StartCoroutine(Lib.Combat.PreformedKnockback(other.gameObject.GetComponent<Rigidbody2D>(),
			                                                   other.gameObject,
			                                                   Mathf.Sign(other.transform.position.x -
			                                                              transform.position.x),
			                                                   10, 0.2f));
		}

		private IEnumerator Shoot() {
			isShooting = true;
			lanternAnimator.SetTrigger("Shoot");
			yield return new WaitForSeconds(attackWindup);
			attackTimer = attackCooldown;

			var shootDirection = (playerTransform.position - gameObject.transform.position).normalized;


			var angle        = Mathf.Atan2(shootDirection.y, shootDirection.x) * Mathf.Rad2Deg;
			var rotation     = Quaternion.Euler(0, 0, angle);
			var projectile   = Instantiate(fireBall, attackPointTransform.position, rotation);
			var projectileRb = projectile.GetComponent<Rigidbody2D>();
			projectileRb.linearVelocity = shootDirection * fireBallSpeed;
			isShooting                  = false;
			StartCoroutine(EnemyExtraForce(recoilForce, -shootDirection, recoilLength));


			shootCoroutine = null;
		}

		private IEnumerator EnemyExtraForce(float force, Vector2 direction, float duration) {
			while (duration > 0) {
				duration -= Time.deltaTime;

				lanternRb.AddForce(force * direction, ForceMode2D.Impulse);

				yield return null;
			}

			yield return null;
		}

		private void StateChanger() {
			CurrentEnemyState = isAwakened ? EnemyStates.AwakenedIdle : EnemyStates.Idle;
			if (following || fleeing) CurrentEnemyState = EnemyStates.Moving;
			if (isShooting) CurrentEnemyState           = EnemyStates.Shooting;
			if (IsKnockbackActive) CurrentEnemyState    = EnemyStates.Knockback;
		}

		private void PlayerDetection() {
			if (!playerTransform) return; // idk wierd edge case thing
			if (!(Vector2.Distance(transform.position, playerTransform.position) < detectionRange)) return;
			var hit = Physics2D.Linecast(transform.position, playerTransform.position,
			                             LayerMask.GetMask("Ground", "Player"));
			isAwakened = true;

			playerDetected = hit.collider && hit.collider.gameObject.layer == LayerMask.NameToLayer("Player");
		}

		private void HandleAnimations() {
			lanternAnimator.SetBool("Idling", CurrentEnemyState == EnemyStates.Idle);
			lanternAnimator.SetBool("Moving", CurrentEnemyState == EnemyStates.Moving);
		}

		private void WallDetection() {
			var hit = Physics2D.OverlapCircle(transform.position, wallDetectionRadius, LayerMask.GetMask("Ground"));
		}

		#endregion

		private void OnDrawGizmos() {
			if (playerTransform == null) return;
			Gizmos.color = Color.red;
			Gizmos.DrawWireSphere(playerTransform.position, fleeRadius);

			Gizmos.color = Color.green;
			Gizmos.DrawWireSphere(playerTransform.position, followRadius);
		}
	}
}