using UnityEngine;
using Zorro.Settings;

public class GamefeelHandler : MonoBehaviour
{
	public static GamefeelHandler instance;

	public PhotosensitiveSetting setting;

	public RotationSpring stiff;

	public RotationSpring loose;

	public PerlinShake perlin;

	private void Awake()
	{
		instance = this;
	}

	private void Start()
	{
		setting = GameHandler.Instance.SettingsHandler.GetSetting<PhotosensitiveSetting>();
	}

	public Vector3 GetRotation()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = Vector3.zero;
		for (int i = 0; i < ((Component)this).transform.childCount; i++)
		{
			val += ((Component)this).transform.GetChild(i).localEulerAngles;
		}
		return val;
	}

	public void AddRotationShake_Local_Stiff(Vector3 force)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		stiff.AddForce(force);
	}

	public void AddRotationShake_Local_Loose(Vector3 force)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		loose.AddForce(force);
	}

	public void AddPerlinShake(float amount = 1f, float duration = 0.2f, float scale = 15f)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)((EnumSetting<OffOnMode>)(object)setting).Value == 1)
		{
			amount *= 0.5f;
			amount = Mathf.Min(amount, 3f);
		}
		perlin.AddShake(amount, duration, scale);
	}

	public void AddPerlinShakeProximity(Vector3 position, float amount = 1f, float duration = 0.2f, float scale = 15f, float maxProximity = 10f)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((EnumSetting<OffOnMode>)(object)setting).Value == 1)
		{
			amount *= 0.5f;
			amount = Mathf.Min(amount, 3f);
		}
		float num = 1f;
		if (Object.op_Implicit((Object)(object)Character.observedCharacter))
		{
			num = 1f - Mathf.Clamp01(Vector3.Distance(Character.observedCharacter.Center, position) / maxProximity);
		}
		perlin.AddShake(amount * num, duration, scale);
	}
}
