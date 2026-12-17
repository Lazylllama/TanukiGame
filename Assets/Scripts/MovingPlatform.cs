using System;
using Unity.VisualScripting;
using UnityEngine;

public class MovingPlatform : MonoBehaviour {
	[SerializeField] private GameObject   platformGrid;
	[SerializeField] private float        moveSpeed;
	[SerializeField] private GameObject[] waypoints;

	private                  float distanceToWaypoint;
	[SerializeField] private int   nextWaypoint = 1;

	private void FixedUpdate() {
		distanceToWaypoint =
			Vector2.Distance(platformGrid.transform.position, waypoints[nextWaypoint].transform.position);

		platformGrid.transform.position =
			Vector2.MoveTowards(platformGrid.transform.position, waypoints[nextWaypoint].transform.position, moveSpeed);

		if ((distanceToWaypoint > 0.3)) return;
		switch (nextWaypoint) {
			case 1:
				nextWaypoint = 0;
				return;
			case 0:
				nextWaypoint = 1;
				break;
		}
	}
}