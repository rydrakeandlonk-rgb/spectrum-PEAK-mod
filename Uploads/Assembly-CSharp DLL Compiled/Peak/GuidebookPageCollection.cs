using System.Collections.Generic;
using UnityEngine;
using Zorro.Core;

namespace Peak;

[CreateAssetMenu(fileName = "GuidebookPageCollection", menuName = "Scriptable Objects/GuidebookPageCollection")]
public class GuidebookPageCollection : SingletonAsset<GuidebookPageCollection>
{
	public Guidebook[] pages;

	private List<Guidebook> validPages = new List<Guidebook>();

	public bool TryGetPage(GuidebookData.GUIDEBOOKPAGEFLAGS flag, out GameObject result)
	{
		result = null;
		if (flag == GuidebookData.GUIDEBOOKPAGEFLAGS.None)
		{
			return false;
		}
		Guidebook[] array = pages;
		foreach (Guidebook guidebook in array)
		{
			if ((Object)(object)guidebook != (Object)null && guidebook.pageFlag == flag)
			{
				result = ((Component)guidebook).gameObject;
				return true;
			}
		}
		return false;
	}

	public bool TryPickPageToSpawn(Vector3 position, out GameObject result)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		validPages.Clear();
		result = null;
		for (int num = pages.Length - 1; num >= 0; num--)
		{
			if (pages[num].GuidebookPageValid(position))
			{
				validPages.Add(pages[num]);
				if (!Singleton<AchievementManager>.Instance.guidebookData.IsPageSeen(pages[num].pageFlag))
				{
					result = ((Component)pages[num]).gameObject;
					return true;
				}
			}
		}
		if (validPages.Count > 0)
		{
			result = ((Component)validPages.RandomSelection((Guidebook p) => 1)).gameObject;
			if ((Object)(object)result != (Object)null)
			{
				return true;
			}
		}
		return false;
	}
}
