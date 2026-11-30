using Photon.Pun;
using UnityEngine;
using UnityEngine.UI;
using Zorro.Core;

public class WaitingForPlayersUI : MonoBehaviour
{
	public Image[] scoutImages;

	public Color notReadyColor;

	private void Update()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < scoutImages.Length; i++)
		{
			((Component)scoutImages[i]).gameObject.SetActive(false);
		}
		int num = 0;
		foreach (Player allPlayer in PlayerHandler.GetAllPlayers())
		{
			bool hasClosedEndScreen = allPlayer.hasClosedEndScreen;
			PersistentPlayerData playerData = GameHandler.GetService<PersistentPlayerDataService>().GetPlayerData(((MonoBehaviourPun)allPlayer).photonView.Owner);
			Color color = Singleton<Customization>.Instance.skins[playerData.customizationData.currentSkin].color;
			if (num < scoutImages.Length)
			{
				((Component)scoutImages[num]).gameObject.SetActive(true);
				((Graphic)scoutImages[num]).color = (hasClosedEndScreen ? color : notReadyColor);
			}
			num++;
		}
	}
}
