using System;
using System.Collections;
using UnityEngine;

public class Transitions : MonoBehaviour
{
	private Transition[] transitions;

	public static Transitions instance;

	private void Awake()
	{
		instance = this;
		transitions = ((Component)this).GetComponentsInChildren<Transition>(true);
	}

	public void PlayTransition(TransitionType transitionType, Action action, float transitionInSpeed = 1f, float transitionOutSpeed = 1f)
	{
		Transition transition = GetTransition(transitionType);
		((MonoBehaviour)this).StartCoroutine(IPlayTransition());
		IEnumerator IPlayTransition()
		{
			((Component)transition).gameObject.SetActive(true);
			yield return transition.TransitionIn(transitionInSpeed);
			action?.Invoke();
			yield return transition.TransitionOut(transitionOutSpeed);
			((Component)transition).gameObject.SetActive(false);
		}
	}

	private Transition GetTransition(TransitionType transitionType)
	{
		for (int i = 0; i < transitions.Length; i++)
		{
			if (transitions[i].transitionType == transitionType)
			{
				return transitions[i];
			}
		}
		return null;
	}
}
