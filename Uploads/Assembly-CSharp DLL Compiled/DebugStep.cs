using UnityEngine;

public class DebugStep : MonoBehaviour
{
	public enum StepType
	{
		Update,
		FixedUpdate
	}

	public StepType stepType;

	private void FixedUpdate()
	{
		if (stepType == StepType.FixedUpdate)
		{
			Debug.Break();
		}
	}

	private void Update()
	{
		if (stepType == StepType.Update)
		{
			Debug.Break();
		}
	}
}
