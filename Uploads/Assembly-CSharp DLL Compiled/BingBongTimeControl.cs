using Photon.Pun;
using UnityEngine;

public class BingBongTimeControl : MonoBehaviour
{
	private PhotonView view;

	public float currentTimeScale = 1f;

	private float syncCounter;

	private BingBongPowers bingBongPowers;

	private string descr = "Reset time: [R]\n\nFreeze: [F]\n\nFaster: [LMB]\n\nSlower: [RMB]";

	private void Start()
	{
		view = ((Component)this).GetComponent<PhotonView>();
	}

	private void Update()
	{
		syncCounter += Time.unscaledDeltaTime;
		if (Input.GetKeyDown((KeyCode)114))
		{
			currentTimeScale = 1f;
		}
		if (Input.GetKeyDown((KeyCode)102))
		{
			currentTimeScale = 0f;
		}
		if (Input.GetKeyDown((KeyCode)323))
		{
			currentTimeScale += Mathf.Clamp(0.1f, currentTimeScale * 0.3f, 0.5f);
		}
		if (Input.GetKeyDown((KeyCode)324))
		{
			currentTimeScale -= Mathf.Clamp(0.1f, currentTimeScale * 0.3f, 0.5f);
		}
		currentTimeScale = Mathf.Clamp(currentTimeScale, 0.02f, 10f);
		if (Time.timeScale != currentTimeScale)
		{
			bingBongPowers.SetTip($"Time Scale: {currentTimeScale:P0}", 1);
			_ = syncCounter;
			_ = 0.1f;
		}
	}

	private void OnDestroy()
	{
		Time.timeScale = 1f;
	}

	private void OnEnable()
	{
		bingBongPowers = ((Component)this).GetComponent<BingBongPowers>();
		bingBongPowers.SetTexts("TIME", descr);
	}
}
