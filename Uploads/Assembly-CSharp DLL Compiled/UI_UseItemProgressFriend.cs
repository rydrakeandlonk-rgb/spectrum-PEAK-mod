using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

public class UI_UseItemProgressFriend : MonoBehaviour
{
	public RectTransform rect;

	public Image fill;

	public RawImage icon;

	public int giverID;

	private float _maxTime;

	private float _currentTime;

	private bool _dead;

	public void Init(FeedData feedData)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		giverID = feedData.giverID;
		_maxTime = feedData.totalItemTime;
		if (ItemDatabase.TryGetItem(feedData.itemID, out var item))
		{
			icon.texture = (Texture)(object)item.UIData.GetIcon();
		}
		Vector2 sizeDelta = rect.sizeDelta;
		rect.sizeDelta = Vector2.zero;
		TweenSettingsExtensions.SetEase<TweenerCore<Vector2, Vector2, VectorOptions>>(DOTweenModuleUI.DOSizeDelta(rect, sizeDelta, 0.5f, false), (Ease)27);
	}

	private void Update()
	{
		if (!_dead)
		{
			_currentTime += Time.deltaTime;
			fill.fillAmount = _currentTime / _maxTime;
		}
	}

	public void Kill()
	{
		_dead = true;
		Object.Destroy((Object)(object)((Component)this).gameObject);
	}
}
