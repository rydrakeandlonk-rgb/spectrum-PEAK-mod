using System.Collections;
using DG.Tweening;
using Photon.Pun;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zorro.Core;
using Zorro.Core.CLI;

public class PassportManager : MenuWindow
{
	public static PassportManager instance;

	public Animator anim;

	public GameObject uiObject;

	public PassportTab[] tabs;

	public Customization.Type activeType;

	public PassportButton[] buttons;

	public PlayerCustomizationDummy dummy;

	public Camera dummyCamera;

	public TextMeshProUGUI nameText;

	public TextMeshProUGUI passportNumberText;

	private static string passportNumberString;

	public Color inactiveBorderColor;

	public Color activeBorderColor;

	public bool testUnlockAll;

	public SFX_Instance camIn;

	public SFX_Instance camOut;

	public GameObject buttonNext;

	public GameObject buttonPrev;

	public TextMeshProUGUI pageNumNext;

	public TextMeshProUGUI pageNumPrev;

	public PassportButton medalButton;

	public CustomizationOption medalOption;

	private bool closing;

	private int activeTabOptionCount;

	private int page;

	private int buttonsPerPage = 28;

	public override bool openOnStart => false;

	public override bool selectOnOpen => true;

	public override Selectable objectToSelectOnOpen => (Selectable)(object)buttons[0].button;

	public override bool closeOnPause => true;

	public override bool closeOnUICancel => true;

	public override bool autoHideOnClose => false;

	public void Awake()
	{
		instance = this;
		uiObject.SetActive(false);
	}

	[ConsoleCommand]
	public static void TestAllCosmetics()
	{
		if ((Object)(object)instance != (Object)null)
		{
			instance.testUnlockAll = true;
		}
	}

	public static string GeneratePassportNumber(string name)
	{
		string arg = GenerateCountryCode(name);
		int num = GenerateNumericCode(name, 9);
		return $"{arg}{num:D7}";
	}

	private static string GenerateCountryCode(string name)
	{
		name = name.ToUpper().Replace(" ", "");
		if (name.Length < 2)
		{
			name += "XX";
		}
		return $"{name[0]}";
	}

	private static int GenerateNumericCode(string input, int length)
	{
		return Mathf.Abs(input.GetHashCode()) % (int)Mathf.Pow(10f, (float)length);
	}

	public void ToggleOpen()
	{
		if (!closing)
		{
			if (!isOpen)
			{
				Open();
				uiObject.SetActive(true);
				OpenTab(activeType);
			}
			else
			{
				Close();
			}
		}
	}

