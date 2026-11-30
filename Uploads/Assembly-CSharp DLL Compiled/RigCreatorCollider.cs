using UnityEngine;

[ExecuteInEditMode]
public class RigCreatorCollider : MonoBehaviour
{
	internal CapsuleCollider col;

	internal Vector3 position;

	internal Quaternion rotation;

	internal Vector3 scale;

	internal float height;

	internal float radius;

	public bool disableOnStart;

	internal RigCreator rigCreator;

	private void Start()
	{
		if (disableOnStart)
		{
			((Collider)Col()).enabled = false;
			return;
		}
		CharacterRagdoll componentInParent = ((Component)this).GetComponentInParent<CharacterRagdoll>();
		if (Object.op_Implicit((Object)(object)componentInParent))
		{
			componentInParent.colliderList.Add((Collider)(object)Col());
		}
	}

	private void Awake()
	{
		if (IsEditor())
		{
			SetValues();
			return;
		}
		RegisterCollider();
		Col();
	}

	private void RegisterCollider()
	{
		((Component)((Component)this).transform.parent).GetComponent<Bodypart>().RegisterCollider(this);
	}

	private bool IsEditor()
	{
		if (Application.isEditor)
		{
			return !Application.isPlaying;
		}
		return false;
	}

	private void OnDestroy()
	{
		if (IsEditor() && Object.op_Implicit((Object)(object)RigCreator()))
		{
			RigCreator().RemoveCollider(this);
		}
	}

	internal CapsuleCollider Col()
	{
		if (!Object.op_Implicit((Object)(object)col))
		{
			col = ((Component)this).GetComponent<CapsuleCollider>();
		}
		return col;
	}

	private RigCreator RigCreator()
	{
		if (!Object.op_Implicit((Object)(object)rigCreator))
		{
			rigCreator = ((Component)this).GetComponentInParent<RigCreator>();
		}
		return rigCreator;
	}

	private void CheckEditorDataChanged()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (position != ((Component)this).transform.localPosition || rotation != ((Component)this).transform.localRotation || scale != ((Component)this).transform.localScale || height != Col().height || radius != Col().radius)
		{
			RigCreator().ColliderChanged(this, ((Component)this).transform.localPosition, ((Component)this).transform.localRotation, ((Component)this).transform.localScale, height, radius);
			SetValues();
		}
	}

	private void SetValues()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		position = ((Component)this).transform.localPosition;
		rotation = ((Component)this).transform.localRotation;
		scale = ((Component)this).transform.localScale;
		height = Col().height;
		radius = Col().radius;
	}
}
