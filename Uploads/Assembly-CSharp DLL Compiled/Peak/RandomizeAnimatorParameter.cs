using UnityEngine;

namespace Peak;

[RequireComponent(typeof(Animator))]
public class RandomizeAnimatorParameter : MonoBehaviour
{
	private const string k_ParameterNameDefault = "RandomParameter";

	[SerializeField]
	private string RandomizedParameter = "RandomParameter";

	public void OnEnable()
	{
		((Component)this).GetComponent<Animator>().SetFloat(RandomizedParameter, Random.value);
	}
}
