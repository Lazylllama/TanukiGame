using System;
using System.Collections;
using System.Linq;
using FMODUnity;
using Logic;
using Player;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

namespace Player {
	public class PlayerController : MonoBehaviour {
		public static           PlayerController Instance;
		private static readonly int              FlashAmount = Shader.PropertyToID("_FlashAmount");

		#region Fields

		[Header("Movement settings")]
		[SerializeField] private float moveSpeed;
		[SerializeField] private float jumpForce;
		[SerializeField] private float normalGravity;
		[SerializeField] private float coyoteTime;
		[SerializeField] private float jumpBufferTime;
		[SerializeField] private float acceleration;
		[SerializeField] private float deceleration;
		[SerializeField] private float velPower;

		[Header("Dash settings")]
		[SerializeField] private float dashForce;
		[SerializeField] private float dashCooldown;
		[SerializeField] private float dashLength;

		[Header("Misc settings")]
		[SerializeField] private float groundCheckDistance;
		[SerializeField] private float flashDuration = 0.15f;

		[Header("FMOD")]
		[SerializeField] private EventReference dashSound;


		[Header("States")]
		//? Getters and setters
		[field: SerializeField]
		public MovingStates MovingState { get;                             set; }
		public                         bool        IsLookingRight   { get; private set; } = true;
		public                         bool        GetIsGrounded()  => IsGrounded();
		[field: SerializeField] public bool        KnockbackActive  { get;         set; }
		public                         Vector2     ExtraForce       { private get; set; }
		public                         Rigidbody2D PlayerRb         { get;         set; }
		public                         bool        MovementDisabled { get;         set; }
		public                         PlayerInput PlayerInput      { get;         private set; }
		public                         bool        IsDoingWalkIn    { get;         private set; }

		//? Private floats
		private                  float dashTimer;
		private                  float coyoteTimer;
		[SerializeField] private float jumpBufferTimer;
		private                  float fallSpeedDampingChangeThreshold;
		private                  float hitFlash;

		//? Private ints

		//? Private bools
		private                  bool jumpPressed;
		private                  bool dashPressed;
		private                  bool dashActive;
		private                  bool descendPressed;
		[SerializeField] private bool collidingWithPlatform;

		//? Components
		private CapsuleCollider2D  playerCollider;
		private CameraFollowObject cameraFollowObject;
		private Material[]         hitFlashMaterials;
		public  Animator           playerAnimator;

		//? Private vectors
		private Vector2 moveVector;

		//? Private coroutines
		private Coroutine dashCoroutine;
		private Coroutine descendPlatformCoroutine;

		//? Enums
		public enum MovingStates {
			Idle,
			Moving,
			Jumping,
			Falling,
			Dashing,
			Parrying,
			Knockback
		}

		#endregion

		#region Unity Functions

		private void Awake() {
			if (Instance != null) {
				Destroy(gameObject);
			} else {
				Instance = this;
			}

			PlayerRb           = GetComponent<Rigidbody2D>();
			playerCollider     = GetComponent<CapsuleCollider2D>();
			cameraFollowObject = FindAnyObjectByType<CameraFollowObject>();
			hitFlashMaterials  = GetComponentsInChildren<SpriteRenderer>().Select(sr => sr.material).ToArray();
			playerAnimator     = GetComponentInChildren<Animator>();
			PlayerInput        = GetComponent<PlayerInput>();
		}

		private void Start() {
			fallSpeedDampingChangeThreshold = CameraManager.Instance.fallSpeedDampingChangeThreshold;
		}

		private void Update() {
			StateChanger();
			HandleCooldowns();
			AnimationHandler();
			PlatformDetecting();

			if (PlayerRb.linearVelocityY < fallSpeedDampingChangeThreshold) {
				CameraManager.Instance.LerpYDamping(true);
			} else if (PlayerRb.linearVelocityY >= 0f) {
				CameraManager.Instance.LerpYDamping(false);
			}
		}

		private void FixedUpdate() {
			CheckSpriteFlip();
			MovementHandler();
		}

		#endregion

		private void MovementHandler() {
			if (dashActive) return;

			if (MovingState == MovingStates.Knockback) return;
			var targetSpeed = moveVector.x * GameManager.Instance.PlayerStats.Get(Stat.MoveSpeed, moveSpeed);

			var speedDif = targetSpeed - PlayerRb.linearVelocity.x;

			var accelRate = (Mathf.Abs(targetSpeed) > 0.01f) ? acceleration : deceleration;

			var movement = Mathf.Abs(speedDif) * accelRate * Mathf.Sign(speedDif);

			PlayerRb.AddForce(movement * Vector2.right);

			if (ExtraForce.x != 0) PlayerRb.linearVelocityX = ExtraForce.x;
			if (ExtraForce.y != 0) PlayerRb.linearVelocityY = ExtraForce.y;

			if (!(jumpBufferTimer >= 0) || !(coyoteTimer > 0)) return;
			coyoteTimer              = 0f;
			jumpBufferTimer          = 0f;
			jumpPressed              = false;
			PlayerRb.linearVelocityY = jumpForce;
			playerAnimator.SetTrigger("IsJumping");
		}

