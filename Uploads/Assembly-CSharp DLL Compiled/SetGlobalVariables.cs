using UnityEngine;

public class SetGlobalVariables : MonoBehaviour
{
	public StringAndFloat[] globalVariables;

	private void Start()
	{
		StringAndFloat[] array = globalVariables;
		foreach (StringAndFloat stringAndFloat in array)
		{
			PlayerPrefs.SetFloat(stringAndFloat.name, stringAndFloat.value);
		}
	}
}
