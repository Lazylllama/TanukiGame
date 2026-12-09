using System;
using Player;
using UnityEngine;

public class CrawlEnemy : MonoBehaviour {
	[SerializeField] private float        moveSpeed;
	[SerializeField] private GameObject[] waypoints;

	private float distanceToWaypoint;
	private int   nextWaypoint = 1;

	private void FixedUpdate() {
		MovementHandler();
	}

	private void MovementHandler() {
		distanceToWaypoint = Vector2.Distance(transform.position, waypoints[nextWaypoint].transform.position);

		transform.position =
			Vector2.MoveTowards(transform.position, waypoints[nextWaypoint].transform.position, moveSpeed);

		if (!(distanceToWaypoint < 0.2f)) return;
		var currentRotation = transform.eulerAngles;
		currentRotation.z     += waypoints[nextWaypoint].transform.rotation.eulerAngles.z;
		transform.eulerAngles =  currentRotation;
		ChooseNextWaypoint();
	}

	private void ChooseNextWaypoint() {
		nextWaypoint++;

		if (nextWaypoint >= waypoints.Length) nextWaypoint = 0;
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
}