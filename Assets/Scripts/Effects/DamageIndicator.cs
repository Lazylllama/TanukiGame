using TMPro;
using UnityEngine;

namespace Effects {
	public class DamageIndicator : MonoBehaviour {
		[SerializeField] private float riseHeight = 1f;
		[SerializeField] private float lifeTime   = 0.5f;

		public static void Spawn(DamageIndicator prefab, Vector3 position, float damage, bool isCritical = false) {
			var offset = new Vector3(Random.Range(-0.3f, 0.3f), 0.5f, 0f);
			var number = Instantiate(prefab, position + offset, Quaternion.identity);
			number.Play(damage, true);
		}

		private void Play(float damage, bool isCritical = false) {
			var text = GetComponent<TextMeshPro>();
			text.text = damage.ToString();

			text.color = isCritical ? Color.red : Color.white;
			var multiplier = isCritical ? 1.5f : 1f;

			Lib.Feel.Punch(transform, transform.localScale, 0.6f * multiplier, 0.25f * multiplier);
			LeanTween.moveY(gameObject, transform.position.y + riseHeight, lifeTime).setEaseOutQuad();
			LeanTween.value(gameObject, 1f, 0f, lifeTime * 0.4f)
			         .setDelay(lifeTime                  * 0.6f)
			         .setOnUpdate(alpha => text.alpha = alpha)
			         .setOnComplete(() => Destroy(gameObject));
		}
	}
}