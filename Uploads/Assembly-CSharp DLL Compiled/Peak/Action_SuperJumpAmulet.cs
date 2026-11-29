using UnityEngine;

namespace Peak;

public class Action_SuperJumpAmulet : Action_ApplyAffliction
{
	public float petrifyPerUse;

	public GameObject vfxPrefab;

	public override void RunAction()
	{
		base.RunAction();
		character.refs.afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.Petrify, petrifyPerUse);
	}
}
