using UnityEngine;
using UnityEngine.Events;

public class TimeEvent : MonoBehaviour
{
	private float counter;

	public float rate = 2f;

	public bool repeating;

	public UnityEvent timeEvent;

	private void Update()
	{
		counter += Time.deltaTime;
		if (counter > rate)
		{
			if (!repeating)
			{
				((Behaviour)this).enabled = false;
			}
			timeEvent.Invoke();
			counter = 0f;
		}
	}

	private void OnEnable()
	{
		counter = 0f;
	}
}
