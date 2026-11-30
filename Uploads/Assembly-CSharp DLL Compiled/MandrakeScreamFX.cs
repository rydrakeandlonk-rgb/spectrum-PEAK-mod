using UnityEngine;

public class MandrakeScreamFX : MonoBehaviour
{
	public ParticleSystem vfx;

	public SFX_Instance sfxScream;

	public AudioSource source;

	private TrackNetworkedObject tracker;

	private Mandrake mandrake;

	private SFX_Player.SoundEffectHandle handle;

	private bool screaming;

	private void Awake()
	{
		tracker = ((Component)this).GetComponent<TrackNetworkedObject>();
	}

	private void Update()
	{
		if (!Object.op_Implicit((Object)(object)tracker.trackedObject))
		{
			return;
		}
		if ((Object)(object)mandrake == (Object)null)
		{
			mandrake = ((Component)tracker.trackedObject).GetComponent<Mandrake>();
		}
		if ((Object)(object)mandrake == (Object)null || mandrake.item.cooking.timesCookedLocal > 0)
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
		}
		else if (screaming)
		{
			if (!mandrake.screaming)
			{
				EndScreamFX();
			}
		}
		else if (mandrake.screaming)
		{
			StartScreamFX();
		}
	}

	public void StartScreamFX()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		screaming = true;
		vfx.Play();
		sfxScream.PlayFromSource(((Component)this).transform.position, source);
	}

	public void EndScreamFX()
	{
		screaming = false;
		vfx.Stop();
	}

	private void OnDestroy()
	{
		if (handle != null)
		{
			source.Stop();
		}
	}
}
