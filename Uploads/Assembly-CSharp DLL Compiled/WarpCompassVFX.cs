using System;
using Photon.Pun;
using UnityEngine;
using UnityEngine.Rendering;

public class WarpCompassVFX : ItemVFX
{
	public Volume warpPost;

	public Volume warpPost2;

	public float maxCastProgress = 1.1f;

	public AnimationCurve warpPost2Curve;

	public CompassPointer compassPointer;

	public float timeStartedBeingUsedOnMe;

	private new void Start()
	{
		base.Start();
		GameUtils instance = GameUtils.instance;
		instance.OnUpdatedFeedData = (Action)Delegate.Combine(instance.OnUpdatedFeedData, new Action(OnUpdatedFeedData));
	}

	private void OnDestroy()
	{
		GameUtils instance = GameUtils.instance;
		instance.OnUpdatedFeedData = (Action)Delegate.Remove(instance.OnUpdatedFeedData, new Action(OnUpdatedFeedData));
	}

	protected override void Update()
	{
		base.Update();
		float num = item.castProgress;
		if ((!item.isUsingPrimary || item.finishedCast) && timeStartedBeingUsedOnMe == 0f)
		{
			num = 0f;
		}
		else if (timeStartedBeingUsedOnMe > 0f)
		{
			num = (Time.time - timeStartedBeingUsedOnMe) / item.totalSecondaryUsingTime;
		}
		((Behaviour)warpPost).enabled = warpPost.weight > 0.01f;
		((Behaviour)warpPost2).enabled = warpPost2.weight > 0.01f;
		if (warpPost2.weight >= 1f)
		{
			warpPost.weight = 0f;
		}
		else
		{
			warpPost.weight = Mathf.Lerp(warpPost.weight, num, Time.deltaTime * 10f);
		}
		warpPost2.weight = warpPost2Curve.Evaluate(warpPost.weight);
		if (Object.op_Implicit((Object)(object)compassPointer))
		{
			compassPointer.speedMultiplier = 1f + warpPost.weight * 4f;
		}
	}

	protected override void Shake()
	{
		GamefeelHandler.instance.AddPerlinShake(warpPost.weight * shakeAmount * Time.deltaTime * 100f);
	}

	private void OnUpdatedFeedData()
	{
		bool flag = false;
		foreach (FeedData item in GameUtils.instance.GetFeedDataForReceiver(((MonoBehaviourPun)Character.localCharacter).photonView.ViewID))
		{
			if (item.itemID == base.item.itemID)
			{
				flag = true;
				if (timeStartedBeingUsedOnMe == 0f)
				{
					timeStartedBeingUsedOnMe = Time.time;
				}
			}
		}
		if (!flag)
		{
			timeStartedBeingUsedOnMe = 0f;
		}
	}
}
