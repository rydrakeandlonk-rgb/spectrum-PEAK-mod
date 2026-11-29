using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Peak;
using UnityEngine;
using Zorro.Core.CLI;

public class LevelGeneration : MonoBehaviour
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGenerate_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AwaitableAsyncMethodBuilder _003C_003Et__builder;

		public LevelGeneration _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LevelGeneration levelGeneration = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00f3;
					}
					levelGeneration.Clear();
					Physics.SyncTransforms();
					Random.InitState(levelGeneration.seed);
					if (!levelGeneration.updateLightmap)
					{
						goto IL_0096;
					}
					val = LightVolume.Instance().Bake(true).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitOnCompleted<Awaiter, _003CGenerate_003Ed__7>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				goto IL_0096;
				IL_00f3:
				val.GetResult();
				FakeItemManager.Instance.RefreshList();
				((Component)levelGeneration).GetComponent<MapHandler>().DetectBiomes();
				goto end_IL_000e;
				IL_0096:
				val = ((Component)levelGeneration).GetComponent<PropGrouper>().RunAll(levelGeneration.updateLightmap, runSynchronously: false).GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitOnCompleted<Awaiter, _003CGenerate_003Ed__7>(ref val, ref this);
					return;
				}
				goto IL_00f3;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	public int seed;

	public bool updateLightmap = true;

	private ForgottenAwaitable _runner;

	private bool Running => _runner.IsRunning;

	[ConsoleCommand]
	public static void Run()
	{
		Object.FindAnyObjectByType<LevelGeneration>().RunAsync();
	}

	public void RunAsync()
	{
		_runner.Wrap(Generate(), OnCompleted);
		static void OnCompleted(bool _)
		{
		}
	}

	[AsyncStateMachine(typeof(_003CGenerate_003Ed__7))]
	public Awaitable Generate()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		_003CGenerate_003Ed__7 obj = default;
		obj._003C_003Et__builder = AwaitableAsyncMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGenerate_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RandomizeBiomeVariants()
	{
		for (int i = 0; i < ((Component)this).transform.childCount; i++)
		{
			BiomeVariant[] componentsInChildren = ((Component)((Component)this).transform.GetChild(i)).GetComponentsInChildren<BiomeVariant>(true);
			BiomeVariant[] array = componentsInChildren;
			for (int j = 0; j < array.Length; j++)
			{
				((Component)array[j]).gameObject.SetActive(false);
			}
			if (componentsInChildren.Length != 0)
			{
				((Component)componentsInChildren[Random.Range(0, componentsInChildren.Length)]).gameObject.SetActive(true);
			}
		}
	}

	private void Clear()
	{
		Object.FindFirstObjectByType<LightVolume>().SetSize();
		((Component)this).GetComponent<PropGrouper>().ClearAll();
	}
}
