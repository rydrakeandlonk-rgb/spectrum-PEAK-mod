using System.Collections;
using UnityEngine;

namespace Peak;

public class StatueSpawnRandomizationStep : LevelGenStep
{
	public static int statueSpawnOffset;

	protected const int MAX_RANDOM_VALUE = 12;

	private void RandomizeOffset()
	{
		statueSpawnOffset = Random.Range(0, 12);
	}

	public override IEnumerator Execute()
	{
		RandomizeOffset();
		yield break;
	}

	public override void ExecuteImmediately()
	{
		RandomizeOffset();
	}

	public override void Clear()
	{
	}
}
