using UnityEngine;

[ExecuteInEditMode]
public class RigCreatorRigidbody : MonoBehaviour
{
	internal float mass;

	internal Rigidbody rig;

	internal RigCreator rigCreator;

	private void Awake()
	{
		if (!Application.isEditor || Application.isPlaying)
		{
			Object.Destroy((Object)(object)this);
		}
		else
		{
			SetValues();
		}
	}

	private Rigidbody Rig()
	{
		if (!Object.op_Implicit((Object)(object)rig))
		{
			rig = ((Component)this).GetComponentInParent<Rigidbody>();
		}
		return rig;
	}

	private RigCreator RigCreator()
	{
		if (!Object.op_Implicit((Object)(object)rigCreator))
		{
			rigCreator = ((Component)this).GetComponentInParent<RigCreator>();
		}
		return rigCreator;
	}

	private void Update()
	{
		if (mass != Rig().mass)
		{
			RigCreator().RigidbodyChanged(this, Rig().mass);
			SetValues();
		}
	}

	private void SetValues()
	{
		mass = Rig().mass;
	}
}
