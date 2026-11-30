using Unity.Mathematics;
using UnityEngine;
using Zorro.Core;

public class VoiceObscuranceFilter : MonoBehaviour
{
	private static readonly int Obscurance = Animator.StringToHash("Obscurance");

	[SerializeField]
	[Range(0f, 1500f)]
	private float muffleCutoff = 285f;

	[SerializeField]
	[Range(1f, 1.5f)]
	private float muffleResonance = 1.1f;

	[SerializeField]
	[Range(10f, 2000f)]
	private float stolenVoiceCutoff = 1000f;

	public LayerMask layer;

	private RaycastHit hit;

	public float maxReverb = 0.9f;

	public Transform head;

	public float currentObstructionMinimum;

	public AudioLowPassFilter lowPass;

	public AudioHighPassFilter highPass;

	public AudioReverbFilter reverb;

	public AudioEchoFilter echo;

	public float reverbAddition;

	private bool _isCharacterVoice;

	private Animator anim;

	private CharacterVoiceHandler _voiceHandler;

	private bool obstructionMinimumSetThisFrame;

	private float obstructionMinimum;

	private void Start()
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		anim = ((Component)this).GetComponent<Animator>();
		_isCharacterVoice = ((Component)this).TryGetComponent<CharacterVoiceHandler>(ref _voiceHandler);
		if (Object.op_Implicit((Object)(object)GameObject.Find("Airport")))
		{
			((Behaviour)lowPass).enabled = false;
			((Behaviour)echo).enabled = false;
			((Behaviour)reverb).enabled = false;
		}
		if (!Object.op_Implicit((Object)(object)head))
		{
			head = ((Component)MainCamera.instance).transform;
		}
		if (!Object.op_Implicit((Object)(object)head))
		{
			return;
		}
		reverbAddition = math.saturate(LightVolume.Instance().SamplePositionAlpha(((Component)this).transform.position, false));
		reverbAddition = Mathf.Min(reverbAddition, maxReverb);
		if (Physics.Linecast(((Component)this).transform.position, head.position, ref hit, LayerMask.op_Implicit(layer)))
		{
			lowPass.cutoffFrequency = Mathf.Lerp(lowPass.cutoffFrequency, 1500f, 100f * Time.deltaTime);
		}
		else
		{
			lowPass.cutoffFrequency = Mathf.Lerp(lowPass.cutoffFrequency, 7500f, 100f * Time.deltaTime);
		}
		if (Vector3.SqrMagnitude(((Component)this).transform.position - head.position) > 3600f)
		{
			if ((Object)(object)anim != (Object)null)
			{
				anim.SetFloat(Obscurance, 1f, Time.deltaTime, 0.5f);
			}
			float num = Time.deltaTime * 5f;
			echo.wetMix = Mathf.Lerp(echo.wetMix, 0.35f, num);
			echo.dryMix = Mathf.Lerp(echo.dryMix, 0.5f, num);
			echo.decayRatio = Mathf.Lerp(echo.decayRatio, 0.3f, num);
			echo.delay = Mathf.Lerp(echo.delay, 500f, num);
		}
		else
		{
			if ((Object)(object)anim != (Object)null)
			{
				anim.SetFloat(Obscurance, reverbAddition);
			}
			echo.wetMix = Mathf.Lerp(echo.wetMix, 0f, Time.deltaTime);
			echo.dryMix = Mathf.Lerp(echo.dryMix, 1f, Time.deltaTime);
			echo.decayRatio = Mathf.Lerp(echo.decayRatio, 0f, Time.deltaTime);
			echo.delay = Mathf.Lerp(echo.delay, 10f, Time.deltaTime);
		}
	}

	private void Update()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		if (!Object.op_Implicit((Object)(object)head))
		{
			head = ((Component)MainCamera.instance).transform;
			if (!Object.op_Implicit((Object)(object)head))
			{
				return;
			}
		}
		reverbAddition = math.saturate(LightVolume.Instance().SamplePositionAlpha(((Component)this).transform.position, false));
		reverbAddition = Mathf.Clamp(reverbAddition, obstructionMinimum, maxReverb);
		if (_isCharacterVoice)
		{
			if (Object.op_Implicit((Object)(object)Singleton<PeakHandler>.Instance) && Singleton<PeakHandler>.Instance.isPlayingCinematic)
			{
				((Behaviour)highPass).enabled = false;
				((Behaviour)lowPass).enabled = false;
				((Behaviour)reverb).enabled = false;
				((Behaviour)echo).enabled = false;
				return;
			}
			if (_voiceHandler.IsStolen)
			{
				LerpHighPass(stolenVoiceCutoff);
			}
			else if (!_voiceHandler.IsStolen)
			{
				LerpHighPass(10f);
			}
		}
		if (_isCharacterVoice && !_voiceHandler.IsMuffled)
		{
			lowPass.lowpassResonanceQ = 1f;
		}
		if (_isCharacterVoice && _voiceHandler.IsMuffled)
		{
			lowPass.lowpassResonanceQ = muffleResonance;
			LerpLowPass(muffleCutoff, 750f);
		}
		else if (Physics.Linecast(((Component)this).transform.position, head.position, ref hit, LayerMask.op_Implicit(layer)))
		{
			LerpLowPass(1500f);
		}
		else
		{
			LerpLowPass(7500f);
		}
		if (Vector3.Distance(((Component)this).transform.position, head.position) > 60f)
		{
			float num = Time.deltaTime * 5f;
			if ((Object)(object)anim != (Object)null)
			{
				anim.SetFloat(Obscurance, 1f, Time.deltaTime, 0.5f);
			}
			echo.wetMix = Mathf.Lerp(echo.wetMix, 0.35f, num);
			echo.dryMix = Mathf.Lerp(echo.dryMix, 0.5f, num);
			echo.decayRatio = Mathf.Lerp(echo.decayRatio, 0.3f, num);
			echo.delay = Mathf.Lerp(echo.delay, 500f, num);
		}
		else
		{
			LerpToNoEcho();
		}
	}

	public void SetObstructionMinimum(float min)
	{
		obstructionMinimum = min;
		obstructionMinimumSetThisFrame = true;
	}

	private void LateUpdate()
	{
		if (!obstructionMinimumSetThisFrame)
		{
			obstructionMinimum = 0f;
		}
		obstructionMinimumSetThisFrame = false;
	}

	private void LerpLowPass(float cutoff, float multiplier = 1f)
	{
		lowPass.cutoffFrequency = Mathf.Lerp(lowPass.cutoffFrequency, cutoff, multiplier * Time.deltaTime);
	}

	private void LerpHighPass(float cutoff, float multiplier = 1f)
	{
		highPass.cutoffFrequency = Mathf.Lerp(highPass.cutoffFrequency, cutoff, multiplier * Time.deltaTime);
	}

	private void LerpToNoEcho()
	{
		if ((Object)(object)anim != (Object)null)
		{
			anim.SetFloat(Obscurance, reverbAddition);
		}
		echo.wetMix = Mathf.Lerp(echo.wetMix, 0f, Time.deltaTime);
		echo.dryMix = Mathf.Lerp(echo.dryMix, 1f, Time.deltaTime);
		echo.decayRatio = Mathf.Lerp(echo.decayRatio, 0f, Time.deltaTime);
		echo.delay = Mathf.Lerp(echo.delay, 10f, Time.deltaTime);
	}
}
