using System;
using System.Collections.Generic;
using UnityEngine;

namespace Player {
	//! DO NOT REMOVE OR ADD, THEESE ARE SAVED AS INDEX INTS CAUSE ENUM DUM DUM 
	public enum Stat {
		HealthBoost, // literally just to get the stat modified call
		XpGain,
		Luck,
		CritChance,
		MoveSpeed,
		ExtraHearts,
		ThrowDamage,
		MeleeDamage,
	}

	//! DO NOT REMOVE OR ADD, THESE ARE SAVED AS INDEX INTS CAUSE ENUM DUM DUM 
	public enum Upgrade {
		Molotov,
		RiskyGamble,
		ParryShield,
		ParryDeflect,
		CursedSword
		
	}


	[Serializable]
	public struct StatModifier {
		public Stat  stat;
		public float flat;
		public float percent;
	}

	public class PlayerStats {
		private readonly Dictionary<Stat, float> flatModifiers    = new Dictionary<Stat, float>();
		private readonly Dictionary<Stat, float> percentModifiers = new Dictionary<Stat, float>();

		private readonly List<Upgrade> playerUpgrades = new();

		public event Action<Stat> OnStatsChanged;

		public void AddStatModifier(StatModifier modifier) {
			flatModifiers[modifier.stat]    = flatModifiers.GetValueOrDefault(modifier.stat)    + modifier.flat;
			percentModifiers[modifier.stat] = percentModifiers.GetValueOrDefault(modifier.stat) + modifier.percent;
			OnStatsChanged?.Invoke(modifier.stat);
		}

		public float Get(Stat stat, float baseValue) {
			return (baseValue + flatModifiers.GetValueOrDefault(stat)) *
			       (1f        + (percentModifiers.GetValueOrDefault(stat) / 100f));
		}

		public void UnlockUpgrade(Upgrade upgrade) {
			playerUpgrades.Add(upgrade);
		}

		public bool HasUpgrade(Upgrade upgrade) {
			return playerUpgrades.Contains(upgrade);
		}

		public List<Upgrade> GetAllUpgrades() {
			return playerUpgrades;
		}
	}
}