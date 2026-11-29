using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using Zorro.Core.CLI;

[DefaultExecutionOrder(-99)]
[ConsoleClassCustomizer("Character")]
public class CharacterRagdoll : MonoBehaviour
{
	public float massMultiplier = 1f;

	public List<Bodypart> partList = new List<Bodypart>();

	public Dictionary<BodypartType, Bodypart> partDict = new Dictionary<BodypartType, Bodypart>();

	private List<Rigidbody> rigidbodies = new List<Rigidbody>();

	private Character character;

	private Transform trans;

	public Transform bodySpawnPoint;

	public bool forceDefaultPoseOnStart = true;

	public PhysicsMaterial slipperyMat;

	public PhysicsMaterial normalMat;

	internal List<Collider> colliderList = new List<Collider>();

	private PlayableGraph m_PlayableGraph;

	private static Dictionary<Collider, Character> COLLIDERS_TO_CHARACTERS = new Dictionary<Collider, Character>();

	private bool firstFrame = true;

	private Quaternion rotationBefore;

	private void Awake()
	{
		character = ((Component)this).GetComponentInParent<Character>();
		Bodypart[] componentsInChildren = ((Component)this).GetComponentsInChildren<Bodypart>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			RegisterBodypart(componentsInChildren[i]);
		}
		trans = ((Component)character.refs.rigCreator).transform;
	}

	private void Start()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		rotationBefore = trans.rotation;
		if (Object.op_Implicit((Object)(object)character.refs.ikRigBuilder))
		{
			character.refs.ikRigBuilder.Build(character.refs.animator.playableGraph);
		}
		PlayableGraph playableGraph;
		if (forceDefaultPoseOnStart)
		{
			playableGraph = character.refs.animator.playableGraph;
			playableGraph.Evaluate(0f);
		}
		playableGraph = character.refs.animator.playableGraph;
		playableGraph.Stop();
		playableGraph = character.refs.animator.playableGraph;
		playableGraph.SetTimeUpdateMode((DirectorUpdateMode)3);
		RegisterBodypartColliders();
	}

	private void SetPhysicsMats()
	{
		int count = partList.Count;
		for (int i = 0; i < count; i++)
		{
			partList[i].SetPhysicsMaterial(GetFrictionType(), slipperyMat, normalMat);
		}
	}

	public void ToggleCollision(bool enableCollision)
	{
		for (int i = 0; i < colliderList.Count; i++)
		{
			colliderList[i].enabled = enableCollision;
		}
	}

	public void ToggleKinematic(bool enableKinematic)
	{
		character.data.isKinecmatic = enableKinematic;
		for (int i = 0; i < rigidbodies.Count; i++)
		{
			rigidbodies[i].isKinematic = enableKinematic;
		}
	}

	private Bodypart.FrictionType GetFrictionType()
	{
		if (character.data.currentRagdollControll < 0.9f)
		{
			return Bodypart.FrictionType.Grippy;
		}
		return Bodypart.FrictionType.Slippery;
	}

	private void OnDestroy()
	{
		if (m_PlayableGraph.IsValid())
		{
			m_PlayableGraph.Destroy();
		}
		DeregisterBodypartColliders();
	}

	private void RegisterBodypart(Bodypart bodypart)
	{
		partList.Add(bodypart);
		partDict.Add(bodypart.partType, bodypart);
		rigidbodies.Add(bodypart.Rig);
		Rigidbody rig = bodypart.Rig;
		rig.mass *= massMultiplier;
	}

	public static bool TryGetCharacterFromCollider(Collider c, out Character character)
	{
		return COLLIDERS_TO_CHARACTERS.TryGetValue(c, out character);
	}

	private void RegisterBodypartColliders()
	{
		foreach (Bodypart part in partList)
		{
			foreach (RigCreatorCollider collider in part.colliders)
			{
				CapsuleCollider val = collider.Col();
				if (Object.op_Implicit((Object)(object)val))
				{
					COLLIDERS_TO_CHARACTERS.TryAdd((Collider)(object)val, character);
				}
			}
		}
	}

	private void DeregisterBodypartColliders()
	{
		List<Collider> list = new List<Collider>();
		foreach (KeyValuePair<Collider, Character> cOLLIDERS_TO_CHARACTER in COLLIDERS_TO_CHARACTERS)
		{
			if ((Object)(object)cOLLIDERS_TO_CHARACTER.Value == (Object)(object)character)
			{
				list.Add(cOLLIDERS_TO_CHARACTER.Key);
			}
		}
		foreach (Collider item in list)
		{
			COLLIDERS_TO_CHARACTERS.Remove(item);
		}
	}

	public void FixedUpdate()
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (character.IsLocal)
		{
			SetPhysicsMats();
		}
		if (firstFrame)
		{
			firstFrame = false;
			return;
		}
		RotateCharacter();
		character.refs.ikRigBuilder.SyncLayers();
		character.refs.ikRigBuilder.Evaluate(Time.fixedDeltaTime);
		PlayableGraph playableGraph = character.refs.animator.playableGraph;
		playableGraph.Evaluate(Time.fixedDeltaTime);
		character.refs.animations.ConfigureIK();
		int count = partList.Count;
		for (int i = 0; i < count; i++)
		{
			partList[i].SaveAnimationData();
		}
		SaveAdditionalTransformPositions();
		ResetRotation();
		for (int j = 0; j < count; j++)
		{
			partList[j].ResetTransform();
		}
	}

	public void SnapToAnimation()
	{
		for (int i = 0; i < character.refs.ragdoll.partList.Count; i++)
		{
			character.refs.ragdoll.partList[i].SnapToAnim();
		}
	}

	private void DrawLines(Bodypart parent, Bodypart part)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)parent))
		{
			Debug.DrawLine(character.GetAnimationRelativePosition(part.transform.position), character.GetAnimationRelativePosition(parent.transform.position), Color.white);
			Debug.DrawLine(character.GetAnimationRelativePosition(part.transform.position), part.Rig.position, Color.red);
		}
	}

	private void RotateCharacter()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		rotationBefore = trans.rotation;
		character.SetRotation();
	}

	private void ResetRotation()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		trans.rotation = rotationBefore;
	}

	private void SaveAdditionalTransformPositions()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		Bodypart bodypart = character.GetBodypart(BodypartType.Head);
		Vector3 position = bodypart.transform.position;
		Vector3 position2 = trans.position;
		Vector3 val = position - position2;
		character.data.targetHeadHeight = val.y;
		character.refs.animationHeadTransform.SetPositionAndRotation(position, bodypart.transform.rotation);
		character.refs.animationLookTransform.SetPositionAndRotation(position, Quaternion.Euler((0f - character.data.lookValues.y) * 0.5f, character.data.lookValues.x, 0f));
		Bodypart bodypart2 = character.GetBodypart(BodypartType.Hip);
		Vector3 position3 = bodypart2.transform.position;
		Vector3 val2 = position3 - position2;
		character.data.targetHipHeight = val2.y;
		character.refs.animationHipTransform.SetPositionAndRotation(position3, bodypart2.transform.rotation);
		if (!Object.op_Implicit((Object)(object)character.data.currentItem))
		{
			return;
		}
		character.refs.animationItemTransform.position = character.refs.animationLookTransform.TransformPoint(character.data.currentItem.defaultPos);
		Vector3 val3 = character.data.lookDirection * character.data.currentItem.defaultForward.z;
		val3 += character.data.lookDirection_Right * character.data.currentItem.defaultForward.x;
		val3 += character.data.lookDirection_Up * character.data.currentItem.defaultForward.y;
		if (character.data.currentItem.gliderHold)
		{
			val3 = character.data.lookDirection;
			val3.y = 0f;
			val3 = val3.normalized;
			if (character.OutOfStamina() || character.data.fallSeconds > 0f)
			{
				val3.y = -1.5f;
				val3 = val3.normalized;
			}
		}
		character.refs.animationItemTransform.rotation = Quaternion.LookRotation(val3);
	}

	public void HaltBodyVelocity(bool resetFallDamage = false)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		foreach (Rigidbody rigidbody in rigidbodies)
		{
			if (!rigidbody.isKinematic)
			{
				rigidbody.linearVelocity = Vector3.zero;
				rigidbody.angularVelocity = Vector3.zero;
				if (resetFallDamage)
				{
					character.data.sinceGrounded = 0f;
				}
			}
		}
	}

	public void SetRigDamping(float dampingValue)
	{
		foreach (Rigidbody rigidbody in rigidbodies)
		{
			rigidbody.linearDamping = dampingValue;
		}
	}

	public void MoveAllRigsInDirection(Vector3 delta)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		foreach (Rigidbody rigidbody in rigidbodies)
		{
			if (rigidbody.isKinematic)
			{
				Transform transform = ((Component)rigidbody).transform;
				transform.position += delta;
			}
			else
			{
				rigidbody.MovePosition(rigidbody.position + delta);
			}
		}
	}

	internal void SetInterpolation(bool interpolateEnabled)
	{
		foreach (Bodypart part in partList)
		{
			part.Rig.interpolation = (RigidbodyInterpolation)(interpolateEnabled ? 1 : 0);
		}
	}

	private void OnDrawGizmos()
	{
		if (Application.isPlaying)
		{
			for (int i = 0; i < partList.Count; i++)
			{
				DrawLines(partList[i].jointParent, partList[i]);
			}
		}
	}

	[ConsoleCommand]
	public static void SetKinematic(bool kinematic)
	{
		foreach (Player allPlayer in PlayerHandler.GetAllPlayers())
		{
			if (!allPlayer.character.IsLocal)
			{
				allPlayer.character.refs.ragdoll.ToggleKinematic(kinematic);
			}
		}
	}
}
