using System.Collections;
using Photon.Pun;
using UnityEngine;
using Zorro.Core;

public class RopeSegment : MonoBehaviour, IInteractible
{
	public Rope rope;

	public float angle;

	public string displayName;

	private void Awake()
	{
		rope = ((Component)this).GetComponentInParent<Rope>();
	}

	public Vector3 Center()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ((Component)this).transform.position;
	}

	public string GetInteractionText()
	{
		return LocalizedText.GetText("GRAB");
	}

	public string GetName()
	{
		return LocalizedText.GetText(displayName);
	}

	public Transform GetTransform()
	{
		return ((Component)this).transform;
	}

	public void Interact(Character interactor)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (interactor.refs.ropeHandling.canInteractWithRope)
		{
			interactor.refs.items.EquipSlot(Optionable<byte>.None);
			int num = ((Component)this).transform.GetSiblingIndex() - 2;
			((Component)interactor).GetComponent<PhotonView>().RPC("GrabRopeRpc", (RpcTarget)0, new object[2]
			{
				((Component)rope).GetComponentInParent<PhotonView>(),
				num
			});
		}
	}

	public bool IsInteractible(Character interactor)
	{
		float num = GetAngle();
		bool flag = (num < interactor.refs.ropeHandling.maxRopeAngle * 0.6f || 180f - num < interactor.refs.ropeHandling.maxRopeAngle * 0.6f) && rope.isClimbable && !interactor.OutOfStamina();
		if (interactor.data.isRopeClimbing)
		{
			flag = flag && (Object)(object)interactor.data.heldRope != (Object)(object)rope;
		}
		return flag;
	}

	public float GetAngle()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return Vector3.Angle(Vector3.up, ((Component)this).transform.up);
	}

	internal Vector3 GetClimbNormal(Vector3 charPos)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = charPos - ((Component)this).transform.position;
		val = Vector3.ProjectOnPlane(val, ((Component)this).transform.up);
		return ((Component)this).transform.InverseTransformDirection(val);
	}

	internal void Tie(Vector3 tiePos)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		ConfigurableJoint joint = ((Component)this).gameObject.AddComponent<ConfigurableJoint>();
		joint.xMotion = (ConfigurableJointMotion)0;
		joint.yMotion = (ConfigurableJointMotion)0;
		joint.zMotion = (ConfigurableJointMotion)0;
		((Joint)joint).anchor = Vector3.zero;
		((MonoBehaviour)this).StartCoroutine(ITighten(tiePos));
		IEnumerator ITighten(Vector3 val)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			float c = 0f;
			Vector3 start = ((Component)this).transform.position;
			while (c < 1f)
			{
				c += Time.fixedDeltaTime * 3f;
				((Joint)joint).autoConfigureConnectedAnchor = false;
				((Joint)joint).connectedAnchor = Vector3.Lerp(start, val, c);
				yield return (object)new WaitForFixedUpdate();
			}
		}
	}

	public void HoverEnter()
	{
	}

	public void HoverExit()
	{
	}
}
