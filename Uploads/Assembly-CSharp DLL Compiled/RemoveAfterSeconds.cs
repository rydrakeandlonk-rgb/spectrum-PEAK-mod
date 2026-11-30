using Photon.Pun;
using UnityEngine;

public class RemoveAfterSeconds : MonoBehaviour
{
	public float seconds = 5f;

	public bool shrink;

	public bool photonRemove;

	private PhotonView view;

	private void Start()
	{
		if (photonRemove)
		{
			view = ((Component)this).GetComponent<PhotonView>();
		}
	}

	public void Config(bool setShrink, float setSeconds)
	{
		seconds = setSeconds;
		shrink = setShrink;
	}

	private void Update()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (seconds < 0f)
		{
			if (shrink && ((Component)this).transform.localScale.x > 0.01f)
			{
				((Component)this).transform.localScale = Vector3.Lerp(((Component)this).transform.localScale, Vector3.zero, Time.deltaTime);
			}
			else if (photonRemove && Object.op_Implicit((Object)(object)view))
			{
				if (view.IsMine)
				{
					PhotonNetwork.Destroy(((Component)this).gameObject);
				}
			}
			else
			{
				Object.Destroy((Object)(object)((Component)this).gameObject);
			}
		}
		else
		{
			seconds -= Time.deltaTime;
		}
	}
}
