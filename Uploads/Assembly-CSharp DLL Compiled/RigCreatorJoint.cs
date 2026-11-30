using UnityEngine;

[ExecuteInEditMode]
public class RigCreatorJoint : MonoBehaviour
{
	public float spring;

	internal ConfigurableJoint joint;

	internal Rigidbody rig;

	internal RigCreator rigCreator;

	private void Awake()
	{
		if (!Application.isEditor || Application.isPlaying)
		{
			Object.Destroy((Object)(object)this);
		}
	}

	private ConfigurableJoint Joint()
	{
		if (!Object.op_Implicit((Object)(object)joint))
		{
			joint = ((Component)this).GetComponentInParent<ConfigurableJoint>();
		}
		return joint;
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
		if (spring != CurrentSpring())
		{
			SetSpring(spring);
			RigCreator().JointChanged(this, CurrentSpring());
		}
	}

	private float CurrentSpring()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		JointDrive angularXDrive = Joint().angularXDrive;
		return angularXDrive.positionSpring / (Rig().mass * RigCreator().springMultiplier);
	}

	internal void SetSpring(float spring)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		JointDrive angularXDrive = Joint().angularXDrive;
		angularXDrive.positionSpring = Rig().mass * spring * RigCreator().springMultiplier;
		angularXDrive.positionDamper = Rig().mass * spring * 0.1f * RigCreator().springMultiplier;
		Joint().angularXDrive = angularXDrive;
		Joint().angularYZDrive = angularXDrive;
	}
}
