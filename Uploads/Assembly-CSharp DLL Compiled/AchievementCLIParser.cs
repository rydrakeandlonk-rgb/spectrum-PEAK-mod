using System;
using System.Collections.Generic;
using Zorro.Core.CLI;

[TypeParser(typeof(ACHIEVEMENTTYPE))]
public class AchievementCLIParser : CLITypeParser
{
	public override object Parse(string str)
	{
		if (Enum.TryParse<ACHIEVEMENTTYPE>(str, out var result))
		{
			return result;
		}
		return ACHIEVEMENTTYPE.NONE;
	}

	public override List<ParameterAutocomplete> FindAutocomplete(string parameterText)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		List<ParameterAutocomplete> list = new List<ParameterAutocomplete>();
		ACHIEVEMENTTYPE[] array = (ACHIEVEMENTTYPE[])Enum.GetValues(typeof(ACHIEVEMENTTYPE));
		for (int i = 0; i < array.Length; i++)
		{
			ACHIEVEMENTTYPE aCHIEVEMENTTYPE = array[i];
			list.Add(new ParameterAutocomplete(aCHIEVEMENTTYPE.ToString()));
		}
		return list;
	}
}
