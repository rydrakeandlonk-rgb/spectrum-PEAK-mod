using System.Collections.Generic;
using UnityEngine;

namespace Peak;

public class EnviroHelpingHand : MonoBehaviour
{
	public float cooldownTime = 1f;

	private float _lastUseTime = -999f;

	public float grabForce = 70f;

	private List<Character> charactersDraggedThisFrame = new List<Character>();

	public GameObject grabPoint;

	private void FixedUpdate()
	{
		charactersDraggedThisFrame.Clear();
	}

	private void OnTriggerStay(Collider other)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (!(_lastUseTime > Time.time - cooldownTime) && CharacterRagdoll.TryGetCharacterFromCollider(other, out var character) && CharacterGrabbing.TargetCanBeHelped(character, grabPoint.transform.position - Vector3.up * 1.1f) && character.IsLocal && !charactersDraggedThisFrame.Contains(character))
		{
			if (Vector3.Distance(character.Center, grabPoint.transform.position) < 0.5f)
			{
				_lastUseTime = Time.time;
			}
			character.refs.grabbing.EnviroGrab(grabPoint, grabForce);
			charactersDraggedThisFrame.Add(character);
		}
	}
}
