public class MobItemPhysicsSyncer : ItemPhysicsSyncer
{
	public float maxAngleUpdatePerSecond = 180f;

	protected override float maxAngleChangePerSecond => maxAngleUpdatePerSecond;
}
