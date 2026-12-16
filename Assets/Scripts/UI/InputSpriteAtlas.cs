using System;
using Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Layouts;

namespace UI {
	[CreateAssetMenu(fileName = "InputSpriteAtlas", menuName = "Scriptable Objects/InputSpriteAtlas")]
	public class InputSpriteAtlas : ScriptableObject {
		[Serializable]
		public struct InputSprite {
			[InputControl] public string controlPath;
			public                Sprite sprite;
		}

		[SerializeField] private InputSprite[] inputSprites;

		public Sprite GetSprite(InputAction action) {
			foreach (var binding in action.bindings) {
				foreach (var entry in inputSprites) {
					if (entry.controlPath == binding.effectivePath) return entry.sprite;
				}
			}

			Debug.LogWarning($"No sprite found for action '{action.name}' with device '{PlayerController.Instance.PlayerInput.currentControlScheme}'");
			return null;
		}
	}
}