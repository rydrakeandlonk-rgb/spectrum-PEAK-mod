using System;
using System.Collections;
using Photon.Pun;
using TMPro;
using UnityEngine;

public class Action_AskBingBong : ItemAction
{
	public delegate void AskEvent(AudioClip clip);

	[Serializable]
	public class BingBongResponse
	{
		public string subtitleID;

		public SFX_Instance sfx;

		public AnimationCurve mouthCurve;

		public float mouthCurveTime = 1f;
	}

	public AnimationCurve animationCurve;

	public SFX_Instance shake;

	public SFX_Instance squeak;

	public BingBongResponse[] responses;

	public Animator squishAnim;

	public Animator anim;

	public bool debugCycle;

	private int debug;

	public TextMeshPro subtitles;

	private float lastAsked;

	public AnimationCurve scaleCurve;

	public AudioSource source;

	public static int MOUTHBLENDID = Animator.StringToHash("Mouth Blend");

	private Coroutine askRoutine;

	private Coroutine subtitleRoutine;

	public event AskEvent OnAsk;

	public override void RunAction()
	{
		int num = Random.Range(0, responses.Length);
		if (debugCycle)
		{
			num = debug;
			debug++;
			if (debug >= responses.Length)
			{
				debug = 0;
			}
		}
		((MonoBehaviourPun)item).photonView.RPC("Ask", (RpcTarget)0, new object[2]
		{
			num,
			Time.time < lastAsked + 1f
		});
		if (Time.time > lastAsked + 1f)
		{
			lastAsked = Time.time;
		}
	}

	[PunRPC]
	public void Ask(int index, bool spamming)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)item.holderCharacter != (Object)null)
		{
			squishAnim.SetTrigger("Squish");
			SFX_Player.instance.PlaySFX(squeak, ((Component)this).transform.position, ((Component)this).transform);
			((Component)subtitles).gameObject.SetActive(false);
			if (askRoutine != null)
			{
				((MonoBehaviour)this).StopCoroutine(askRoutine);
			}
			((MonoBehaviour)this).StartCoroutine(AskRoutine(index, spamming));
		}
	}

	private IEnumerator SubtitleRoutine(string subtitleID)
	{
		yield return (object)new WaitForSeconds(0.19f);
		string text = LocalizedText.GetText(subtitleID);
		((Component)subtitles).gameObject.SetActive(true);
		((TMP_Text)subtitles).text = text;
		float t = 0f;
		while (t < 1.8f / source.pitch)
		{
			t += Time.deltaTime;
			((TMP_Text)subtitles).alpha = Mathf.Clamp01(t * 12f);
			subtitles.transform.localScale = Vector3.one * scaleCurve.Evaluate(Vector3.Distance(subtitles.transform.position, ((Component)MainCamera.instance.cam).transform.position));
			subtitles.transform.forward = ((Component)MainCamera.instance.cam).transform.forward;
			yield return null;
		}
		((Component)subtitles).gameObject.SetActive(false);
	}

	private IEnumerator AskRoutine(int index, bool spamming)
	{
		float t = 0f;
		while (t < 0.5f)
		{
			item.holderCharacter.refs.items.UpdateAttachedItem();
			t += Time.deltaTime;
			yield return null;
		}
		if (spamming)
		{
			yield break;
		}
		source.Stop();
		((Component)subtitles).gameObject.SetActive(false);
		yield return (object)new WaitForSeconds(0.5f);
		if (subtitleRoutine != null)
		{
			((MonoBehaviour)this).StopCoroutine(subtitleRoutine);
		}
		subtitleRoutine = ((MonoBehaviour)this).StartCoroutine(SubtitleRoutine(responses[index].subtitleID));
		if ((Object)(object)responses[index].sfx != (Object)null)
		{
			source.PlayOneShot(responses[index].sfx.clips[0]);
			if (OnAsk != null)
			{
				OnAsk(responses[index].sfx.clips[0]);
			}
		}
	}
}
