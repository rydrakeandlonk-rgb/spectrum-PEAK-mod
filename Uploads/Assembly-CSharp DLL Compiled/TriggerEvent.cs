using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;
using UnityEngine.Events;

public class TriggerEvent : MonoBehaviour
{
	[Range(0f, 1f)]
	public float triggerChance = 1f;

	public bool onlyOnce;

	public bool waitForRenderFrame = true;

	public UnityEvent triggerEvent;

	private PhotonView view;

	private bool hasActivated;

	private bool hasTriggered;

	private List<Character> hits = new List<Character>();

	private void Start()
	{
		view = ((Component)this).GetComponentInParent<PhotonView>();
	}

	private void OnTriggerEnter(Collider other)
	{
		if ((!onlyOnce || (!hasActivated && !hasTriggered)) && !other.isTrigger && CharacterRagdoll.TryGetCharacterFromCollider(other, out var player) && !hits.Contains(player))
		{
			((MonoBehaviour)this).StartCoroutine(IHoldHit());
			TriggerEntered();
		}
		IEnumerator IHoldHit()
		{
			hits.Add(player);
			yield return (object)new WaitForSeconds(1f);
			hits.Remove(player);
		}
	}

	public void TriggerEntered()
	{
		if ((!onlyOnce || (!hasActivated && !hasTriggered)) && view.IsMine && !(triggerChance < Random.value))
		{
			hasActivated = true;
			view.RPC("RPCA_Trigger", (RpcTarget)0, new object[1] { ((Component)this).transform.GetSiblingIndex() });
		}
	}

	public void Trigger()
	{
		((MonoBehaviour)GameUtils.instance).StartCoroutine(TriggerRoutine());
	}

	private IEnumerator TriggerRoutine()
	{
		if (!onlyOnce || !hasTriggered)
		{
			if (waitForRenderFrame)
			{
				yield return (object)new WaitForEndOfFrame();
			}
			triggerEvent.Invoke();
			hasActivated = true;
			hasTriggered = true;
		}
	}
}
