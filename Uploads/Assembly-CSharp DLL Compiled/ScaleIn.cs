using UnityEngine;

public class ScaleIn : MonoBehaviour
{
	private float targetScale = 1f;

	private void Start()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		targetScale = ((Component)this).transform.localScale.x;
		((Component)this).transform.localScale = Vector3.zero;
	}

	private void Update()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).transform.localScale = Vector3.Lerp(((Component)this).transform.localScale, new Vector3(targetScale, targetScale, targetScale), Time.deltaTime * 5f);
		if (Mathf.Abs(targetScale - ((Component)this).transform.localScale.x) < 0.05f)
		{
			Object.Destroy((Object)(object)this);
		}
	}
}
