using UnityEngine;

public class SFXOnChildCount : MonoBehaviour
{
	public SFX_Instance[] sfx;

	private int index;

	private void Start()
	{
		index = ((Component)this).transform.childCount;
	}

	private void Update()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (index != ((Component)this).transform.childCount)
		{
			for (int i = 0; i < sfx.Length; i++)
			{
				sfx[i].Play();
			}
		}
		index = ((Component)this).transform.childCount;
	}
}
