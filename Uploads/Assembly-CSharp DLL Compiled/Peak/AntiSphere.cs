using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Photon.Pun;
using UnityEngine;

namespace Peak;

public class AntiSphere : MonoBehaviour
{
	private List<Character> ACTIVE_CHARACTERS = new List<Character>();

	private List<Item> ACTIVE_ITEMS = new List<Item>();

	public float antiGravForceRagdoll = 10f;

	public float antiGravForceItem = 1f;

	public float antiGravEnterForce = 100f;

	public float antiGravExitForce = 100f;

	public float antiGravRagdollForceMult = 0.2f;

	public bool hasLifetime;

	public float exitForceTime = 1f;

	public float lifetime = 10f;

	private float _life;

	private bool _dying;

	private Coroutine reduceRoutine;

	public AnimationCurve antiGravForceCurve;

	public float reduceRate = 0.5f;

	public float fallTime = 0.5f;

	public float staminaGainRate = 0.1f;

	public SphereCollider coll;

	public SFX_Instance bubbleEnter;

	public SFX_Instance bubbleExit;

	public AudioSource audioSource;

	private void OnTriggerEnter(Collider other)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		Item item = default;
		if (CharacterRagdoll.TryGetCharacterFromCollider(other, out var character))
		{
			if (!ACTIVE_CHARACTERS.Contains(character))
			{
				if (reduceRoutine != null)
				{
					((MonoBehaviour)this).StopCoroutine(reduceRoutine);
				}
				Vector3 val = ((Component)this).transform.position - character.Center;
				Vector3 normalized = val.normalized;
				((MonoBehaviour)this).StartCoroutine(AddEnterExitForce(character, normalized, antiGravEnterForce));
				bubbleEnter.Play(character.Center);
				ACTIVE_CHARACTERS.Add(character);
				character.data.outOfStaminaFor = 0f;
				if ((Object)(object)character == (Object)(object)Character.localCharacter)
				{
					GUIManager.instance.StartAnti();
				}
			}
		}
		else if (((Component)other.attachedRigidbody).TryGetComponent<Item>(ref item) && !ACTIVE_ITEMS.Contains(item) && item.itemState == ItemState.Ground)
		{
			ACTIVE_ITEMS.Add(item);
		}
	}

	private void FixedUpdate()
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		if (hasLifetime)
		{
			_life += Time.fixedDeltaTime;
			if (_life > lifetime && !_dying)
			{
				Die();
			}
		}
		for (int num = ACTIVE_CHARACTERS.Count - 1; num >= 0; num--)
		{
			Character character = ACTIVE_CHARACTERS[num];
			if ((Object)(object)character == (Object)null || (Object)(object)character.data == (Object)null || character.data.dead || character.data.isCarried)
			{
				ACTIVE_CHARACTERS.Remove(character);
				if ((Object)(object)character == (Object)(object)Character.localCharacter)
				{
					GUIManager.instance.EndAnti();
				}
			}
			else if (Vector3.Distance(((Component)this).transform.position, character.Center) > coll.radius * ((Component)this).transform.lossyScale.x + 1f)
			{
				ACTIVE_CHARACTERS.Remove(character);
				if ((Object)(object)character == (Object)(object)Character.localCharacter)
				{
					GUIManager.instance.EndAnti();
				}
			}
			else
			{
				if (character.IsLocal && !character.data.isClimbing)
				{
					character.AddStamina(Time.fixedDeltaTime * staminaGainRate);
				}
				character.data.timeInAntigrav += Time.fixedDeltaTime;
				if (character.data.isClimbing)
				{
					if (character.data.sinceClimbJump > 0.5f)
					{
						CharacterClimbing climbing = character.refs.climbing;
						climbing.playerSlide += Vector2.up * 400f * Mathf.Clamp01(Mathf.Pow(character.data.outOfStaminaFor * 0.15f, 2f)) * Time.fixedDeltaTime;
					}
				}
				else if (character.data.fallSeconds > 0f)
				{
					character.AddForce(Vector3.up * antiGravForceRagdoll);
				}
				else
				{
					character.AddForce(Vector3.up * antiGravForceCurve.Evaluate(character.data.timeInAntigrav));
				}
				character.data.sinceGrounded = Mathf.Min(character.data.sinceGrounded, 0.5f);
			}
		}
		foreach (Item aCTIVE_ITEM in ACTIVE_ITEMS)
		{
			if ((Object)(object)aCTIVE_ITEM == (Object)null || (Object)(object)aCTIVE_ITEM.rig == (Object)null)
			{
				ACTIVE_ITEMS.Remove(aCTIVE_ITEM);
			}
			else if (Object.op_Implicit((Object)(object)aCTIVE_ITEM.antigrav))
			{
				((Behaviour)aCTIVE_ITEM.antigrav).enabled = false;
			}
			else
			{
				aCTIVE_ITEM.rig.AddForce(-Physics.gravity * 1.2f, (ForceMode)5);
			}
		}
	}

	private void Die()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		_dying = true;
		TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOScale(((Component)this).transform, Vector3.zero, Mathf.Min(lifetime, 2f)), (Ease)8);
		((MonoBehaviour)this).Invoke("Delete", Mathf.Min(lifetime, 2f));
	}

	private void Delete()
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected Obj, but got Unknown
		for (int num = ACTIVE_CHARACTERS.Count - 1; num >= 0; num--)
		{
			Character character = ACTIVE_CHARACTERS[num];
			ACTIVE_CHARACTERS.Remove(character);
			if ((Object)(object)character == (Object)(object)Character.localCharacter)
			{
				GUIManager.instance.EndAnti();
			}
		}
		AudioReverbZone val = default;
		if (((Component)this).TryGetComponent<AudioReverbZone>(ref val))
		{
			((Behaviour)val).enabled = false;
		}
		if (Object.op_Implicit((Object)(object)audioSource))
		{
			TweenSettingsExtensions.OnComplete<TweenerCore<float, float, FloatOptions>>(DOTweenModuleAudio.DOFade(audioSource, 0f, 1f), (TweenCallback)(() =>
			{
				((Behaviour)audioSource).enabled = false;
				((Collider)coll).enabled = false;
			}));
		}
		PhotonView val2 = default;
		if (((Component)this).TryGetComponent<PhotonView>(ref val2) && val2.AmOwner)
		{
			PhotonNetwork.Destroy(((Component)this).gameObject);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		Item item = default;
		if (CharacterRagdoll.TryGetCharacterFromCollider(other, out var character))
		{
			if (ACTIVE_CHARACTERS.Contains(character))
			{
				ACTIVE_CHARACTERS.Remove(character);
				character.data.outOfStaminaFor = 0f;
				character.data.sinceJump = 0f;
				Vector3 val = character.Center - ((Component)this).transform.position;
				val = val.normalized + Vector3.up;
				Vector3 normalized = val.normalized;
				val = new Vector3(character.GetBodypart(BodypartType.Head).transform.forward.x, 0f, character.GetBodypart(BodypartType.Head).transform.forward.z);
				Vector3 normalized2 = val.normalized;
				val = new Vector3(normalized.x, 0f, normalized.z);
				Vector3 normalized3 = val.normalized;
				float num = Vector3.Dot(normalized2, normalized3);
				normalized = Vector3.Lerp(new Vector3(normalized.x * 0.33f, normalized.y, normalized.z * 0.33f), normalized, (num + 1f) * 0.5f);
				((MonoBehaviour)this).StartCoroutine(AddEnterExitForce(character, normalized, antiGravExitForce));
				bubbleExit.Play(character.Center);
				reduceRoutine = ((MonoBehaviour)this).StartCoroutine(ReduceAntigravRoutine(character));
				if ((Object)(object)character == (Object)(object)Character.localCharacter)
				{
					GUIManager.instance.EndAnti();
				}
			}
		}
		else if (((Component)other.attachedRigidbody).TryGetComponent<Item>(ref item) && ACTIVE_ITEMS.Contains(item) && item.itemState == ItemState.Ground)
		{
			ACTIVE_ITEMS.Remove(item);
			if (Object.op_Implicit((Object)(object)item.antigrav))
			{
				((Behaviour)item.antigrav).enabled = true;
			}
		}
	}

	private IEnumerator ReduceAntigravRoutine(Character character)
	{
		while (character.data.timeInAntigrav > 0f)
		{
			if (character.data.timeInAntigrav > 1f)
			{
				character.data.timeInAntigrav = 1f;
			}
			character.data.timeInAntigrav -= Time.fixedDeltaTime * reduceRate;
			yield return (object)new WaitForFixedUpdate();
		}
		character.data.timeInAntigrav = 0f;
	}

	private IEnumerator AddEnterExitForce(Character character, Vector3 exitDir, float force)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		float t = 0f;
		while (t < exitForceTime)
		{
			t += Time.fixedDeltaTime;
			character.AddForce(exitDir * force * (1f - t) * Mathf.Lerp(antiGravRagdollForceMult, 1f, character.data.currentRagdollControll));
			yield return (object)new WaitForFixedUpdate();
		}
	}
}
