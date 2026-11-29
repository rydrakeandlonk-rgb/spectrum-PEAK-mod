using System.Collections.Generic;
using UnityEngine;

namespace Peak.Development;

public class FieldOfViewTester : MonoBehaviour
{
	private List<Character> ScoutsThatCanSeeMe = new List<Character>();

	private MeshRenderer _renderer;

	private void Start()
	{
		_renderer = ((Component)this).GetComponent<MeshRenderer>();
	}

	private void Update()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		ScoutsThatCanSeeMe.Clear();
		foreach (Character allPlayerCharacter in PlayerHandler.GetAllPlayerCharacters())
		{
			if (MainCamera.PointWouldBeInFieldOfView(((Component)allPlayerCharacter.GetBodypartRig(BodypartType.Head)).transform, ((Component)this).transform.position))
			{
				ScoutsThatCanSeeMe.Add(allPlayerCharacter);
			}
		}
		if (ScoutsThatCanSeeMe.Count == 0)
		{
			((Renderer)_renderer).material.color = Color.white;
		}
		if (ScoutsThatCanSeeMe.Count == 1)
		{
			((Renderer)_renderer).material.color = Color.yellow;
		}
		if (ScoutsThatCanSeeMe.Count == 2)
		{
			((Renderer)_renderer).material.color = Color.green;
		}
	}
}
