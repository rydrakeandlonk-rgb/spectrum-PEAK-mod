using Photon.Pun;
using UnityEngine;

namespace Portningsbolaget;

public class HashGridHandler : MonoBehaviour
{
	[SerializeField]
	private float m_checkDelay = 0.25f;

	[SerializeField]
	private Transform m_transform;

	[SerializeField]
	private PhotonView m_view;

	private Coroutine m_coroutine;
}
