using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

public class AchievementManagerDebug : SerializedMonoBehaviour
{
	private AchievementManager achievementManager;

	[SerializeField]
	public Dictionary<RUNBASEDVALUETYPE, int> runBasedInts = new Dictionary<RUNBASEDVALUETYPE, int>();

	private void Awake()
	{
		achievementManager = ((Component)this).GetComponent<AchievementManager>();
	}

	private void Update()
	{
		runBasedInts = achievementManager.runBasedValueData.runBasedInts;
	}
}
