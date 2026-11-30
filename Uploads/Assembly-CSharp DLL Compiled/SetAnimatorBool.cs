using UnityEngine;

public class SetAnimatorBool : MonoBehaviour
{
	public string param = "Enabled";

	public bool on;

	private void Update()
	{
		((Component)this).GetComponent<Animator>().SetBool(param, on);
	}
}
