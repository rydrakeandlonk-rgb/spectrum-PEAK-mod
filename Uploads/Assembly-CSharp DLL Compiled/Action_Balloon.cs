using UnityEngine;

public class Action_Balloon : ItemAction
{
	public Balloon balloon;

	public override void RunAction()
	{
		if (Object.op_Implicit((Object)(object)character))
		{
			if (balloon.isBunch)
			{
				character.refs.balloons.TieNewBalloon(0);
				character.refs.balloons.TieNewBalloon(2);
				character.refs.balloons.TieNewBalloon(4);
			}
			else
			{
				character.refs.balloons.TieNewBalloon(balloon.colorIndex);
			}
		}
	}
}
