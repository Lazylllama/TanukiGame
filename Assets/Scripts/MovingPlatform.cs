using UnityEngine;
using UnityEngine.InputSystem.Controls;

public class MovingPlatform : MonoBehaviour {
	[SerializeField] private GameObject   platformObject;
	[SerializeField] private Rigidbody2D  platformRb;
	[SerializeField] private float        moveSpeed;
	[SerializeField] private GameObject[] waypoints;

	private                  float distanceToWaypoint;
	private                  float smoothing;
	[SerializeField] private int   nextWaypoint = -1;

	private void FixedUpdate() {
		distanceToWaypoint =
			Vector2.Distance(platformObject.transform.position,
			                 waypoints[nextWaypoint == 1 ? 0 : 1].transform.position);
		smoothing = Mathf.Clamp(distanceToWaypoint, 2, 10);


		platformRb.linearVelocityY = nextWaypoint * moveSpeed * smoothing;

		if ((distanceToWaypoint > 0.3)) return;
		switch (nextWaypoint) {
			case 1:
				nextWaypoint = -1;
				return;
			case -1:
				nextWaypoint = 1;
				break;
		}
	}
}