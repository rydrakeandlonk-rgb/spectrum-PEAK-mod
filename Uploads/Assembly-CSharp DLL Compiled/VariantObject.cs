using UnityEngine;

public class VariantObject : MonoBehaviour
{
	public enum Group
	{
		Default,
		One,
		Two,
		Three
	}

	[Range(0f, 1f)]
	public float spawnChance = 0.5f;

	public Group group;
}
