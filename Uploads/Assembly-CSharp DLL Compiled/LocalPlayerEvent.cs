using UnityEngine;
using UnityEngine.Events;

public class LocalPlayerEvent : MonoBehaviour
{
	public UnityEvent isLocalEvent;

	public void Start()
	{
		if (((Component)this).GetComponentInParent<Character>().IsLocal)
		{
			isLocalEvent.Invoke();
		}
	}
}
