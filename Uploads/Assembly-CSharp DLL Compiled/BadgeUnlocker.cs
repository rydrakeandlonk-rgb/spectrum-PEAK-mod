using UnityEngine;

public class BadgeUnlocker : MonoBehaviour
{
	public int testBadge;

	public bool useTestBadge;

	private Character character;

	public Renderer badgeSashRenderer;

	private void Start()
	{
		character = ((Component)this).GetComponent<Character>();
	}

	public void Update()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (useTestBadge)
		{
			int num = GUIManager.instance.mainBadgeManager.badgeData.Length;
			Texture2D val = new Texture2D(num, 1);
			((Texture)val).filterMode = (FilterMode)0;
			for (int i = 0; i < num; i++)
			{
				val.SetPixel(i, 1, Color.black);
			}
			val.SetPixel(testBadge, 1, Color.white);
			val.Apply();
			badgeSashRenderer.materials[0].SetTexture("BadgeUnlockTexture", (Texture)(object)val);
		}
	}

	public static void SetBadges(Character refCharacter, Renderer sashRenderer)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		int num = refCharacter.data.badgeStatus.Length;
		if (num == 0)
		{
			return;
		}
		Texture2D val = new Texture2D(num, 1);
		((Texture)val).filterMode = (FilterMode)0;
		for (int i = 0; i < num; i++)
		{
			if (refCharacter.data.badgeStatus[i])
			{
				if ((Object)(object)GUIManager.instance.mainBadgeManager.badgeData[i] != (Object)null)
				{
					val.SetPixel(GUIManager.instance.mainBadgeManager.badgeData[i].visualID, 1, Color.white);
				}
				else
				{
					val.SetPixel(i, 1, Color.white);
				}
			}
			else if ((Object)(object)GUIManager.instance.mainBadgeManager.badgeData[i] != (Object)null)
			{
				val.SetPixel(GUIManager.instance.mainBadgeManager.badgeData[i].visualID, 1, Color.black);
			}
			else
			{
				val.SetPixel(i, 1, Color.black);
			}
		}
		val.Apply();
		if (!((Object)(object)sashRenderer == (Object)null))
		{
			sashRenderer.materials[0].SetTexture("BadgeUnlockTexture", (Texture)(object)val);
		}
	}

	public void BadgeUnlockVisual()
	{
		if (!Object.op_Implicit((Object)(object)character))
		{
			character = ((Component)this).GetComponent<Character>();
		}
		SetBadges(character, badgeSashRenderer);
	}
}
