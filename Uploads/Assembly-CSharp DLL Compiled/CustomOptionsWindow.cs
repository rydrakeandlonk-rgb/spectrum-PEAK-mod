using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class CustomOptionsWindow : MenuWindow
{
	public Button closeButtonCustom;

	public BoardingPass boardingPass;

	public Transform spawnPoolList;

	public Transform mysticalSpawnPoolList;

	public CustomOptionItemToggle customOptionItemTogglePrefab;

	public Button restoreDefaultsButton;

	public Button miniRunButton;

	public GameObject miniRunOptions;

	public override bool selectOnOpen => true;

	public override bool closeOnPause => true;

	public override bool closeOnUICancel => true;

	public override Selectable objectToSelectOnOpen => (Selectable)(object)miniRunButton;

	protected override void Initialize()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		((UnityEvent)closeButtonCustom.onClick).AddListener((UnityAction)CloseCustomWindow);
		((UnityEvent)restoreDefaultsButton.onClick).AddListener((UnityAction)RestoreDefaults);
		((UnityEvent)miniRunButton.onClick).AddListener((UnityAction)ToggleMiniRunOptions);
		SpawnItemToggles();
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		ToggleMiniRunOptions();
	}

	protected override void OnClose()
	{
		base.OnClose();
		OpenBoardingPass();
	}

	private void SpawnItemToggles()
	{
		List<Item> modifiableItemPrefabs = RunSettings.ModifiableItemPrefabs;
		List<Item> list = new List<Item>();
		foreach (Item item in modifiableItemPrefabs)
		{
			if (item.itemTags.HasFlag(Item.ItemTags.Mystical))
			{
				list.Add(item);
			}
			else
			{
				Object.Instantiate<CustomOptionItemToggle>(customOptionItemTogglePrefab, spawnPoolList).Init(item);
			}
		}
		foreach (Item item2 in list)
		{
			Object.Instantiate<CustomOptionItemToggle>(customOptionItemTogglePrefab, mysticalSpawnPoolList).Init(item2);
		}
	}

	private void ToggleMiniRunOptions()
	{
		miniRunOptions.SetActive(RunSettings.GetValue(RunSettings.SETTINGTYPE.MiniRun, forceGetCustomValue: true) != RunSettings.GetDefaultValue(RunSettings.SETTINGTYPE.MiniRun));
	}

	private void CloseCustomWindow()
	{
		Close();
	}

	private void OpenBoardingPass()
	{
		boardingPass.openingFromCustomWindow = true;
		boardingPass.Open();
	}

	private void RestoreDefaults()
	{
		RunSettings.ResetAll();
		CustomOptionBase[] componentsInChildren = ((Component)this).GetComponentsInChildren<CustomOptionBase>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].RestoreDefault();
		}
		ToggleMiniRunOptions();
	}
}
