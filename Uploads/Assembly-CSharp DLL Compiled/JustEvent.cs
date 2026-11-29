using UnityEngine;
using UnityEngine.Events;

public class JustEvent : MonoBehaviour
{
	public UnityEvent event1;

	private void CallEvent1()
	{
		event1.Invoke();
	}
}
