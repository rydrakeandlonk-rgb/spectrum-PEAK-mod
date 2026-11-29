using UnityEngine;

public class Action_Guidebook : ItemAction
{
	private Guidebook guidebook;

	private void Awake()
	{
		guidebook = ((Component)this).GetComponent<Guidebook>();
	}

	public override void RunAction()
	{
		guidebook.ToggleGuidebook();
	}
}
