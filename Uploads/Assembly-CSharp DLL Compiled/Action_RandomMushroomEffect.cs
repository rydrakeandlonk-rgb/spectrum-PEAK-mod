using System.Collections;
using Peak.Afflictions;
using Photon.Pun;
using UnityEngine;

public class Action_RandomMushroomEffect : ItemAction
{
	public int mushroomTypeIndex;

	public const string RESOURCE_PATH_EXPLOSION = "VFX_SporeExploExploEdibleSpawn";

	public const string RESOURCE_PATH_EXPLOSION_NO_KNOCKBACK = "VFX_SporeExploExploEdibleSpawn_NoKnockback";

	public bool useDebugEffect;

	public int debugEffect;

	public float fartForce = 100f;

	public static int[] GoodEffects = new int[5] { 0, 1, 2, 3, 4 };

	public static int[] BadEffects = new int[5] { 5, 6, 7, 8, 9 };

	public override void RunAction()
	{
		int num = 0;
		if (!useDebugEffect)
		{
			if ((Object)(object)MushroomManager.instance == (Object)null)
			{
				return;
			}
			int num2 = mushroomTypeIndex % MushroomManager.instance.mushroomEffects.Length;
			num = MushroomManager.instance.mushroomEffects[num2];
			int num3 = MushroomManager.instance.mushroomStamAmt[num2];
			character.AddExtraStamina((float)num3 * 0.05f);
		}
		else
		{
			num = debugEffect;
		}
		((MonoBehaviour)character).StartCoroutine(RunRandomEffect(num));
	}

	private IEnumerator RunRandomEffect(int effect)
	{
		Character cachedCharacter = character;
		Debug.Log((object)("Triggered effect " + effect));
		switch (effect)
		{
		case 0:
		{
			yield return (object)new WaitForSeconds(3f);
			Affliction_InfiniteStamina affliction5 = new Affliction_InfiniteStamina(4f);
			cachedCharacter.refs.afflictions.AddAffliction(affliction5);
			break;
		}
		case 1:
		{
			yield return (object)new WaitForSeconds(3f);
			Affliction_FasterBoi affliction6 = new Affliction_FasterBoi
			{
				moveSpeedMod = 0.5f,
				climbSpeedMod = 1.5f,
				totalTime = 5f,
				climbDelay = 1f
			};
			cachedCharacter.refs.afflictions.AddAffliction(affliction6);
			break;
		}
		case 2:
		{
			yield return (object)new WaitForSeconds(3f);
			Affliction_LowGravity affliction3 = new Affliction_LowGravity(3, 15f);
			cachedCharacter.refs.afflictions.AddAffliction(affliction3);
			break;
		}
		case 3:
		{
			Affliction_Invincibility affliction2 = new Affliction_Invincibility
			{
				totalTime = 10f
			};
			cachedCharacter.refs.afflictions.AddAffliction(affliction2);
			break;
		}
		case 4:
			cachedCharacter.refs.afflictions.AdjustStatus(CharacterAfflictions.STATUSTYPE.Hunger, -0.15f);
			cachedCharacter.refs.afflictions.AdjustStatus(CharacterAfflictions.STATUSTYPE.Injury, -0.15f);
			cachedCharacter.refs.afflictions.AdjustStatus(CharacterAfflictions.STATUSTYPE.Poison, -0.15f);
			character.refs.afflictions.ClearPoisonAfflictions();
			break;
		case 5:
			yield return (object)new WaitForSeconds(3f);
			GameUtils.instance.SpawnResourceAtPositionNetworked("VFX_SporeExploExploEdibleSpawn", cachedCharacter.Center, (RpcTarget)1);
			GameUtils.instance.RPC_SpawnResourceAtPosition("VFX_SporeExploExploEdibleSpawn_NoKnockback", cachedCharacter.Center);
			cachedCharacter.AddForceToBodyPart(cachedCharacter.GetBodypartRig(BodypartType.Hip), Vector3.zero, Vector3.up * fartForce);
			break;
		case 6:
		{
			yield return (object)new WaitForSeconds(3f);
			Affliction_Blind affliction4 = new Affliction_Blind
			{
				totalTime = 60f
			};
			cachedCharacter.refs.afflictions.AddAffliction(affliction4);
			break;
		}
		case 7:
			yield return (object)new WaitForSeconds(3f);
			cachedCharacter.Fall(8f);
			break;
		case 8:
			cachedCharacter.refs.afflictions.AdjustStatus(CharacterAfflictions.STATUSTYPE.Spores, 0.25f);
			break;
		case 9:
		{
			yield return (object)new WaitForSeconds(3f);
			Affliction_Numb affliction = new Affliction_Numb
			{
				totalTime = 60f
			};
			cachedCharacter.refs.afflictions.AddAffliction(affliction);
			break;
		}
		}
	}
}
