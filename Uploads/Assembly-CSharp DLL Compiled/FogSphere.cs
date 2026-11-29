using UnityEngine;

[ExecuteAlways]
public class FogSphere : MonoBehaviour
{
	private static readonly int Padding = Shader.PropertyToID("_PADDING");

	private static readonly int FogDepth = Shader.PropertyToID("_FogDepth");

	private static readonly int RevealAmount = Shader.PropertyToID("_RevealAmount");

	private static readonly int FogCenter = Shader.PropertyToID("_FogCenter");

	private static readonly int FogSphereSize = Shader.PropertyToID("_FogSphereSize");

	private static readonly int Center = Shader.PropertyToID("FogCenter");

	private static readonly int FogEnabled = Shader.PropertyToID("FogEnabled");

	public float currentSize = 50f;

	[Range(0f, 1f)]
	public float ENABLE = 1f;

	[Range(0f, 1f)]
	public float REVEAL_AMOUNT;

	public float PADDING = 300f;

	public Vector3 fogPoint;

	private float ratio = 2f;

	private Renderer rend;

	public SFX_Instance[] fogStart;

	private bool t;

	public SFX_Instance[] fogReveal;

	private bool t2;

	private MaterialPropertyBlock mpb;

	private void Start()
	{
		rend = ((Component)this).GetComponent<Renderer>();
	}

	private void OnDisable()
	{
		Shader.SetGlobalFloat("FogEnabled", 0f);
		Shader.SetGlobalFloat("_FogSphereSize", 9999999f);
	}

	private void Update()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		SetSize();
		SetSharderVars();
		if (currentSize > 120f)
		{
			t = false;
		}
		if (!t && currentSize < 120f)
		{
			t = true;
			for (int i = 0; i < fogStart.Length; i++)
			{
				fogStart[i].Play();
			}
		}
		if (!t2 && REVEAL_AMOUNT > 0.1f)
		{
			t2 = true;
			for (int j = 0; j < fogReveal.Length; j++)
			{
				fogReveal[j].Play();
			}
		}
		if (REVEAL_AMOUNT < 0.1f)
		{
			t2 = false;
		}
	}

	private void SetSharderVars()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		if (mpb == null)
		{
			mpb = new MaterialPropertyBlock();
		}
		rend.GetPropertyBlock(mpb);
		mpb.SetFloat(Padding, PADDING);
		mpb.SetFloat(FogDepth, currentSize);
		mpb.SetFloat(RevealAmount, REVEAL_AMOUNT);
		mpb.SetVector(FogCenter, Vector4.op_Implicit(fogPoint));
		Shader.SetGlobalFloat(FogSphereSize, currentSize);
		Shader.SetGlobalVector(Center, Vector4.op_Implicit(fogPoint));
		Shader.SetGlobalFloat(FogEnabled, ENABLE);
		if (Application.isPlaying && (Object)(object)Character.localCharacter != (Object)null)
		{
			Character.localCharacter.data.isInFog = false;
			if (Mathf.Approximately(ENABLE, 1f) && (Object)(object)Character.localCharacter != (Object)null && Vector3.Distance(fogPoint, Character.localCharacter.Center) > currentSize)
			{
				float num = 0.0105f;
				if (Character.localCharacter.data.isSkeleton)
				{
					Character.localCharacter.refs.afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.Injury, num / 8f * Time.deltaTime);
				}
				else
				{
					Character.localCharacter.refs.afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.Cold, num * Time.deltaTime);
				}
				Character.localCharacter.data.isInFog = true;
			}
		}
		rend.SetPropertyBlock(mpb);
	}

	private void SetSize()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		float num = (currentSize + PADDING) * ratio;
		((Component)this).transform.localScale = Vector3.one * num;
	}

	private void OnDrawGizmosSelected()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.DrawWireSphere(fogPoint, currentSize);
	}
}
