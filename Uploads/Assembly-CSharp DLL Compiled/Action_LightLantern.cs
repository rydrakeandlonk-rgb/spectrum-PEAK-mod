using UnityEngine;

public class Action_LightLantern : ItemAction
{
	private Lantern lantern;

	private void Awake()
	{
		lantern = ((Component)this).GetComponent<Lantern>();
	}

	public override void RunAction()
	{
		lantern.ToggleLantern();
	}
}
