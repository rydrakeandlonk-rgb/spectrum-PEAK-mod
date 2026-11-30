using System;
using System.Collections.Generic;
using Zorro.Core.CLI;

[TypeParser(typeof(RunSettings.SETTINGTYPE))]
public class RunSettingCLIParser : CLITypeParser
{
	public override object Parse(string str)
	{
		return Enum.Parse(typeof(RunSettings.SETTINGTYPE), str);
	}

	public override List<ParameterAutocomplete> FindAutocomplete(string parameterText)
	{
		return RunSettings.GetAutocompleteOptions(parameterText);
	}
}
