using System.Collections.Generic;
using UnityEngine;

public class MobManager : MonoBehaviour
{
	public static MobManager instance;

	public List<Mob> mobs = new List<Mob>();

	private int currentIndex;

	private void Awake()
	{
		instance = this;
	}

	private void Update()
	{
		if (mobs.Count != 0)
		{
			mobs[currentIndex].TestSleepMode();
			currentIndex = (currentIndex + 1) % mobs.Count;
		}
	}

	public void Register(Mob mob)
	{
		if (!mobs.Contains(mob))
		{
			mobs.Add(mob);
		}
	}

	public void Unregister(Mob mob)
	{
		mobs.Remove(mob);
		if (currentIndex >= mobs.Count)
		{
			currentIndex = 0;
		}
	}
}