		private IEnumerator Dash() {
			dashPressed = false;
			dashActive  = true;
			var currentFacingDirection = IsLookingRight ? 1 : -1;
			var dashLengthTimer        = dashLength;
			PlayerRb.gravityScale = 0f;

			InputHandler.Instance.Rumble(0.15f, 0.3f, 0.1f);
			CameraManager.Instance.ShakeCamera(new Vector3(currentFacingDirection, 0f, 0f),
			                                   CameraManager.CameraShakeType.Bounce);
			RuntimeManager.PlayOneShot(dashSound, transform.position);
			playerAnimator.SetTrigger("IsDashing");


			while (dashLengthTimer > 0) {
				dashLengthTimer -= Time.deltaTime;

				PlayerRb.linearVelocityX = dashForce * currentFacingDirection;
				PlayerRb.linearVelocityY = 0f;
				yield return null;
			}

			PlayerRb.gravityScale = normalGravity;
			dashActive            = false;
			dashCoroutine         = null;
		}

		private IEnumerator PlatformDescend(Collider2D collider) {
			collider.isTrigger = true;
			while (collidingWithPlatform) {
				collider.isTrigger = true;
				yield return null;
			}

			collider.isTrigger       = false;
			descendPlatformCoroutine = null;
		}


		private void CheckSpriteFlip() {
			if (dashActive) return;
			var oldDirection = IsLookingRight;
			IsLookingRight = moveVector.x switch {
				> 0 => true,
				< 0 => false,
				_   => IsLookingRight
			};

			if (oldDirection == IsLookingRight) return;
			cameraFollowObject.CallTurn();

			var rotator = new Vector3(transform.rotation.x, IsLookingRight ? 0f : 180f, transform.rotation.z);
			transform.rotation = Quaternion.Euler(rotator);
		}

		private void HandleCooldowns() {
			if (IsGrounded()) {
				coyoteTimer = coyoteTime;
			} else {
				coyoteTimer -= Time.deltaTime;
			}

			if (jumpPressed) {
				jumpBufferTimer = jumpBufferTime;
				jumpPressed     = false;
			} else {
				jumpBufferTimer -= Time.deltaTime;
			}

			dashTimer -= Time.deltaTime;
		}

		private bool IsGrounded() {
			var boxSize   = new Vector2(playerCollider.size.x * 0.5f, playerCollider.size.y * 0.5f);
			var boxCenter = (Vector2)transform.position + new Vector2(0, -playerCollider.size.y / 2);
			var hit = Physics2D.BoxCast(boxCenter, boxSize, 0, Vector2.down,
			                            groundCheckDistance, LayerMask.GetMask("Ground", "Platform"));
			return hit.collider;
		}

		private void StateChanger() {
			if (!KnockbackActive) {
				if (Mathf.Abs(PlayerRb.linearVelocity.x) < 0.01f && IsGrounded()) MovingState  = MovingStates.Idle;
				if (Mathf.Abs(PlayerRb.linearVelocity.x) > 0.01f && IsGrounded()) MovingState  = MovingStates.Moving;
				if (PlayerRb.linearVelocity.y            > 0f    && !IsGrounded()) MovingState = MovingStates.Jumping;
				if (PlayerRb.linearVelocity.y            < 0f    && !IsGrounded()) MovingState = MovingStates.Falling;
				if (dashActive) MovingState                                                    = MovingStates.Dashing;
				if (PlayerCombat.Instance.IsParrying) MovingState                              = MovingStates.Parrying;
			} else MovingState = MovingStates.Knockback;
		}

		private void AnimationHandler() {
			playerAnimator.SetBool("IsIdle",    MovingState == MovingStates.Idle);
			playerAnimator.SetBool("IsMoving",  MovingState == MovingStates.Moving);
			playerAnimator.SetBool("IsFalling", MovingState == MovingStates.Falling);
		}


		private void PlatformDetecting() {
			var boxSize   = new Vector2(playerCollider.size.x, playerCollider.size.y);
			var boxCenter = (Vector2)transform.position;
			var hit = Physics2D.BoxCast(boxCenter, boxSize, 0, Vector2.down,
			                            groundCheckDistance, LayerMask.GetMask("Platform"));
			if (hit.collider) {
				collidingWithPlatform = true;
				if (descendPlatformCoroutine == null && descendPressed) {
					descendPlatformCoroutine = StartCoroutine(PlatformDescend(hit.collider));
				}
			} else {
				collidingWithPlatform = false;
			}
		}

		/// <summary>
		/// Needs something else to enable movement afterwards
		/// </summary>
		/// <param name="targetPosition">Where to walk to</param>
		/// <returns></returns>
		public IEnumerator PlayerWalkIn(Vector3 targetPosition) {
			IsDoingWalkIn    = true;
			MovementDisabled = true;

			yield return new WaitForSecondsRealtime(1f);

			while (Vector3.Distance(transform.position,
			                        new Vector3(targetPosition.x, transform.position.y, transform.position.z)) >
			       0.25f) {
				moveVector = Mathf.Clamp(targetPosition.x - transform.position.x, -0.1f, 0.1f) * Vector2.right;
				yield return null;
			}

			moveVector = Vector2.zero;

			GameManager.Instance.GameActive = true;
		}

		#region Input Callbacks

		private void OnMove(InputValue value) {
			moveVector = MovementDisabled ? new Vector2(0, 0) : value.Get<Vector2>();
			moveVector.Normalize();
		}

		private void OnJump(InputValue value) {
			jumpPressed = !MovementDisabled && value.isPressed;
		}

		private void OnDash(InputValue value) {
			dashPressed = !MovementDisabled && value.isPressed;
			if (!dashPressed || dashTimer > 0 || dashCoroutine != null) return;
			dashTimer     = dashCooldown;
			dashCoroutine = StartCoroutine(Dash());
		}

		private void OnDescend(InputValue value) {
			descendPressed = !MovementDisabled && value.isPressed;
		}

		#endregion
	}
}