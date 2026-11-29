using System;
using System.Collections.Generic;
using UnityEngine;

public class Action_ClearAllStatus : ItemAction
{
	public bool excludeCurse = true;

	public List<CharacterAfflictions.STATUSTYPE> otherExclusions = new List<CharacterAfflictions.STATUSTYPE>();

	private List<CharacterAfflictions.STATUSTYPE> defaultExclusions = new List<CharacterAfflictions.STATUSTYPE>
	{
		CharacterAfflictions.STATUSTYPE.Weight,
		CharacterAfflictions.STATUSTYPE.Petrify,
		CharacterAfflictions.STATUSTYPE.Arrow,
		CharacterAfflictions.STATUSTYPE.Thorns
	};

	public override void RunAction()
	{
		int num = Enum.GetNames(typeof(CharacterAfflictions.STATUSTYPE)).Length;
		for (int i = 0; i < num; i++)
		{
			CharacterAfflictions.STATUSTYPE sTATUSTYPE = (CharacterAfflictions.STATUSTYPE)i;
			if (!defaultExclusions.Contains(sTATUSTYPE) && (!excludeCurse || sTATUSTYPE != CharacterAfflictions.STATUSTYPE.Curse) && !otherExclusions.Contains(sTATUSTYPE))
			{
				character.refs.afflictions.SubtractStatus(sTATUSTYPE, Mathf.Abs(5));
			}
		}
	}
}
