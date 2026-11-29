using UnityEngine;

namespace Peak;

[DefaultExecutionOrder(-998)]
public class HashGridSpawner : MonoBehaviour
{
	[SerializeField]
	private GameObject[] m_shoreBiome;

	[SerializeField]
	private GameObject[] m_tropicsBiome;

	[SerializeField]
	private GameObject[] m_rootsBiome;

	[SerializeField]
	private GameObject[] m_alpineBiome;

	[SerializeField]
	private GameObject[] m_mesaBiome;

	[SerializeField]
	private GameObject[] m_calderaBiome;

	[SerializeField]
	private GameObject[] m_gloomBiome;

	[SerializeField]
	private GameObject[] m_kilnBiome;

	[SerializeField]
	private GameObject[] m_citadelBiome;

	[SerializeField]
	private GameObject[] m_global;
}
