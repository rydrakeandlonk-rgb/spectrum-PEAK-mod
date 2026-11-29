using System;
using System.Collections;
using System.Collections.Generic;
using Peak.Network;
using Photon.Pun;
using UnityEngine;

namespace Peak.Island;

public class VoiceThief : MonoBehaviour, IOnPhotonViewPreNetDestroy, IPhotonViewCallback
{
	[SerializeField]
	private Animator anim;

	[SerializeField]
	private AnimationCurve mouthResponseCurve;

	[SerializeField]
	private float mouthLerpSpeed = 10f;

	[SerializeField]
	private Transform mouthTransform;

	private int _victimId;

	private bool _isLeaving;

	private bool _wasAssigned;

	private float _lerpedAmplitude;

	private float _remainingInterestedTime = float.MaxValue;

	private PhotonView _networkView;

	private CharacterVoiceTransformProvider _victimTfProvider;

	private AnimatedMouth _victimMouth;

	public static Dictionary<int, VoiceThief> Assignments { get; private set; } = new Dictionary<int, VoiceThief>();

	public bool IsAssigned { get; private set; }

	public bool CurrentlyStealing { get; private set; }

	public float TimeUntilLostInterest => _remainingInterestedTime;

	public bool IsLeaving => _isLeaving;

	private bool VictimExists
	{
		get
		{
			Character character;
			return PlayerHandler.TryGetCharacter(_victimId, out character);
		}
	}

	private bool VictimIsLocalPlayer
	{
		get
		{
			if (IsAssigned && PlayerHandler.TryGetCharacter(_victimId, out var character))
			{
				return (Object)(object)character == (Object)(object)Character.localCharacter;
			}
			return false;
		}
	}

	public string RavenName => $"{((Object)this).name} #{((Object)this).GetInstanceID()}";

	private float Raw
	{
		get
		{
			if (!CurrentlyStealing)
			{
				return 0f;
			}
			return _victimMouth.NormalizedAmplitude * 100f;
		}
	}

	private float Adjusted
	{
		get
		{
			if (!CurrentlyStealing)
			{
				return 0f;
			}
			return mouthResponseCurve.Evaluate(_victimMouth.NormalizedAmplitude) * 100f;
		}
	}

	private float Lerped
	{
		get
		{
			if (!CurrentlyStealing)
			{
				return 0f;
			}
			return _lerpedAmplitude * 100f;
		}
	}

	private Character Victim
	{
		get
		{
			PlayerHandler.TryGetCharacter(_victimId, out var character);
			return character;
		}
	}

	public event Action<VoiceThief> FlewAway;

	private void Start()
	{
		_networkView = ((Component)this).GetComponent<PhotonView>();
	}

	private void Update()
	{
		if (IsAssigned && (CurrentlyStealing || VictimIsLocalPlayer))
		{
			float num = mouthResponseCurve.Evaluate(_victimMouth.NormalizedAmplitude);
			_lerpedAmplitude = Mathf.Lerp(_lerpedAmplitude, num, Time.deltaTime * mouthLerpSpeed);
			anim.SetLayerWeight(1, _lerpedAmplitude);
		}
		else if (_wasAssigned)
		{
			anim.SetLayerWeight(1, 0f);
			_lerpedAmplitude = 0f;
		}
		if (CurrentlyStealing && _remainingInterestedTime > 0f)
		{
			_remainingInterestedTime -= Time.deltaTime;
		}
		_wasAssigned = IsAssigned;
	}

	private void StopStealingVoice()
	{
		_victimTfProvider.SetOverride(null);
		IsAssigned = false;
		Assignments.Remove(_victimId);
	}

	internal void FlyAway()
	{
		if (!_isLeaving)
		{
			if (Object.op_Implicit((Object)(object)_networkView) || ((Component)this).TryGetComponent<PhotonView>(ref _networkView))
			{
				_networkView.RPC("RPCA_FlyAway", (RpcTarget)0, Array.Empty<object>());
			}
			else
			{
				Object.Destroy((Object)(object)((Component)this).gameObject);
			}
		}
	}

	public void AssignVictim(int victimId, float duration)
	{
		if (NetCode.Session.IsHost)
		{
			_networkView = ((Component)this).GetComponent<PhotonView>();
			_networkView.RPC("RPCA_Assign", (RpcTarget)3, new object[2] { victimId, duration });
		}
	}

	public void SetActivelyStealing(bool shouldSteal)
	{
		shouldSteal = shouldSteal && !_isLeaving;
		CurrentlyStealing = shouldSteal;
		if (CurrentlyStealing)
		{
			_victimTfProvider.SetOverride(mouthTransform);
		}
		else
		{
			_victimTfProvider.SetOverride(null);
		}
	}

	private void OnDestroy()
	{
		if (IsAssigned)
		{
			StopStealingVoice();
		}
	}

	[PunRPC]
	private void RPCA_Assign(int victimId, float duration)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		if (IsAssigned)
		{
			return;
		}
		Assignments[victimId] = this;
		_remainingInterestedTime = duration;
		_victimId = victimId;
		_victimTfProvider = ((Component)Victim).GetComponentInChildren<CharacterVoiceTransformProvider>();
		_victimMouth = ((Component)Victim).GetComponent<AnimatedMouth>();
		IsAssigned = true;
		CurrentlyStealing = false;
		if (NetCode.Session.IsHost)
		{
			return;
		}
		Vector3 position = ((Component)this).transform.position;
		RavenPerch ravenPerch = null;
		float num = float.MaxValue;
		int num2 = 0;
		RavenPerch[] allPerches = GloomVoiceConfuser.AllPerches;
		foreach (RavenPerch ravenPerch2 in allPerches)
		{
			if (!ravenPerch2.IsOccupied)
			{
				num2++;
			}
			float num3 = Vector3.Distance(((Component)ravenPerch2).transform.position, position);
			if (!(num3 > num))
			{
				ravenPerch = ravenPerch2;
				num = num3;
			}
		}
		ravenPerch?.Perch(this);
	}

	[PunRPC]
	private void RPCA_FlyAway()
	{
		if (_isLeaving)
		{
			return;
		}
		_isLeaving = true;
		if (CurrentlyStealing)
		{
			SetActivelyStealing(shouldSteal: false);
		}
		if (!((Behaviour)this).isActiveAndEnabled)
		{
			if (NetCode.Session.IsHost)
			{
				PhotonNetwork.Destroy(_networkView);
			}
		}
		else
		{
			((MonoBehaviour)this).StartCoroutine(FlyAwayAndExplode());
		}
		IEnumerator FlyAwayAndExplode()
		{
			yield return null;
			anim.Play("FlyAway", 0, 0f);
			float timeStarted = Time.time;
			while (Time.time - timeStarted < 2.5f)
			{
				yield return null;
			}
			if (Assignments.TryGetValue(_victimId, out var value) && (Object)(object)value == (Object)(object)this)
			{
				Assignments.Remove(_victimId);
			}
			if (NetCode.Session.IsHost)
			{
				PhotonNetwork.Destroy(_networkView);
			}
		}
	}

	private void ToggleStealing()
	{
		SetActivelyStealing(!CurrentlyStealing);
	}

	public void OnPreNetDestroy(PhotonView rootView)
	{
		FlewAway?.Invoke(this);
		if (CurrentlyStealing)
		{
			SetActivelyStealing(shouldSteal: false);
		}
	}
}
