using UnityEngine;

public class ReverbCapZone : MonoBehaviour
{
	public Vector3 extents;

	public Vector3 centerOffset;

	private Bounds bounds;

	public float obstructionCap;

	public bool IsApplyingCap { get; private set; }

	private void Awake()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		bounds = new Bounds(((Component)this).transform.position + centerOffset, extents);
	}

	private void Update()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		IsApplyingCap = false;
		foreach (Character allCharacter in Character.AllCharacters)
		{
			if (bounds.Contains(allCharacter.refs.voicePositionProvider.GetVoicePosition()))
			{
				IsApplyingCap = true;
				allCharacter.refs.voice.voiceObscuranceFilter.SetObstructionMinimum(obstructionCap);
			}
		}
	}

	private void OnDrawGizmosSelected()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.green;
		Gizmos.DrawWireCube(((Component)this).transform.position + centerOffset, extents);
	}
}
