using System;
using System.Collections;
using UnityEngine;

public abstract class LevelGenStep : MonoBehaviour, ILevelGenStep, IMayHaveDeferredStep
{
	public virtual DeferredStepTiming DeferredTiming => DeferredStepTiming.None;

	public virtual IDeferredStep ConstructDeferred(IMayHaveDeferredStep _)
	{
		return null;
	}

	public virtual void DeferredGo()
	{
		throw new NotImplementedException();
	}

	public abstract IEnumerator Execute();

	public abstract void ExecuteImmediately();

	public abstract void Clear();
}
