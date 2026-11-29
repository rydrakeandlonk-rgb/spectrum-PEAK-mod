using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Peak.Development;
using Peak.Network;
using Zorro.Core.CLI.ParsableTypes;
using Zorro.Core.Serizalization;
using Zorro.Core.SmallShadows;
using Zorro.UI.Modal;

namespace Zorro.Core.CLI;

public class ConsoleCommands
{
	public static List<ConsoleCommand> ConsoleCommandMethods = new List<ConsoleCommand>
	{
		new ConsoleCommand(new Action(AchievementManager.ClearAchievements).Method),
		new ConsoleCommand(new Action<int>(AchievementManager.GiveAscentLevel).Method),
		new ConsoleCommand(new Action<ACHIEVEMENTTYPE>(AchievementManager.Grant).Method),
		new ConsoleCommand(new Action(AchievementManager.PrintBookWormBadgeStatus).Method),
		new ConsoleCommand(new Action(AchievementManager.UnlockAll).Method),
		new ConsoleCommand(new Action(AchievementManager.UnlockAllExceptFinal).Method),
		new ConsoleCommand(new Action(Ascents.LockAll).Method),
		new ConsoleCommand(new Action(Ascents.UnlockAll).Method),
		new ConsoleCommand(new Action(Ascents.UnlockOne).Method),
		new ConsoleCommand(new Action(Backpack.PrintBackpacks).Method),
		new ConsoleCommand(new Action(Character.Die).Method),
		new ConsoleCommand(new Action(Character.GainFullStamina).Method),
		new ConsoleCommand(new Action(Character.InfiniteStamina).Method),
		new ConsoleCommand(new Action(Character.LockStatuses).Method),
		new ConsoleCommand(new Action(Character.PassOut).Method),
		new ConsoleCommand(new Action(Character.RagdollExorcism).Method),
		new ConsoleCommand(new Action(Character.Revive).Method),
		new ConsoleCommand(new Action(Character.TestWarp).Method),
		new ConsoleCommand(new Action(Character.TestWin).Method),
		new ConsoleCommand(new Action(Character.WarpToSpawn).Method),
		new ConsoleCommand(new Action(Character.Zombify).Method),
		new ConsoleCommand(new Action(CharacterAfflictions.AddCold).Method),
		new ConsoleCommand(new Action(CharacterAfflictions.AddCurse).Method),
		new ConsoleCommand(new Action(CharacterAfflictions.AddDrowsy).Method),
		new ConsoleCommand(new Action(CharacterAfflictions.AddHot).Method),
		new ConsoleCommand(new Action(CharacterAfflictions.AddHunger).Method),
		new ConsoleCommand(new Action(CharacterAfflictions.AddInjury).Method),
		new ConsoleCommand(new Action(CharacterAfflictions.AddPetrify).Method),
		new ConsoleCommand(new Action(CharacterAfflictions.AddPoison).Method),
		new ConsoleCommand(new Action(CharacterAfflictions.AddSpores).Method),
		new ConsoleCommand(new Action(CharacterAfflictions.AddTinyHunger).Method),
		new ConsoleCommand(new Action(CharacterAfflictions.ClearAll).Method),
		new ConsoleCommand(new Action(CharacterAfflictions.ClearCold).Method),
		new ConsoleCommand(new Action(CharacterAfflictions.ClearCurse).Method),
		new ConsoleCommand(new Action(CharacterAfflictions.ClearDrowsy).Method),
		new ConsoleCommand(new Action(CharacterAfflictions.ClearHot).Method),
		new ConsoleCommand(new Action(CharacterAfflictions.ClearHunger).Method),
		new ConsoleCommand(new Action(CharacterAfflictions.ClearInjury).Method),
		new ConsoleCommand(new Action(CharacterAfflictions.ClearPoison).Method),
		new ConsoleCommand(new Action(CharacterAfflictions.Die).Method),
		new ConsoleCommand(new Action(CharacterAfflictions.GetArrowed).Method),
		new ConsoleCommand(new Action(CharacterAfflictions.GetThorned).Method),
		new ConsoleCommand(new Action(CharacterAfflictions.GetUnThorned).Method),
		new ConsoleCommand(new Action(CharacterAfflictions.Hungry).Method),
		new ConsoleCommand(new Action(CharacterAfflictions.PetrifyClear).Method),
		new ConsoleCommand(new Action(CharacterAfflictions.PetrifyFully).Method),
		new ConsoleCommand(new Action(CharacterAfflictions.PetrifyMore).Method),
		new ConsoleCommand(new Action(CharacterAfflictions.Starve).Method),
		new ConsoleCommand(new Action(CharacterAfflictions.TestExactStatus).Method),
		new ConsoleCommand(new Action(CharacterCustomization.Randomize).Method),
		new ConsoleCommand(new Action<bool>(CharacterRagdoll.SetKinematic).Method),
		new ConsoleCommand(new Action<float>(CharacterStats.DebugTickRate).Method),
		new ConsoleCommand(new Action(CharacterSyncer.SnapToRemoteValues).Method),
		new ConsoleCommand(new Action<float>(DayNightManager.SetTimeOfDay).Method),
		new ConsoleCommand(new Action<Item>(ItemDatabase.Add).Method),
		new ConsoleCommand(new Action(LevelGeneration.Run).Method),
		new ConsoleCommand(new Action(MapDebugUI.IncrementLevel).Method),
		new ConsoleCommand(new Action<int>(MapDebugUI.SetMapNumber).Method),
		new ConsoleCommand(new Action(MapDebugUI.StartAmuletCheck).Method),
		new ConsoleCommand(new Action(MapDebugUI.ToggleDebugText).Method),
		new ConsoleCommand(new Action(MapHandler.ForceSpawnGhostBall).Method),
		new ConsoleCommand(new Action<Segment>(MapHandler.JumpToSegment).Method),
		new ConsoleCommand(new Action(MapHandler.PrintCampfireStatuses).Method),
		new ConsoleCommand(new Action(MapHandler.TryFixKilnCampfire).Method),
		new ConsoleCommand(new Action(PassportManager.TestAllCosmetics).Method),
		new ConsoleCommand(new Action(StuffFinder.Clear).Method),
		new ConsoleCommand(new Action<string>(StuffFinder.Filter).Method),
		new ConsoleCommand(new Action<StuffFinder.StuffType>(StuffFinder.Find).Method),
		new ConsoleCommand(new Action(StuffFinder.ResetFilter).Method),
		new ConsoleCommand(new Action<int>(NetworkingUtilities.SetMaxPlayers).Method),
		new ConsoleCommand(new Action<Player>(Player.PrintInventory).Method),
		new ConsoleCommand(new Action<RunSettings.SETTINGTYPE, bool>(RunSettings.Increment).Method),
		new ConsoleCommand(new Action<RunSettings.SETTINGTYPE>(RunSettings.PrintValue).Method),
		new ConsoleCommand(new Action(RunSettings.ResetAll).Method),
		new ConsoleCommand(new Action(RunSettings.Test).Method),
		new ConsoleCommand(new Action<int>(ApplicationCLI.SetTargetFramerate).Method),
		new ConsoleCommand(new Action(ConsoleSettings.Clear).Method),
		new ConsoleCommand(new Action(ConsoleSettings.ClearMuted).Method),
		new ConsoleCommand(new Action(ConsoleSettings.Pause).Method),
		new ConsoleCommand(new Action<float>(ConsoleSettings.SetDPI).Method),
		new ConsoleCommand(new Action(ConsoleSettings.Unpause).Method),
		new ConsoleCommand(new Func<ScriptPath, Task>(Script.Execute).Method),
		new ConsoleCommand(new Action(IBinarySerializable.EnableLog).Method),
		new ConsoleCommand(new Action(SmallShadowHandler.DebugDisable).Method),
		new ConsoleCommand(new Action(SmallShadowHandler.DebugEnable).Method),
		new ConsoleCommand(new Action(Modal.TestModal).Method)
	};

