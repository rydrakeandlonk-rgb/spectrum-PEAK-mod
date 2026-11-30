using System.Collections;
using UnityEngine;

public class Parachute : MonoBehaviour
{
	public Character character;

	private bool _closing;

	public float velocityTilt = 5f;

	private Quaternion _tiltRotation;

	public void Open()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).gameObject.SetActive(true);
		((Component)this).GetComponent<Animator>().Play("Open", 0, 0f);
		_closing = false;
		((MonoBehaviour)this).StopAllCoroutines();
		Vector3 forward = character.GetBodypart(BodypartType.Hip).transform.forward;
		((Component)this).transform.rotation = Quaternion.LookRotation(forward, Vector3.up);
		_tiltRotation = Quaternion.identity;
	}

	public void LateUpdate()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		Vector3 forward = character.GetBodypart(BodypartType.Hip).transform.forward;
		forward.y = 0f;
		if (character.data.isGrounded)
		{
			Vector3 linearVelocity = character.GetBodypartRig(BodypartType.Hip).linearVelocity;
			linearVelocity = ((Component)character.GetBodypartRig(BodypartType.Hip)).transform.InverseTransformDirection(linearVelocity);
			linearVelocity.y = 0f;
			_tiltRotation = Quaternion.Lerp(_tiltRotation, Quaternion.Euler((0f - linearVelocity.z) * velocityTilt, 0f, linearVelocity.x * velocityTilt), Time.deltaTime * 3f);
		}
		else
		{
			_tiltRotation = Quaternion.Lerp(_tiltRotation, Quaternion.identity, Time.deltaTime * 3f);
		}
		((Component)this).transform.rotation = Quaternion.LookRotation(forward, Vector3.up);
	}

	public void Close()
	{
		if (!_closing)
		{
			_closing = true;
			((MonoBehaviour)this).StartCoroutine(CloseRoutine());
		}
		IEnumerator CloseRoutine()
		{
			((Component)this).GetComponent<Animator>().SetTrigger("Die");
			yield return (object)new WaitForSeconds(2f);
			((Component)this).gameObject.SetActive(false);
			_closing = false;
		}
	}
}
