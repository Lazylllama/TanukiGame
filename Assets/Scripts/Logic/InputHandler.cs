using System;
using Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Logic {
	public class InputHandler : MonoBehaviour {
		private InputDevice currentInputDevice;
		private PlayerInput playerInput;

		private void Start() {
			playerInput = PlayerController.Instance.PlayerInput;
		}

		private void Update() {
			currentInputDevice = playerInput.devices[0];
			var testAction = playerInput.actions["Slash"];
			Debug.Log($"{testAction.expectedControlType}");
		}
	}
}