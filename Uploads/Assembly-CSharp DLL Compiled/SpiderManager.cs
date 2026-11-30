using System.Collections.Generic;
using UnityEngine;

public class SpiderManager : MonoBehaviour
{
	public static SpiderManager instance;

	public List<Spider> spiders = new List<Spider>();

	private int currentIndex;

	private const int spidersPerFrame = 3;

	private void Awake()
	{
		instance = this;
	}

	private void Update()
	{
		if (spiders.Count != 0)
		{
			for (int i = 0; i < 3; i++)
			{
				spiders[currentIndex].Scan();
				currentIndex = (currentIndex + 1) % spiders.Count;
			}
		}
	}

	public void Register(Spider spider)
	{
		if (!spiders.Contains(spider))
		{
			spiders.Add(spider);
		}
	}

	public void Unregister(Spider spider)
	{
		spiders.Remove(spider);
		if (currentIndex >= spiders.Count)
		{
			currentIndex = 0;
		}
	}
}
