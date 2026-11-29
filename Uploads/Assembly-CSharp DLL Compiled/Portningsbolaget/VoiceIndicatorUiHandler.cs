using UnityEngine;

namespace Portningsbolaget;

public class VoiceIndicatorUiHandler : MonoBehaviour
{
	private void Awake()
	{
		((Component)this).gameObject.SetActive(false);
	}
}
