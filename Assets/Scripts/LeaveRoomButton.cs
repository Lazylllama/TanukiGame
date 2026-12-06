using System;
using Logic;
using UnityEngine;
using UnityEngine.UIElements;
using Button = UnityEngine.UI.Button;

public class LeaveRoomButton : MonoBehaviour {
	private void Start() {
		var leaveButton = GetComponent<Button>();
		leaveButton.onClick.AddListener((GameManager.Instance.LoadRoom));
	}
}