	protected override void Initialize()
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		string characterName = Character.localCharacter.characterName;
		passportNumberString = GeneratePassportNumber(characterName);
		((TMP_Text)nameText).text = characterName;
		((TMP_Text)passportNumberText).text = passportNumberString;
		bool flag = Singleton<AchievementManager>.Instance.AllSixtyFourAchievementsUnlocked();
		((Component)medalButton).gameObject.SetActive(flag);
		if (flag)
		{
			medalButton.SetButton(medalOption, 0);
			((Graphic)medalButton.border).color = ((Character.localCharacter.refs.customization.currentMedal == 1) ? activeBorderColor : inactiveBorderColor);
		}
	}

	protected override void OnClose()
	{
		((MonoBehaviour)this).StartCoroutine(CloseRoutine());
	}

	private IEnumerator CloseRoutine()
	{
		closing = true;
		anim.Play("Close");
		CameraIn();
		yield return (object)new WaitForSeconds(0.5f);
		uiObject.SetActive(false);
		closing = false;
	}

	public void OpenTab(Customization.Type type)
	{
		activeType = type;
		int num = 0;
		for (int i = 0; i < tabs.Length; i++)
		{
			if (tabs[i].type == type)
			{
				num = i;
			}
			else
			{
				tabs[i].Close();
			}
		}
		tabs[num].Open();
		if (num == 4 || num == 6)
		{
			CameraOut();
		}
		else
		{
			CameraIn();
		}
		SetButtons(fromTabChange: true);
		dummy.UpdateDummy();
	}

	private void CameraIn()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		ShortcutExtensions.DOOrthoSize(dummyCamera, 0.6f, 0.2f);
		ShortcutExtensions.DOLocalMove(((Component)dummyCamera).transform, new Vector3(0f, 1.65f, 1f), 0.2f, false);
		if (Object.op_Implicit((Object)(object)camIn))
		{
			camIn.Play();
		}
	}

	private void CameraOut()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		ShortcutExtensions.DOOrthoSize(dummyCamera, 1.3f, 0.2f);
		ShortcutExtensions.DOLocalMove(((Component)dummyCamera).transform, new Vector3(0f, 1.05f, 1f), 0.2f, false);
		if (Object.op_Implicit((Object)(object)camOut))
		{
			camOut.Play();
		}
	}

	public void SetButtons(bool fromTabChange = false)
	{
		int num = SetActiveButton(fromTabChange);
		if (fromTabChange)
		{
			page = num / buttonsPerPage;
		}
		CustomizationOption[] list = Singleton<Customization>.Instance.GetList(activeType);
		activeTabOptionCount = list.Length;
		((TMP_Text)pageNumNext).text = (page + 2).ToString();
		((TMP_Text)pageNumPrev).text = page.ToString();
		buttonNext.SetActive(activeTabOptionCount > (page + 1) * buttonsPerPage);
		buttonPrev.SetActive(activeTabOptionCount > buttonsPerPage && page > 0);
		for (int i = 0; i < buttonsPerPage; i++)
		{
			int num2 = i;
			int num3 = i + page * buttonsPerPage;
			if (num3 < list.Length)
			{
				CustomizationOption option = list[num3];
				buttons[num2].SetButton(option, num3);
			}
			else
			{
				buttons[num2].SetButton(null, -1);
			}
		}
	}

	private int SetActiveButton(bool fromTabChange = false)
	{
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		PersistentPlayerData playerData = GameHandler.GetService<PersistentPlayerDataService>().GetPlayerData(PhotonNetwork.LocalPlayer);
		int num = playerData.customizationData.currentSkin;
		if (activeType == Customization.Type.Accessory)
		{
			num = playerData.customizationData.currentAccessory;
		}
		else if (activeType == Customization.Type.Eyes)
		{
			num = playerData.customizationData.currentEyes;
		}
		else if (activeType == Customization.Type.Mouth)
		{
			num = playerData.customizationData.currentMouth;
		}
		else if (activeType == Customization.Type.Fit)
		{
			num = playerData.customizationData.currentOutfit;
		}
		else if (activeType == Customization.Type.Hat)
		{
			num = playerData.customizationData.currentHat;
		}
		else if (activeType == Customization.Type.Sash)
		{
			num = playerData.customizationData.currentSash;
		}
		int num2 = page;
		if (fromTabChange)
		{
			num2 = num / buttonsPerPage;
		}
		for (int i = 0; i < buttons.Length; i++)
		{
			((Graphic)buttons[i].border).color = ((num == i + num2 * buttonsPerPage) ? activeBorderColor : inactiveBorderColor);
		}
		return num;
	}

	public void SetOption(CustomizationOption option, int index)
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		if (option.type == Customization.Type.Skin)
		{
			CharacterCustomization.SetCharacterSkinColor(index);
		}
		else if (option.type == Customization.Type.Eyes)
		{
			CharacterCustomization.SetCharacterEyes(index);
		}
		else if (option.type == Customization.Type.Mouth)
		{
			CharacterCustomization.SetCharacterMouth(index);
		}
		else if (option.type == Customization.Type.Accessory)
		{
			CharacterCustomization.SetCharacterAccessory(index);
		}
		else if (option.type == Customization.Type.Fit)
		{
			CharacterCustomization.SetCharacterOutfit(index);
		}
		else if (option.type == Customization.Type.Hat)
		{
			CharacterCustomization.SetCharacterHat(index);
		}
		else if (option.type == Customization.Type.Sash)
		{
			CharacterCustomization.SetCharacterSash(index);
		}
		else if (option.type == Customization.Type.Medal)
		{
			CharacterCustomization.SetCharacterMedal((Character.localCharacter.refs.customization.currentMedal != 1) ? 1 : 0);
			((Graphic)medalButton.border).color = ((Character.localCharacter.refs.customization.currentMedal == 1) ? activeBorderColor : inactiveBorderColor);
		}
		SetActiveButton();
		dummy.UpdateDummy();
	}

	public void PageNext()
	{
		page++;
		if (page > (activeTabOptionCount - 1) / buttonsPerPage)
		{
			page = (activeTabOptionCount - 1) / buttonsPerPage;
		}
		SetButtons();
	}

	public void PagePrev()
	{
		page--;
		if (page < 0)
		{
			page = 0;
		}
		SetButtons();
	}
}
