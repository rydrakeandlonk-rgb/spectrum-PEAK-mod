using Peak.Afflictions;
using UnityEngine;

public class Action_ApplyAffliction : ItemAction
{
	[SerializeReference]
	public Affliction affliction;

	[SerializeReference]
	public Affliction[] extraAfflictions;

	public override void RunAction()
	{
		if (this.affliction == null)
		{
			return;
		}
		character.refs.afflictions.AddAffliction(this.affliction);
		if (extraAfflictions != null)
		{
			Affliction[] array = extraAfflictions;
			foreach (Affliction affliction in array)
			{
				character.refs.afflictions.AddAffliction(affliction);
			}
		}
	}
}
