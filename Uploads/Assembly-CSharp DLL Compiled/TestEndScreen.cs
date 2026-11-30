using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TestEndScreen : MonoBehaviour
{
	public CanvasGroup canvasGroup;

	public EndScreenScoutWindow[] scoutWindows;

	public TMP_Text endTime;

	public GameObject buttons;

	public GameObject peakBanner;

	public GameObject deadBanner;

	public GameObject yourFriendsWonBanner;

	public Image[] scouts;

	public Image[] scoutsAtPeak;

	public RectTransform timelinePanel;

	public float waitTime = 5f;

	public Image pip;

	public Image deadPip;

	public Image passedOutPip;

	public Image revivedPip;

	public Transform[] scoutLines;

	public Material passedOutMaterial;

	[Header("Debug Settings")]
	public Color[] scoutColors;

	public float runTimeInSeconds = 3600f;

	public bool didLocalWin = true;

	public bool didOthersWin = true;

	public int numTimelinePoints = 400;

	[Range(1f, 2f)]
	public float climbIntervalVariance = 1.5f;

	private bool inPopupView;

	private Image[] oldPip = new Image[4];

	private void RunTest()
	{
		((Component)this).gameObject.SetActive(true);
		((MonoBehaviour)this).StartCoroutine(EndSequenceRoutine((Random.value + 0.75f) * runTimeInSeconds, didLocalWin, didOthersWin));
	}

	private IEnumerator EndSequenceRoutine(float runTime, bool localWon, bool othersWon)
	{
		canvasGroup.alpha = 0f;
		DOTweenModuleUI.DOFade(canvasGroup, 1f, 1f);
		for (int i = 0; i < scoutWindows.Length; i++)
		{
			if (i < 4)
			{
				((Component)scoutWindows[i]).gameObject.SetActive(true);
				scoutWindows[i].Init(i == 0, $"Scout{i + 1}", scoutColors[i]);
			}
			else
			{
				((Component)scoutWindows[i]).gameObject.SetActive(false);
			}
		}
		((Component)endTime).gameObject.SetActive(false);
		buttons.SetActive(false);
		peakBanner.SetActive(localWon);
		yourFriendsWonBanner.SetActive(!localWon & othersWon);
		deadBanner.SetActive(!localWon && !othersWon);
		yield return (object)new WaitForSeconds(2f);
		try
		{
			endTime.text = GetTimeString(runTime);
			((Component)endTime).gameObject.SetActive(true);
		}
		catch (Exception value)
		{
			Console.WriteLine(value);
		}
		yield return (object)new WaitForSeconds(1f);
		yield return ((MonoBehaviour)this).StartCoroutine(TimelineRoutine(GenerateMockTimelines()));
		yield return (object)new WaitForSeconds(0.5f);
		buttons.SetActive(true);
	}

	private List<List<EndScreen.TimelineInfo>> GenerateMockTimelines()
	{
		float num = Random.value * 100f;
		float num2 = climbIntervalVariance * 1200f / (float)numTimelinePoints;
		List<List<EndScreen.TimelineInfo>> list = new List<List<EndScreen.TimelineInfo>>();
		for (int i = 0; i < 1; i++)
		{
			float num3 = num;
			float num4 = 0f;
			List<EndScreen.TimelineInfo> list2 = new List<EndScreen.TimelineInfo>();
			int num5 = 10;
			float num6 = 1f;
			for (int j = 0; j < numTimelinePoints; j++)
			{
				if (j == num5)
				{
					num6 = Mathf.Sign(Random.value * 2f - 1f);
					num5 += Mathf.FloorToInt(Random.value * (float)numTimelinePoints / 100f);
				}
				list2.Add(new EndScreen.TimelineInfo(Biome.BiomeType.Wisconsin, num4, num3));
				num3 += 10f;
				num4 += Mathf.Clamp(num6 * (3f * Random.value * num2 - Random.value * num2), 0f, 1200f);
			}
			list.Add(list2);
		}
		for (int k = 1; k < 4; k++)
		{
			int num7 = 64;
			for (int l = 1; l < k; l++)
			{
				num7 /= 2;
			}
			list.Add(CharacterStats.Downsample(list[0], num7));
		}
		return list;
	}

	private string GetTimeString(float totalSeconds)
	{
		int num = Mathf.FloorToInt(totalSeconds);
		int num2 = num / 3600;
		int num3 = num % 3600 / 60;
		int num4 = num % 60;
		return $"{num2}:{num3:00}:{num4:00}";
	}

	private IEnumerator TimelineRoutine(List<List<EndScreen.TimelineInfo>> timelineInfos)
	{
		for (int i = 0; i < scouts.Length; i++)
		{
			((Component)scouts[i]).gameObject.SetActive(false);
			((Component)scoutsAtPeak[i]).gameObject.SetActive(false);
		}
		for (int j = 0; j < 4; j++)
		{
			if (j < scouts.Length)
			{
				Color color = scoutColors[j];
				color.a = 1f;
				((Graphic)scouts[j]).color = color;
				((Graphic)scoutsAtPeak[j]).color = ((Graphic)scouts[j]).color;
			}
		}
		yield return (object)new WaitForSeconds(0.1f);
		for (int k = 0; k < timelineInfos.Count; k++)
		{
			if (k < scouts.Length)
			{
				((Component)scouts[k]).gameObject.SetActive(true);
			}
		}
		int num = 1;
		for (int l = 0; l < timelineInfos.Count; l++)
		{
			if (timelineInfos[l].Count > num)
			{
				num = timelineInfos[l].Count;
			}
		}
		List<EndScreen.TimelineInfo> list = timelineInfos[0];
		float maxTime = list[list.Count - 1].time;
		float startTime = timelineInfos[0][0].time;
		maxTime -= startTime;
		if (maxTime == 0f)
		{
			maxTime = 1f;
		}
		float yieldTime = Mathf.Min(waitTime * Time.deltaTime / (float)num, 0.2f);
		int count = timelineInfos.Count;
		List<int> timelineIndices = new List<int>(count);
		for (int m = 0; m < count; m++)
		{
			timelineIndices.Add(0);
		}
		List<int> timelinesFinished = new List<int>();
		while (timelinesFinished.Count < timelineInfos.Count)
		{
			float num2 = float.MaxValue;
			int num3 = 0;
			for (int num4 = timelineIndices.Count - 1; num4 >= 0; num4--)
			{
				int num5 = timelineIndices[num4];
				if (num5 >= timelineInfos[num4].Count)
				{
					if (!timelinesFinished.Contains(num4))
					{
						timelinesFinished.Add(num4);
					}
				}
				else
				{
					float time = timelineInfos[num4][num5].time;
					if (!(time >= num2))
					{
						num2 = time;
						num3 = num4;
					}
				}
			}
			List<EndScreen.TimelineInfo> list2 = timelineInfos[num3];
			int index = timelineIndices[num3];
			DrawPip(num3, list2[index], maxTime, startTime, ((Graphic)scouts[num3]).color);
			if (!list2[index].dead && !list2[index].died)
			{
				scoutWindows[num3].UpdateAltitude(CharacterStats.UnitsToMeters(list2[index].height));
			}
			timelineIndices[num3]++;
			yield return (object)new WaitForSeconds(yieldTime * 0.33f);
		}
		for (int n = 0; n < timelineInfos.Count; n++)
		{
			Debug.Log((object)$"Checking timeline info {n}, has infos: {timelineInfos[n].Count}");
			if (timelineInfos[n].Count > 0)
			{
				CheckPeak(n, timelineInfos[n][timelineInfos[n].Count - 1]);
				yield return (object)new WaitForSeconds(0.25f);
			}
		}
	}

	public void PopupNext()
	{
		inPopupView = false;
	}

	public void DrawPip(int playerIndex, EndScreen.TimelineInfo heightTime, float maxTime, float startTime, Color color)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		if (!heightTime.dead)
		{
			Image val = Object.Instantiate<Image>(heightTime.revived ? revivedPip : (heightTime.justPassedOut ? passedOutPip : (heightTime.died ? deadPip : pip)), scoutLines[playerIndex]);
			((Graphic)val).color = color;
			((Graphic)((Component)((Component)val).transform.GetChild(0)).GetComponent<Image>()).color = ((Graphic)val).color;
			float num = 1200f;
			((Component)val).transform.localPosition = new Vector3(timelinePanel.sizeDelta.x * Mathf.Clamp01((heightTime.time - startTime) / maxTime), timelinePanel.sizeDelta.y * heightTime.height / num, 0f);
			Transform transform = ((Component)val).transform;
			transform.localPosition += Vector3.up * (float)playerIndex * 2f;
			((Component)scouts[playerIndex]).transform.localPosition = ((Component)val).transform.localPosition;
			if (Object.op_Implicit((Object)(object)oldPip[playerIndex]))
			{
				((Component)val).transform.right = ((Component)oldPip[playerIndex]).transform.position - ((Component)val).transform.position;
				((Graphic)val).rectTransform.sizeDelta = new Vector2(Vector3.Distance(((Component)val).transform.position, ((Component)oldPip[playerIndex]).transform.position) / ((Transform)timelinePanel).lossyScale.x, 1.5f);
			}
			if (heightTime.died)
			{
				((Component)scouts[playerIndex]).gameObject.SetActive(false);
				((Graphic)((Component)((Component)val).transform.GetChild(2)).GetComponent<Image>()).color = ((Graphic)val).color;
				((Component)((Component)val).transform.GetChild(2)).transform.rotation = Quaternion.identity;
			}
			if (heightTime.justPassedOut)
			{
				((Graphic)((Component)((Component)val).transform.GetChild(2)).GetComponent<Image>()).color = ((Graphic)val).color;
				((Component)((Component)val).transform.GetChild(2)).transform.rotation = Quaternion.identity;
			}
			else if (heightTime.passedOut)
			{
				((Graphic)((Component)((Component)val).transform.GetChild(0)).GetComponent<Image>()).material = passedOutMaterial;
			}
			if (heightTime.revived)
			{
				((Graphic)((Component)((Component)val).transform.GetChild(2)).GetComponent<Image>()).color = ((Graphic)val).color;
				((Component)((Component)val).transform.GetChild(2)).transform.rotation = Quaternion.identity;
				((Component)((Component)val).transform.GetChild(0)).gameObject.SetActive(false);
				((Component)scouts[playerIndex]).gameObject.SetActive(true);
			}
			oldPip[playerIndex] = val;
		}
	}

	public void CheckPeak(int playerIndex, EndScreen.TimelineInfo timelineInfo)
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		if (playerIndex < scouts.Length && timelineInfo.time >= 0.99f && timelineInfo.height >= 1f && !((Component)scoutsAtPeak[playerIndex]).gameObject.activeSelf && !timelineInfo.dead && timelineInfo.won)
		{
			((Component)scouts[playerIndex]).gameObject.SetActive(false);
			((Component)scoutsAtPeak[playerIndex]).gameObject.SetActive(true);
			((Component)scoutsAtPeak[playerIndex]).transform.SetSiblingIndex(1);
			((Graphic)scoutsAtPeak[playerIndex]).rectTransform.sizeDelta = Vector2.op_Implicit(Vector3.zero);
			TweenSettingsExtensions.SetEase<TweenerCore<Vector2, Vector2, VectorOptions>>(DOTweenModuleUI.DOSizeDelta(((Graphic)scoutsAtPeak[playerIndex]).rectTransform, Vector2.op_Implicit(Vector3.one * 15f), 0.25f, false), (Ease)27);
		}
	}
}
