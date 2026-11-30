using System;

[Serializable]
public class StringAndFloat
{
	public string name;

	public float value;

	public StringAndFloat(string name, float value)
	{
		this.name = name;
		this.value = value;
	}
}
