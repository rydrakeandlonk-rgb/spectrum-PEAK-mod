using System.Collections.Generic;
using UnityEngine;

namespace Peak;

public class GenericOptimizer : MonoBehaviour
{
	private bool scriptsEnabled;

	public float rangeToDisableScripts = float.PositiveInfinity;

	public List<MonoBehaviour> scriptsToDisable;

	public List<Animator> animatorsToDisable;

	private bool _tfIsCached;

	private Transform _tfCached;

	private Transform transform
	{
		get
		{
			if (!_tfIsCached)
			{
				_tfCached = ((Component)this).transform;
				_tfIsCached = true;
			}
			return _tfCached;
		}
	}

	private void Awake()
	{
		scriptsEnabled = true;
		ItemOptimizationManager.RegisterGeneric(this);
	}

	private void OnDestroy()
	{
		ItemOptimizationManager.DeregisterGeneric(this);
	}

	public virtual void UpdateOptimization()
	{
		if (scriptsEnabled && ReadyToDisable())
		{
			SetScriptsEnabled(enabled: false);
			scriptsEnabled = false;
		}
		else if (!scriptsEnabled && ReadyToEnable())
		{
			SetScriptsEnabled(enabled: true);
			scriptsEnabled = true;
		}
	}

	public virtual void SetScriptsEnabled(bool enabled)
	{
		foreach (MonoBehaviour item in scriptsToDisable)
		{
			((Behaviour)item).enabled = enabled;
		}
		foreach (Animator item2 in animatorsToDisable)
		{
			((Behaviour)item2).enabled = enabled;
		}
	}

	public virtual bool ReadyToDisable()
	{
		return !AnyCharacterWithinRange(rangeToDisableScripts);
	}

	public virtual bool ReadyToEnable()
	{
		return AnyCharacterWithinRange(rangeToDisableScripts);
	}

	public bool AnyCharacterWithinRange(float range)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		float num = range * range;
		Vector3 position = transform.position;
		List<Character> allCharacters = Character.AllCharacters;
		for (int i = 0; i < allCharacters.Count; i++)
		{
			Character character = allCharacters[i];
			if (!character.data.dead)
			{
				Vector3 val = character.Center - position;
				if (val.sqrMagnitude < num)
				{
					return true;
				}
			}
		}
		return false;
	}
}
