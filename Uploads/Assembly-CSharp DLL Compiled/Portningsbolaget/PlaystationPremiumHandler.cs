using Photon.Pun;
using UnityEngine;

namespace Portningsbolaget;

[DefaultExecutionOrder(1)]
public class PlaystationPremiumHandler : MonoBehaviourPunCallbacks
{
	[SerializeField]
	private string m_gameScene = "Airport";

	private static bool s_changingScene;

	private bool m_loadingScreenActive = true;

	private bool m_shouldNotifyPremium;

	private float m_timer;
}
