using UnityEngine;

public class LuggageCursed : Luggage
{
	public int minCurse;

	public int maxCurse;

	public float injuryAmt;

	public override void Interact_CastFinished(Character interactor)
	{
		if (interactor.IsLocal)
		{
			float num = (float)Random.Range(minCurse, maxCurse + 1) * 0.025f;
			if (num > 0f)
			{
				interactor.refs.afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.Curse, num);
			}
			if (interactor.data.isSkeleton)
			{
				interactor.refs.afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.Injury, injuryAmt * 0.125f);
			}
			else
			{
				interactor.refs.afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.Injury, injuryAmt);
			}
			base.Interact_CastFinished(interactor);
		}
	}
}
