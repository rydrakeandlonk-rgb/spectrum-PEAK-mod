using UnityEngine;

public class RopeAudio : MonoBehaviour
{
	public RopeSpool ropeSpool;

	public AudioSource loop1;

	public AudioSource loop2;

	private float prev;

	public SFX_Instance[] min;

	public SFX_Instance[] max;

	private bool t;

	private float startT = 0.5f;

	private void Start()
	{
		prev = ropeSpool.segments;
	}

	private void Update()
	{
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		startT -= Time.deltaTime;
		prev = Mathf.Lerp(prev, ropeSpool.segments, Time.deltaTime * 20f);
		if (!(startT <= 0f))
		{
			return;
		}
		loop1.volume = Mathf.Lerp(loop1.volume, Mathf.Abs(prev - ropeSpool.segments) / 6f, 20f * Time.deltaTime);
		loop1.pitch = Mathf.Lerp(loop1.pitch, 1f + Mathf.Abs(prev - ropeSpool.segments) / 2f, 20f * Time.deltaTime);
		loop2.volume = Mathf.Lerp(loop2.volume, Mathf.Abs(prev - ropeSpool.segments) / 3f, 10f * Time.deltaTime);
		loop2.pitch = Mathf.Lerp(loop2.pitch, 0.25f + Mathf.Abs(prev - ropeSpool.segments) / 2f, 10f * Time.deltaTime);
		if (loop1.volume > 0.075f)
		{
			loop1.volume = 0.075f;
		}
		if (loop2.volume > 0.075f)
		{
			loop2.volume = 0.075f;
		}
		if (!t && ropeSpool.segments == 40f)
		{
			for (int i = 0; i < min.Length; i++)
			{
				min[i].Play(((Component)this).transform.position);
			}
			t = true;
		}
		if (t && ropeSpool.segments == 3f)
		{
			for (int j = 0; j < max.Length; j++)
			{
				max[j].Play(((Component)this).transform.position);
			}
			t = false;
		}
	}
}
