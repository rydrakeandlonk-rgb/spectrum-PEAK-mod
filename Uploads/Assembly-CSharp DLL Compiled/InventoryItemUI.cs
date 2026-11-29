using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zorro.Core;

public class InventoryItemUI : MonoBehaviour
{
	public RectTransform rectTransform;

	public RawImage icon;

	public Image fill;

	public Image outline;

	public Image selectedSlotIcon;

	public Texture defaultIcon;

	public TextMeshProUGUI nameText;

	public bool isBackpack;

	public GameObject backpackFilledSlotsObject;

	public TextMeshProUGUI backpackFilledSlotsAmountText;

	private Sequence mySequence;

	private Item _itemPrefab;

	private bool _hasBackpack;

	public GameObject fuelBar;

	public Image fuelBarFill;

	public Texture backpackIcon;

	public Texture carryingIcon;

	public ItemInstanceData _itemData;

	private int cookedAmount;

	private Color defaultElementColor;

	public bool isTemporarySlot;

	private Vector2 startingSizeDelta;

	private bool powered;

	public void Start()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		startingSizeDelta = rectTransform.sizeDelta;
		defaultElementColor = ((Graphic)fill).color;
	}

	private void UpdateCookedAmount()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		IntItemData value;
		if (_itemData == null)
		{
			cookedAmount = 0;
			((Graphic)icon).color = Color.white;
		}
		else if (_itemData.TryGetDataEntry<IntItemData>(DataEntryKey.CookedAmount, out value) && cookedAmount != value.Value)
		{
			((Graphic)icon).color = Color.white;
			((Graphic)icon).color = ItemCooking.GetCookColor(value.Value);
			cookedAmount = value.Value;
		}
	}

	public void SetItem(ItemSlot slot)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		if (slot == null)
		{
			Clear();
		}
		if (isBackpack)
		{
			if (Object.op_Implicit((Object)(object)Character.observedCharacter.data.carriedPlayer))
			{
				((Graphic)icon).color = Character.observedCharacter.data.carriedPlayer.refs.customization.PlayerColor;
				icon.texture = carryingIcon;
				backpackFilledSlotsObject.SetActive(false);
				((Behaviour)icon).enabled = true;
				TrySetFuel(null);
				return;
			}
			if (slot.IsEmpty())
			{
				_hasBackpack = false;
				((Graphic)icon).color = new Color(0f, 0f, 0f, 0.5f);
				backpackFilledSlotsObject.SetActive(false);
				((Behaviour)icon).enabled = false;
				((Behaviour)fill).enabled = false;
				TrySetFuel(null);
				return;
			}
			((Behaviour)icon).enabled = true;
			icon.texture = (Texture)(object)slot.prefab.UIData.icon;
			_hasBackpack = true;
			((Graphic)icon).color = Color.white;
			_itemPrefab = slot.prefab;
			_itemData = slot.data;
			TrySetFuel(slot.data);
			if ((Object)(object)backpackFilledSlotsObject != (Object)null && slot.data.TryGetDataEntry<BackpackData>(DataEntryKey.BackpackData, out var value))
			{
				int num = value.FilledSlotCount();
				backpackFilledSlotsObject.SetActive(num > 0);
				((TMP_Text)backpackFilledSlotsAmountText).text = num.ToString();
			}
			return;
		}
		if ((Object)(object)_itemPrefab == (Object)(object)slot.prefab)
		{
			TrySetFuel(slot.data);
			UpdateNameText();
			UpdateCookedAmount();
			return;
		}
		_itemPrefab = slot.prefab;
		_itemData = slot.data;
		UpdateNameText();
		UpdateCookedAmount();
		SetSelected();
		if (!slot.IsEmpty())
		{
			if ((Object)(object)_itemPrefab == (Object)null)
			{
				((Component)icon).transform.localScale = Vector3.zero;
				TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOScale(((Component)icon).transform, 1f, 0.5f), (Ease)24);
			}
			icon.texture = (Texture)(object)_itemPrefab.UIData.GetIcon();
			((Behaviour)icon).enabled = true;
			TrySetFuel(slot.data);
		}
		else
		{
			Clear();
		}
	}

	public void Clear()
	{
		((Behaviour)fill).enabled = false;
		((Behaviour)icon).enabled = false;
		_itemPrefab = null;
		_itemData = null;
		((Behaviour)nameText).enabled = false;
		((TMP_Text)nameText).text = "";
		TrySetFuel(null);
	}

	public void TrySetFuel(ItemInstanceData data)
	{
		if (!Object.op_Implicit((Object)(object)fuelBar))
		{
			return;
		}
		if ((Object)(object)Character.observedCharacter != (Object)(object)Character.localCharacter)
		{
			fuelBar.SetActive(false);
			return;
		}
		if (data == null || (Object)(object)_itemPrefab == (Object)null || !data.HasData(DataEntryKey.UseRemainingPercentage) || _itemPrefab.UIData.hideFuel)
		{
			fuelBar.SetActive(false);
			fuelBarFill.fillAmount = 1f;
			return;
		}
		fuelBar.SetActive(true);
		if (data.TryGetDataEntry<FloatItemData>(DataEntryKey.UseRemainingPercentage, out var value))
		{
			fuelBarFill.fillAmount = value.Value;
		}
	}

	public void SetPowerActive(ItemInstanceData data)
	{
		BoolItemData value;
		if (data == null || (Object)(object)_itemPrefab == (Object)null || !data.HasData(DataEntryKey.PowerEnabled))
		{
			ResetPowerColor();
		}
		else if (data.TryGetDataEntry<BoolItemData>(DataEntryKey.PowerEnabled, out value))
		{
			if (value.Value)
			{
				UpdatePowerColor(data);
			}
			else
			{
				ResetPowerColor();
			}
		}
		else
		{
			ResetPowerColor();
		}
	}

	private void ResetPowerColor()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		powered = false;
		((Graphic)fill).color = defaultElementColor;
		((Graphic)outline).color = defaultElementColor;
	}

	private void UpdatePowerColor(ItemInstanceData data)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		powered = true;
		float num = (Mathf.Sin(Time.time * 6f) + 1f) * 0.5f;
		if (data.TryGetDataEntry<ColorItemData>(DataEntryKey.Color, out var value))
		{
			Color value2 = value.Value;
			Color val = Color.Lerp(value.Value, Color.white, 0.5f);
			((Graphic)outline).color = Color.Lerp(value2, val, Mathf.Sin(num));
			((Graphic)fill).color = Color.Lerp(value2, val, Mathf.Sin(num));
		}
	}

	public void UpdateNameText()
	{
		string text;
		if (!((Object)(object)_itemPrefab != (Object)null) && (!isBackpack || !_hasBackpack))
		{
			text = "";
		}
		else
		{
			text = ((!((Object)(object)_itemPrefab != (Object)null)) ? "Backpack" : _itemPrefab.GetItemName(_itemData));
		}
		if (((TMP_Text)nameText).text != text)
		{
			SetSelected();
		}
		((TMP_Text)nameText).text = text;
	}

	public void SetSelected()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		Optionable<byte> currentSelectedSlot = Character.observedCharacter.refs.items.currentSelectedSlot;
		bool flag = currentSelectedSlot.IsSome && currentSelectedSlot.Value == ((Component)this).transform.GetSiblingIndex();
		if (isTemporarySlot)
		{
			flag = true;
		}
		if (isBackpack)
		{
			flag = currentSelectedSlot.Value == 3;
		}
		if ((Object)(object)_itemPrefab != (Object)null || (isBackpack && (_hasBackpack || Object.op_Implicit((Object)(object)Character.observedCharacter.data.carriedPlayer))) || isTemporarySlot)
		{
			if (flag)
			{
				TweenExtensions.Kill((Tween)(object)mySequence, false);
				ShortcutExtensions.DOKill((Component)(object)rectTransform, false);
				TweenSettingsExtensions.SetEase<TweenerCore<Vector2, Vector2, VectorOptions>>(DOTweenModuleUI.DOSizeDelta(rectTransform, startingSizeDelta * 1.2f, 0.5f, false), (Ease)24);
				((Behaviour)fill).enabled = true;
				((Component)fill).transform.localScale = Vector3.zero;
				ShortcutExtensions.DOKill((Component)(object)((Component)fill).transform, false);
				TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOScale(((Component)fill).transform, 1f, 0.25f), (Ease)9);
				((Behaviour)nameText).enabled = true;
			}
			else
			{
				TweenExtensions.Kill((Tween)(object)mySequence, false);
				ShortcutExtensions.DOKill((Component)(object)rectTransform, false);
				TweenSettingsExtensions.SetEase<TweenerCore<Vector2, Vector2, VectorOptions>>(DOTweenModuleUI.DOSizeDelta(rectTransform, startingSizeDelta, 0.2f, false), (Ease)9);
				((Behaviour)fill).enabled = powered;
				((Behaviour)nameText).enabled = false;
			}
		}
		else if (flag)
		{
			ShortcutExtensions.DOKill((Component)(object)rectTransform, false);
			TweenExtensions.Kill((Tween)(object)mySequence, false);
			mySequence = DOTween.Sequence();
			TweenSettingsExtensions.Append(mySequence, (Tween)(object)TweenSettingsExtensions.SetEase<TweenerCore<Vector2, Vector2, VectorOptions>>(DOTweenModuleUI.DOSizeDelta(rectTransform, startingSizeDelta * 1.2f, 0.075f, false), (Ease)9));
			TweenSettingsExtensions.Append(mySequence, (Tween)(object)TweenSettingsExtensions.SetEase<TweenerCore<Vector2, Vector2, VectorOptions>>(DOTweenModuleUI.DOSizeDelta(rectTransform, startingSizeDelta, 0.125f, false), (Ease)2));
		}
		else
		{
			TweenExtensions.Kill((Tween)(object)mySequence, false);
			ShortcutExtensions.DOKill((Component)(object)rectTransform, false);
			rectTransform.sizeDelta = startingSizeDelta;
		}
	}

	private void OnDisable()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		TweenExtensions.Kill((Tween)(object)mySequence, false);
		ShortcutExtensions.DOKill((Component)(object)rectTransform, false);
		rectTransform.sizeDelta = startingSizeDelta;
		((Behaviour)fill).enabled = false;
		((Behaviour)nameText).enabled = false;
		((TMP_Text)nameText).text = "";
	}
}
