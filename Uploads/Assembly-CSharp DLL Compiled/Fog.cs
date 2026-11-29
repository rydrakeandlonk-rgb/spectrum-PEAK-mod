using System;
using Photon.Pun;
using UnityEngine;

public class Fog : MonoBehaviour
{
	public float fogHeight;

	public float fogSpeed = 0.4f;

	public float amount;

	private static readonly int FogHeight = Shader.PropertyToID("FogHeight");

	private Transform[] stops;

	private int currentStop;

	private float sinceStop;

	public float maxWaitTime = 180f;

	public float startMoveHeightThreshold = 60f;

	private bool waiting;

	private PhotonView view;

	public ParticleSystem fogParticles;

	private float syncCounter;

	private bool IsInFog
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			return Character.localCharacter.Center.y < ((Component)this).transform.position.y;
		}
	}

	private void Start()
	{
		view = ((Component)this).GetComponent<PhotonView>();
	}

	private void Update()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)Character.localCharacter == (Object)null)
		{
			return;
		}
		if (stops == null)
		{
			((Behaviour)this).enabled = false;
			return;
		}
		Movement();
		MakePlayerCold();
		ApplyVisuals();
		if (view.IsMine)
		{
			Sync();
		}
		if (!((Object)(object)fogParticles == (Object)null))
		{
			((Component)fogParticles).transform.position = Character.localCharacter.Center;
			if (IsInFog)
			{
				fogParticles.Play();
				Character.localCharacter.data.isInFog = true;
			}
			else
			{
				fogParticles.Stop();
				Character.localCharacter.data.isInFog = false;
			}
		}
	}

	private void Sync()
	{
		syncCounter += Time.deltaTime;
		if (syncCounter > 5f)
		{
			syncCounter = 0f;
			view.RPC("RPCA_SyncFog", (RpcTarget)1, new object[1] { fogHeight });
		}
	}

	private void ApplyVisuals()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).transform.position = new Vector3(Character.localCharacter.Center.x, fogHeight, Mathf.Clamp(Character.localCharacter.Center.z, -10000f, 870f));
		Shader.SetGlobalFloat(FogHeight, ((Component)this).transform.position.y);
	}

	private void MakePlayerCold()
	{
		if (!((Object)(object)Character.localCharacter == (Object)null) && IsInFog)
		{
			if (Character.localCharacter.data.isSkeleton)
			{
				float num = amount / 8f * Time.deltaTime;
				Character.localCharacter.refs.afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.Injury, num);
			}
			else
			{
				Character.localCharacter.refs.afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.Cold, amount * Time.deltaTime);
			}
		}
	}

	private void Movement()
	{
		if (waiting)
		{
			Wait();
		}
		else
		{
			Move();
		}
	}

	private void Wait()
	{
		if (view.IsMine)
		{
			sinceStop += Time.deltaTime;
			if (TimeToMove() || PlayersHaveMovedOn())
			{
				view.RPC("RPCA_Resume", (RpcTarget)0, Array.Empty<object>());
			}
		}
	}

	private bool TimeToMove()
	{
		if (sinceStop > maxWaitTime)
		{
			return currentStop > 0;
		}
		return false;
	}

	private bool PlayersHaveMovedOn()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (Character.AllCharacters.Count == 0)
		{
			return false;
		}
		float num = StopHeight() + startMoveHeightThreshold;
		for (int i = 0; i < Character.AllCharacters.Count; i++)
		{
			if (Character.AllCharacters[i].Center.y < num)
			{
				return false;
			}
		}
		return true;
	}

	[PunRPC]
	private void RPCA_Resume()
	{
		currentStop++;
		waiting = false;
		GUIManager.instance.TheFogRises();
	}

	private void Move()
	{
		if (currentStop < stops.Length)
		{
			fogHeight += Time.deltaTime * fogSpeed;
			if (fogHeight > StopHeight())
			{
				Stop();
			}
		}
	}

	private void Stop()
	{
		sinceStop = 0f;
		waiting = true;
	}

	private float StopHeight()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		return ((Component)stops[currentStop]).transform.position.y;
	}

	[PunRPC]
	public void RPCA_SyncFog(float setHeight)
	{
		fogHeight = setHeight;
	}
}
