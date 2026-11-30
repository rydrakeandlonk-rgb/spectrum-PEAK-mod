using System.Collections;
using UnityEngine;

public abstract class Transition : MonoBehaviour
{
	public TransitionType transitionType;

	public abstract IEnumerator TransitionIn(float speed = 1f);

	public abstract IEnumerator TransitionOut(float speed = 1f);
}
