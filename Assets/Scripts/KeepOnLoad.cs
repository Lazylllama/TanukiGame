using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class KeepOnLoad : MonoBehaviour {
	[SerializeField] private bool checkForDuplicates;

	private static readonly List<GameObject> Kept = new();

	private void Awake() {
		if (checkForDuplicates) {
			if (Kept.Any(kept => kept && kept.name == gameObject.name)) {
				Destroy(gameObject);
				return;
			}

			Kept.Add(gameObject);
		}

		DontDestroyOnLoad(gameObject);
	}

	public static void DestroyAll() {
		foreach (var gameObject in Kept.Where(gameObject => gameObject)) Destroy(gameObject);
		Kept.Clear();
	}
}