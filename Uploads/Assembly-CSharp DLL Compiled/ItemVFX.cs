using UnityEngine;

public class ItemVFX : MonoBehaviour
{
	protected Item item;

	public bool shake;

	public float shakeAmount = 1f;

	public float castProgress;

	public AudioSource shakeSFX;

	public SFX_Instance[] doneSFX;

	protected virtual void Start()
	{
		item = ((Component)this).GetComponent<Item>();
		if ((Object)(object)item.holderCharacter == (Object)null)
		{
			((Behaviour)this).enabled = false;
		}
	}

	protected virtual void Update()
	{
		Shake();
		shakeSFX.volume = item.castProgress / 2f;
		shakeSFX.pitch = 1f + item.castProgress;
	}

	protected virtual void Shake()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (!item.finishedCast)
		{
			GamefeelHandler.instance.AddPerlinShake(item.castProgress * shakeAmount * Time.deltaTime * 60f);
		}
		if (item.finishedCast)
		{
			for (int i = 0; i < doneSFX.Length; i++)
			{
				doneSFX[i].Play(((Component)this).transform.position);
			}
		}
		castProgress = item.castProgress;
	}
}
