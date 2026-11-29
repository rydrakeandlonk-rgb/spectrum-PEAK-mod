using UnityEngine;

public class Action_AddOrRemoveThorns : ItemAction
{
	public int thornCount;

	public bool specificBodyPart;

	public BodypartType location;

	public Vector3 minOffset;

	public Vector3 maxOffset;

	public override void RunAction()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		int i = thornCount;
		if (i > 0)
		{
			while (i > 0)
			{
				if (specificBodyPart)
				{
					Vector3 val = Vector3.Lerp(minOffset, maxOffset, Random.Range(0f, 1f));
					Transform transform = character.GetBodypart(location).transform;
					Vector3 position = transform.position + transform.TransformVector(val);
					character.refs.afflictions.AddThorn(position, 0);
				}
				else
				{
					character.refs.afflictions.AddThorn(0, 999, true);
				}
				i--;
			}
		}
		else
		{
			for (; i < 0; i++)
			{
				character.refs.afflictions.RemoveRandomThornLinq();
			}
		}
	}
}
