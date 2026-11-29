using UnityEngine;

[ExecuteAlways]
public class HotSun : MonoBehaviour
{
	public Bounds bounds;

	public float rate = 0.5f;

	public float amount = 0.05f;

	private float counter;

	private void OnDrawGizmosSelected()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireCube(bounds.center, bounds.size);
	}

	private void Start()
	{
	}

	private void Update()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		bounds.center = ((Component)this).transform.position;
		bounds.size = ((Component)this).transform.localScale;
		if (!Application.isPlaying || (Object)(object)Character.localCharacter == (Object)null || !bounds.Contains(Character.localCharacter.Center) || DayNightManager.instance.sun.intensity < 5f)
		{
			return;
		}
		Transform transform = ((Component)DayNightManager.instance.sun).transform;
		RaycastHit val = HelperFunctions.LineCheck(Character.localCharacter.Center + transform.forward * -1000f, Character.localCharacter.Center, HelperFunctions.LayerType.AllPhysical, 0f, (QueryTriggerInteraction)1);
		bool flag = false;
		if ((Object)(object)val.transform == (Object)null || (Object)(object)val.transform.root == (Object)(object)((Component)Character.localCharacter).transform.root)
		{
			flag = true;
		}
		if (flag)
		{
			counter += Time.deltaTime;
			if (counter > rate)
			{
				counter = 0f;
				Character.localCharacter.refs.afflictions.AddSunHeat(amount);
			}
		}
	}
}
