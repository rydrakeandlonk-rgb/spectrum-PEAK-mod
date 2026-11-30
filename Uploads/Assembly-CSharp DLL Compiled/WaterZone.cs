using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;

public class WaterZone : SerializedMonoBehaviour
{
	public enum InWaterState
	{
		NONE,
		Shallow,
		Deep
	}

	public MeshRenderer waterPlane;

	public float waterDepth;

	public Bounds zoneBounds;

	public Dictionary<Character, InWaterState> trackedCharacters = new Dictionary<Character, InWaterState>();

	public float movementModifierShallow = 0.85f;

	public float movementModifierDeep = 0.7f;

	public float movementModifierJumping = 1f;

	public float jumpMultiplier = 1f;

	public bool disableSprintJump;

	public ParticleSystem waterVFX;

	public float animModDeep = 0.25f;

	public float animModShallow = 0.3f;

	private Character[] cachedCharacters;

	private void Awake()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		zoneBounds.center = ((Component)this).transform.position;
	}

	private void OnEnable()
	{
		((MonoBehaviour)this).StartCoroutine(UpdateTrackedCharactersRoutine());
		GlobalEvents.OnCharacterJumped = (Action<Character, bool>)Delegate.Combine(GlobalEvents.OnCharacterJumped, new Action<Character, bool>(PlaySplashJump));
		GlobalEvents.OnCharacterLanded = (Action<Character>)Delegate.Combine(GlobalEvents.OnCharacterLanded, new Action<Character>(PlaySplash));
	}

	private void OnDisable()
	{
		((MonoBehaviour)this).StopAllCoroutines();
		GlobalEvents.OnCharacterJumped = (Action<Character, bool>)Delegate.Remove(GlobalEvents.OnCharacterJumped, new Action<Character, bool>(PlaySplashJump));
		GlobalEvents.OnCharacterLanded = (Action<Character>)Delegate.Remove(GlobalEvents.OnCharacterLanded, new Action<Character>(PlaySplash));
	}

	private void Update()
	{
		UpdateCharacterVisuals();
	}

	public void setZoneBounds()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)waterPlane != (Object)null)
		{
			Bounds bounds = ((Renderer)waterPlane).bounds;
			Vector3 center = bounds.center;
			bounds = ((Renderer)waterPlane).bounds;
			float x = bounds.size.x;
			float num = waterDepth;
			bounds = ((Renderer)waterPlane).bounds;
			zoneBounds = new Bounds(center, new Vector3(x, num, bounds.size.z));
		}
	}

	private IEnumerator UpdateTrackedCharactersRoutine()
	{
		while (((Behaviour)this).isActiveAndEnabled)
		{
			foreach (Character allCharacter in Character.AllCharacters)
			{
				if (!trackedCharacters.ContainsKey(allCharacter))
				{
					trackedCharacters.Add(allCharacter, InWaterState.NONE);
				}
			}
			foreach (Character allBotCharacter in Character.AllBotCharacters)
			{
				if (!trackedCharacters.ContainsKey(allBotCharacter))
				{
					trackedCharacters.Add(allBotCharacter, InWaterState.NONE);
				}
			}
			cachedCharacters = trackedCharacters.Keys.ToArray();
			Character[] array = cachedCharacters;
			foreach (Character character in array)
			{
				if ((Object)(object)character == (Object)null)
				{
					yield return null;
					continue;
				}
				if (zoneBounds.Contains(character.Center))
				{
					trackedCharacters[character] = InWaterState.Deep;
				}
				else if (zoneBounds.Contains(character.GetBodypart(BodypartType.Foot_L).transform.position) || zoneBounds.Contains(character.GetBodypart(BodypartType.Foot_R).transform.position))
				{
					trackedCharacters[character] = InWaterState.Shallow;
				}
				else if (character.data.isGrounded)
				{
					trackedCharacters[character] = InWaterState.NONE;
				}
				yield return null;
			}
			yield return null;
		}
	}

	private void UpdateCharacterVisuals()
	{
		foreach (KeyValuePair<Character, InWaterState> trackedCharacter in trackedCharacters)
		{
			if (trackedCharacter.Value == InWaterState.Deep)
			{
				trackedCharacter.Key.data.inWater = animModDeep;
			}
			else if (trackedCharacter.Value == InWaterState.Shallow)
			{
				trackedCharacter.Key.data.inWater = animModShallow;
			}
		}
	}

	private void FixedUpdate()
	{
		UpdateCharacters();
	}

	private void UpdateCharacters()
	{
		foreach (KeyValuePair<Character, InWaterState> trackedCharacter in trackedCharacters)
		{
			float num = 1f;
			if (trackedCharacter.Value == InWaterState.Deep)
			{
				num = movementModifierDeep;
			}
			else if (trackedCharacter.Value == InWaterState.Shallow)
			{
				num = movementModifierShallow;
			}
			if (!trackedCharacter.Key.data.isGrounded && trackedCharacter.Value != InWaterState.NONE)
			{
				num = Mathf.Min(num, movementModifierJumping);
			}
			float jump = ((trackedCharacter.Value == InWaterState.NONE) ? 1f : jumpMultiplier);
			bool sprintAnimationDisabled = trackedCharacter.Value != InWaterState.NONE && disableSprintJump;
			trackedCharacter.Key.refs.movement.SetWaterMovementModifier(num, jump, sprintAnimationDisabled);
		}
	}

	public void PlaySplashJump(Character character, bool doubleJump)
	{
		PlaySplash(character);
	}

	public void PlaySplash(Character character)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (trackedCharacters.ContainsKey(character) && trackedCharacters[character] != InWaterState.NONE && (Object)(object)waterVFX != (Object)null)
		{
			((Component)waterVFX).transform.position = new Vector3(character.Center.x, ((Component)waterVFX).transform.position.y, character.Center.z);
			waterVFX.Play();
		}
	}

	public void PlaySplash(Vector3 pos)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		((Component)waterVFX).transform.position = new Vector3(pos.x, ((Component)waterVFX).transform.position.y, pos.z);
		waterVFX.Play();
	}

	private void OnDrawGizmosSelected()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		zoneBounds.center = ((Component)this).transform.position;
		Gizmos.color = new Color(0f, 0f, 1f, 0.5f);
		Gizmos.DrawCube(zoneBounds.center, zoneBounds.extents * 2f);
		Gizmos.color = Color.white;
		Gizmos.DrawWireCube(zoneBounds.center, zoneBounds.extents * 2f);
	}
}
