using UnityEngine;
using pworld.Scripts.Extensions;

public class SetCharacterPosition : MonoBehaviour
{
	public GameObject characterPrefab;

	private void Go()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		characterPrefab.transform.position = ((Component)this).transform.position;
		PExt.SaveObj((Object)(object)characterPrefab);
	}

	private void Start()
	{
	}

	private void Update()
	{
	}
}
