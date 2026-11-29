using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Zorro.ControllerSupport;
using Zorro.Core;

namespace Peak.UI;

public class ConfirmPage : RetrievableResourceSingleton<ConfirmPage>, INavigationContainer
{
	private static ConfirmPage _instance;

	[SerializeField]
	private LocalizedText prompt;

	[SerializeField]
	private float debouncePeriodInSeconds = 0.2f;

	[SerializeField]
	private Button ok;

	[SerializeField]
	private Button cancel;

	[SerializeField]
	private bool okIsDefault;

	private Action _okClicked;

	private Action _cancelClicked;

	private float _timeLastOpened;

	private void Update()
	{
		INavigationContainer.PushActive((INavigationContainer)(object)this);
	}

	private void OnDestroy()
	{
		ClearTemporaryCallbacks();
		((UnityEventBase)ok.onClick).RemoveAllListeners();
		((UnityEventBase)cancel.onClick).RemoveAllListeners();
	}

	private void ClearTemporaryCallbacks()
	{
		_okClicked = null;
		_cancelClicked = null;
	}

	public static void Open(string localizedPromptKey, Action onOk, Action onCancel = null)
	{
		ConfirmPage instance = RetrievableResourceSingleton<ConfirmPage>.Instance;
		instance.prompt.SetTextLocalized(localizedPromptKey);
		instance._okClicked = onOk;
		instance._cancelClicked = onCancel;
		instance._timeLastOpened = Time.realtimeSinceStartup;
		((Component)instance).gameObject.SetActive(true);
	}

	protected override void OnCreated()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		((UnityEvent)ok.onClick).AddListener((UnityAction)OnOk);
		((UnityEvent)cancel.onClick).AddListener((UnityAction)OnCancel);
	}

	public int GetContainerPriority()
	{
		return 99;
	}

	public GameObject GetDefaultSelection()
	{
		if (!okIsDefault)
		{
			return ((Component)cancel).gameObject;
		}
		return ((Component)ok).gameObject;
	}

	public bool IsValidSelection(GameObject selection)
	{
		if (((Component)ok).gameObject != selection)
		{
			return ((Component)cancel).gameObject == selection;
		}
		return true;
	}

	private void Close()
	{
		((Component)this).gameObject.SetActive(false);
		ClearTemporaryCallbacks();
	}

	private void OnOk()
	{
		if (!(Time.realtimeSinceStartup - _timeLastOpened < debouncePeriodInSeconds))
		{
			_okClicked?.Invoke();
			Close();
		}
	}

	private void OnCancel()
	{
		if (!(Time.realtimeSinceStartup - _timeLastOpened < debouncePeriodInSeconds))
		{
			_cancelClicked?.Invoke();
			Close();
		}
	}
}
