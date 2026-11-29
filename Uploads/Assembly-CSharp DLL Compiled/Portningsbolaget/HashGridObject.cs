using UnityEngine;
using UnityEngine.Events;

namespace Portningsbolaget;

[DefaultExecutionOrder(999)]
public class HashGridObject : MonoBehaviour
{
	[SerializeField]
	private int m_filterID;

	[SerializeField]
	private bool m_addAutomatically;

	[SerializeField]
	private UnityEvent m_onActivate;

	[SerializeField]
	private UnityEvent m_onDeactivate;

	private GameObject m_gameObject;

	private Transform m_transform;

	public bool IsActive { get; private set; } = true;

	public int FilterID => m_filterID;

	public GameObject gameObject => m_gameObject ?? ((Component)this).gameObject;

	public Transform transform => m_transform ?? ((Component)this).transform;

	public void AddToGrid()
	{
	}

	public void RemoveFromGrid()
	{
	}

	public void Activate(bool activate)
	{
		if (activate)
		{
			UnityEvent onActivate = m_onActivate;
			if (onActivate != null)
			{
				onActivate.Invoke();
			}
		}
		else
		{
			UnityEvent onDeactivate = m_onDeactivate;
			if (onDeactivate != null)
			{
				onDeactivate.Invoke();
			}
		}
		IsActive = activate;
	}

	public void Activate()
	{
		Activate(activate: true);
	}

	public void Deactivate()
	{
		Activate(activate: false);
	}
}
