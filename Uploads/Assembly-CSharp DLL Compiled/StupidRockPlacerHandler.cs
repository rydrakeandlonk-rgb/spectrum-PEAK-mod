using UnityEngine;

public class StupidRockPlacerHandler : MonoBehaviour
{
	public float amount = 1f;

	private void Start()
	{
	}

	private void ReDo()
	{
		StupidRockPlacer[] componentsInChildren = ((Component)this).GetComponentsInChildren<StupidRockPlacer>();
		StupidRockPlacer[] array = componentsInChildren;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Clear();
		}
		array = componentsInChildren;
		foreach (StupidRockPlacer stupidRockPlacer in array)
		{
			int num = stupidRockPlacer.amount;
			stupidRockPlacer.amount = (int)(amount * (float)stupidRockPlacer.amount);
			stupidRockPlacer.Go();
			stupidRockPlacer.amount = num;
		}
	}

	private void Clear()
	{
		StupidRockPlacer[] componentsInChildren = ((Component)this).GetComponentsInChildren<StupidRockPlacer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].Clear();
		}
	}

	private void Update()
	{
	}
}
