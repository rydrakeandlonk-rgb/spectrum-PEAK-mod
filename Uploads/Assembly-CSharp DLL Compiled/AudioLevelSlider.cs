using System;
using Peak.UI;
using Photon.Pun;
using Photon.Realtime;
using Portningsbolaget;
using Portningsbolaget.Photon;
using Portningsbolaget.Platforms;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class AudioLevelSlider : MonoBehaviour
{
	private SelectableSlider _container;

	public TextMeshProUGUI playerName;

	public TextMeshProUGUI percent;

	public Player player;

	public Slider slider;

	public Image bar;

	public Gradient barGradient;

	public Sprite[] audioSprites;

	public Sprite mutedAudioSprite;

	public Image icon;

	public GameObject isLocalObject;

	public GameObject isNotLocalObject;

	public GameObject crown;

	public Color playerColorGold;

	public Color playerColorDefault;

	public PlayerUI m_PlayerUI;

	public SelectableSlider ParentContainer => _container;

	public bool isLocal => player.IsLocal;

	private void Awake()
	{
		((UnityEvent<float>)(object)slider.onValueChanged).AddListener((UnityAction<float>)OnSliderChanged);
	}

	public void Init(Player newPlayer)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		player = newPlayer;
		_ = player;
		bool flag = player != null && !PhotonNetwork.OfflineMode;
		((Component)this).gameObject.SetActive(flag);
		if ((Object)(object)playerName != (Object)null)
		{
			((TMP_Text)playerName).textWrappingMode = (TextWrappingModes)0;
		}
		if (flag)
		{
			PhotonUtility.IsOnPlatform(player, (Action<bool>)((bool isOnPlatform) =>
			{
				//IL_0144: Unknown result type (might be due to invalid IL or missing references)
				//IL_0137: Unknown result type (might be due to invalid IL or missing references)
				Debug.Log((object)$"[PlatformCheck/IsOnPlatform] Is on platform {isOnPlatform} for player {player.NickName} {player.IsMasterClient}");
				_container = ((Component)this).GetComponent<SelectableSlider>();
				_container.Init();
				bool flag2 = player.IsLocal;
				isLocalObject.SetActive(flag2);
				isNotLocalObject.SetActive(!flag2);
				crown.SetActive(player.IsMasterClient);
				if (isOnPlatform)
				{
					((TMP_Text)playerName).text = player.NickName;
				}
				else
				{
					PlatformManager.Platform.FilterProfanity(player.NickName, (Action<string>)((string result) =>
					{
						((TMP_Text)playerName).text = result;
					}));
				}
				((Graphic)playerName).color = (player.IsMasterClient ? playerColorGold : playerColorDefault);
				slider.SetValueWithoutNotify(AudioLevels.GetPlayerLevel(player.UserId));
				m_PlayerUI.Initialize(newPlayer);
			}));
		}
		Slider val = slider;
		RectTransform val2 = ((val != null) ? ((Component)val).GetComponent<RectTransform>() : null);
		if ((Object)(object)val2 != (Object)null)
		{
			Vector2 anchoredPosition = val2.anchoredPosition;
			anchoredPosition.y = -84f;
			val2.anchoredPosition = anchoredPosition;
			Debug.Log((object)"Need to move slider to y pos -84");
		}
		else
		{
			Debug.Log((object)"RectTransform on Slider is null");
		}
		((Graphic)bar).color = barGradient.Evaluate(slider.value);
		((TMP_Text)percent).text = Mathf.RoundToInt(slider.value * 200f) + "%";
	}

	private void OnSliderChanged(float newValue)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (player != null)
		{
			AudioLevels.SetPlayerLevel(player.UserId, newValue);
			icon.sprite = ((newValue == 0f) ? mutedAudioSprite : audioSprites[Mathf.FloorToInt(newValue * 2.99f)]);
			((Graphic)bar).color = barGradient.Evaluate(newValue);
			((TMP_Text)percent).text = Mathf.RoundToInt(newValue * 200f) + "%";
		}
	}
}
