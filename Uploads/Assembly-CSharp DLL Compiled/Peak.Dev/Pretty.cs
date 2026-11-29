namespace Peak.Dev;

public static class Pretty
{
	public static string Print(object obj)
	{
		if (obj == null)
		{
			return "NULL";
		}
		if (obj is IPrettyPrintable prettyPrintable)
		{
			return prettyPrintable.ToPrettyString();
		}
		if (obj is float[] array && array.Length == CharacterAfflictions.NumStatusTypes)
		{
			return CharacterAfflictions.PrettyPrintStaminaBar(array);
		}
		return "[UNSUPPORTED PRETTY PRINT]";
	}
}
