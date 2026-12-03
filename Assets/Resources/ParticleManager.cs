using System;
using UnityEngine;

public class ParticleManager : MonoBehaviour {
	public static ParticleManager Instance;

	[Header("Particles")]
	[SerializeField] private ParticleSystem sakeBottleParticle;
	[SerializeField] private ParticleSystem slashHitParticle;

	public ParticleSystem SakeBottleParticle => sakeBottleParticle;
	public ParticleSystem SlashHitParticle   => slashHitParticle;

	private void Awake() {
		if (Instance == null) {
			Instance = this;
		} else {
			Destroy(this);
		}

		DontDestroyOnLoad(gameObject);
	}

	public void PlayParticleEffect(ParticleSystem particle, Transform hitTransform, int direction) {
		var spawnedParticle      = Instantiate(particle, hitTransform.position, hitTransform.rotation);
		var spawnedParticleShape = spawnedParticle.shape;
		var rotation             = spawnedParticleShape.rotation;
		rotation.y                    = direction;
		spawnedParticleShape.rotation = rotation;
	}
}