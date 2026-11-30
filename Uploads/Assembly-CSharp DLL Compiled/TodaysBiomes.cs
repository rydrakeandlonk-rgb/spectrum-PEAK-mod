using System.Collections;
using UnityEngine;
using Zorro.Core;

public class TodaysBiomes : MonoBehaviour
{
	public GameObject shoreIcon;

	public GameObject tropicsIcon;

	public GameObject alpineIcon;

	public GameObject mesaIcon;

	public GameObject kilnIcon;

	private void Start()
	{
		shoreIcon.SetActive(false);
		tropicsIcon.SetActive(false);
		alpineIcon.SetActive(false);
		mesaIcon.SetActive(false);
		kilnIcon.SetActive(false);
		((MonoBehaviour)this).StartCoroutine(TrySetBiomes());
		IEnumerator TrySetBiomes()
		{
			bool set = false;
			while (!set)
			{
				NextLevelService service = GameHandler.GetService<NextLevelService>();
				if (service.Data.IsSome)
				{
					string biomeID = SingletonAsset<MapBaker>.Instance.GetBiomeID(service.Data.Value.CurrentLevelIndex + NextLevelService.debugLevelIndexOffset);
					SetBiomes(biomeID);
					set = true;
				}
				else
				{
					yield return (object)new WaitForSeconds(1f);
				}
			}
		}
	}

	private void SetBiomes(string biomes)
	{
		if (biomes.Contains('S'))
		{
			shoreIcon.SetActive(true);
		}
		if (biomes.Contains('T'))
		{
			tropicsIcon.SetActive(true);
		}
		if (biomes.Contains('A'))
		{
			alpineIcon.SetActive(true);
		}
		if (biomes.Contains('M'))
		{
			mesaIcon.SetActive(true);
		}
		if (biomes.Contains('K'))
		{
			kilnIcon.SetActive(true);
		}
	}
}