	public static Dictionary<Type, CLITypeParser> TypeParsers = new Dictionary<Type, CLITypeParser>
	{
		{
			typeof(ACHIEVEMENTTYPE),
			(CLITypeParser)(object)new AchievementCLIParser()
		},
		{
			typeof(Item),
			(CLITypeParser)(object)new ItemCLIParser()
		},
		{
			typeof(RunSettings.SETTINGTYPE),
			(CLITypeParser)(object)new RunSettingCLIParser()
		},
		{
			typeof(bool),
			(CLITypeParser)new BoolCLIParser()
		},
		{
			typeof(byte),
			(CLITypeParser)new ByteCLIParser()
		},
		{
			typeof(float),
			(CLITypeParser)new FloatCLIParser()
		},
		{
			typeof(int),
			(CLITypeParser)new IntCLIParser()
		},
		{
			typeof(ScriptPath),
			(CLITypeParser)new ScriptPathCLIParser()
		},
		{
			typeof(ushort),
			(CLITypeParser)new UShortCLIParser()
		}
	};

	static ConsoleCommands()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_051f: Unknown result type (might be due to invalid IL or missing references)
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0557: Unknown result type (might be due to invalid IL or missing references)
		//IL_0573: Unknown result type (might be due to invalid IL or missing references)
		//IL_058f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_061b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0637: Unknown result type (might be due to invalid IL or missing references)
		//IL_0653: Unknown result type (might be due to invalid IL or missing references)
		//IL_066f: Unknown result type (might be due to invalid IL or missing references)
		//IL_068b: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06df: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0717: Unknown result type (might be due to invalid IL or missing references)
		//IL_0733: Unknown result type (might be due to invalid IL or missing references)
		//IL_074f: Unknown result type (might be due to invalid IL or missing references)
		//IL_076b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0787: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_07db: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0813: Unknown result type (might be due to invalid IL or missing references)
		//IL_082f: Unknown result type (might be due to invalid IL or missing references)
		//IL_084b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0867: Unknown result type (might be due to invalid IL or missing references)
		//IL_0883: Unknown result type (might be due to invalid IL or missing references)
		//IL_089f: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_090f: Unknown result type (might be due to invalid IL or missing references)
		//IL_092b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0947: Unknown result type (might be due to invalid IL or missing references)
		//IL_0963: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cb: Expected Obj, but got Unknown
		//IL_09d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e0: Expected Obj, but got Unknown
		//IL_09eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f5: Expected Obj, but got Unknown
		//IL_0a00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0a: Expected Obj, but got Unknown
		//IL_0a15: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1f: Expected Obj, but got Unknown
		//IL_0a2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a34: Expected Obj, but got Unknown
	}
}
