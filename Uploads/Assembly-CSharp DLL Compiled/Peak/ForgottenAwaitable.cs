using System;
using UnityEngine;

namespace Peak;

public struct ForgottenAwaitable
{
	private Awaitable _awaitable;

	private Action<bool> _continuation;

	public bool ThrewException { get; private set; }

	public bool IsRunning
	{
		get
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			if (_awaitable == null)
			{
				return false;
			}
			try
			{
				Awaiter awaiter = _awaitable.GetAwaiter();
				return !awaiter.IsCompleted;
			}
			catch (InvalidOperationException)
			{
				_awaitable = null;
				return false;
			}
		}
	}

	public void Wrap(Awaitable awaitable, Action<bool> onResult = null)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_awaitable != null)
		{
			Debug.LogWarning((object)"Throwing away another awaitable before it finished! This could lead to unexpected results!");
		}
		Awaiter awaiter = awaitable.GetAwaiter();
		if (awaiter.IsCompleted)
		{
			Debug.Log((object)"Async method is already done. Nothing to do here.");
			_awaitable = null;
			onResult?.Invoke(obj: true);
			_continuation = null;
		}
		else
		{
			_awaitable = awaitable;
			awaiter = _awaitable.GetAwaiter();
			awaiter.OnCompleted((Action)OnCompleted);
			_continuation = onResult;
		}
	}

	private void OnCompleted()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Awaiter awaiter = _awaitable.GetAwaiter();
			_awaitable = null;
			awaiter.GetResult();
			_continuation?.Invoke(obj: true);
			ThrewException = false;
		}
		catch (Exception ex)
		{
			ThrewException = true;
			_continuation?.Invoke(obj: false);
			Debug.LogException(ex);
		}
		_continuation = null;
	}
}
