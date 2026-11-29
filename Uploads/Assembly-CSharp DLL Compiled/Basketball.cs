using System.Collections;
using UnityEngine;

public class Basketball : MonoBehaviour
{
	public Item item;

	public float xzBounceLoss = 0.5f;

	public float yFall = 5f;

	public Transform basketballMesh;

	public SFX_Instance impact;

	public float dribbleWait = 0.25f;

	public float dribbleWaitSprint = 0.05f;

	public float dribbleFloorOffset = 0.3f;

	public AnimationCurve dribbleCurve;

	public AnimationCurve handsPositionCurve;

	private bool dribbling;

	public void OnCollisionEnter(Collision collision)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		if (!Object.op_Implicit((Object)(object)collision.rigidbody) && Mathf.Abs(Vector3.Dot(collision.contacts[0].normal, Vector3.up)) < 0.2f)
		{
			item.rig.linearVelocity = new Vector3(item.rig.linearVelocity.x * xzBounceLoss, item.rig.linearVelocity.y - yFall, item.rig.linearVelocity.z * xzBounceLoss);
		}
	}

	public void Update()
	{
		if (item.itemState == ItemState.Held && item.holderCharacter.input.movementInput.magnitude > 0.5f && item.holderCharacter.data.isGrounded && !item.holderCharacter.refs.items.isChargingThrow)
		{
			dribbling = true;
		}
		else
		{
			dribbling = false;
		}
	}

	private void Start()
	{
		((MonoBehaviour)this).StartCoroutine(DribbleRoutine());
	}

	private IEnumerator DribbleRoutine()
	{
		while (true)
		{
			if (dribbling)
			{
				_ = Vector3.zero;
				RaycastHit val = HelperFunctions.LineCheck(basketballMesh.position, basketballMesh.position - Vector3.up * 100f, HelperFunctions.LayerType.AllPhysicalExceptCharacter, 0.1f, (QueryTriggerInteraction)1);
				if ((Object)(object)val.collider != (Object)null)
				{
					Vector3 endPosWorldSpace = val.point;
					bool playedSFX = false;
					float t = 0f;
					Vector3 avarageVelocity = item.holderCharacter.data.avarageVelocity;
					avarageVelocity.y = 0f;
					float dribSpeed = Mathf.Clamp(avarageVelocity.magnitude, 1f, 3f);
					while (t < 1f)
					{
						t += Time.deltaTime * dribSpeed;
						if (t > 0.5f && !playedSFX)
						{
							impact.Play(basketballMesh.position);
							playedSFX = true;
						}
						endPosWorldSpace = new Vector3(basketballMesh.parent.position.x, endPosWorldSpace.y, basketballMesh.parent.position.z);
						basketballMesh.position = Vector3.Lerp(basketballMesh.parent.TransformPoint(Vector3.zero), endPosWorldSpace + Vector3.up * dribbleFloorOffset, dribbleCurve.Evaluate(t));
						item.defaultPos = new Vector3(item.defaultPos.x, handsPositionCurve.Evaluate(t), item.defaultPos.z);
						yield return null;
					}
				}
				Vector3 avarageVelocity2 = item.holderCharacter.data.avarageVelocity;
				avarageVelocity2.y = 0f;
				yield return (object)new WaitForSeconds((avarageVelocity2.magnitude > 3f) ? dribbleWaitSprint : dribbleWait);
			}
			yield return null;
		}
	}
}
