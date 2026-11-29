using UnityEngine;

namespace Peak;

public class ScoutMasterLandReact : MonoBehaviour
{
	public Animator[] scouts;

	public bool react;

	private void Update()
	{
		for (int i = 0; i < scouts.Length; i++)
		{
			if (Object.op_Implicit((Object)(object)scouts[i]))
			{
				scouts[i].SetBool("Scout Master", react);
			}
		}
	}
}
