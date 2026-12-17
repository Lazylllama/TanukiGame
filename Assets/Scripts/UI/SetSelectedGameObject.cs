using System;
using Logic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace UI {
	public class SetSelectedGameObject : MonoBehaviour {
		private void LateUpdate() {
			var eventSystem = EventSystem.current;
			if (!eventSystem || !InputHandler.Instance) return;

			if (!InputHandler.Instance.UsingGamepad) {
				eventSystem.SetSelectedGameObject(null);
				return;
			}

			var selected = eventSystem.currentSelectedGameObject;
			if (!selected || !selected.activeInHierarchy) {
				eventSystem.SetSelectedGameObject(gameObject);
			}
		}
	}
}