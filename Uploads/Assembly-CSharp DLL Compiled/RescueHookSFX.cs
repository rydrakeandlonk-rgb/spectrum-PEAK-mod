using UnityEngine;

public class RescueHookSFX : MonoBehaviour
{
	public LineRenderer lR;

	public Transform hookPoint;

	public SFX_Instance[] reAttatch;

	public AudioSource loop;

	public bool t;

	private void Update()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (hookPoint.localPosition.x != 0f)
		{
			t = true;
		}
		if (t && hookPoint.localPosition.x == 0f)
		{
			t = false;
			for (int i = 0; i < reAttatch.Length; i++)
			{
				reAttatch[i].Play(((Component)this).transform.position);
			}
		}
		if (((Renderer)lR).enabled)
		{
			loop.volume = 0.45f;
			AudioSource val = loop;
			val.pitch += Time.deltaTime / 2f;
			if (loop.pitch > 2f)
			{
				loop.pitch = 2f;
			}
		}
		else
		{
			loop.volume = 0f;
			loop.pitch = 1f;
		}
	}
}
