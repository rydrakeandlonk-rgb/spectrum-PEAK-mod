using System;
using System.Collections.Generic;
using UnityEngine;

public class GlobalStatusEffects : MonoBehaviour
{
	[Serializable]
	public class Effect
	{
		public CharacterAfflictions.STATUSTYPE type;

		public float amount;

		public float inTime = 60f;
	}

	public List<Effect> effects = new List<Effect>();

	private void Start()
	{
	}

	private void Update()
	{
		foreach (Effect effect in effects)
		{
			foreach (Character allPlayerCharacter in PlayerHandler.GetAllPlayerCharacters())
			{
				allPlayerCharacter.refs.afflictions.AddStatus(effect.type, effect.amount / effect.inTime * Time.deltaTime);
			}
		}
	}
}
