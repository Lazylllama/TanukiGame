using System;
using UnityEngine;

public class Lever : MonoBehaviour {
	public bool isActivated;

	private Animator leverAnimator;

	private void Start() {
		leverAnimator = GetComponentInChildren<Animator>();
	}

	private void OnTriggerEnter2D(Collider2D other) {
		if (other.gameObject.layer != LayerMask.NameToLayer("SakeBottle")) return;
		isActivated = !isActivated;
	}

	private void Update() {
		leverAnimator.SetBool("IsActivated", isActivated);
	}
}