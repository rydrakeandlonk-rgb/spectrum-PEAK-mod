using UnityEngine;

public class Action_LightCandle : ItemAction
{
	private Candle candle;

	private void Awake()
	{
		candle = ((Component)this).GetComponent<Candle>();
	}

	public override void RunAction()
	{
		candle.ToggleCandle();
	}
}
