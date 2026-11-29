using UnityEngine;

public class EndCutsceneScoutHelper : MonoBehaviour
{
	public bool alone;

	private void OnEnable()
	{
		((Component)this).GetComponent<Animator>().SetBool("Alone", alone);
	}
}
