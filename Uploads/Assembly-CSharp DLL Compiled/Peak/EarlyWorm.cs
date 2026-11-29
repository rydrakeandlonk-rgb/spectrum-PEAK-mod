using UnityEngine;

namespace Peak;

public class EarlyWorm : MonoBehaviour
{
	public Item item;

	public Animator anim;

	public Rotate rotate;

	public GameObject collHand;

	public GameObject collGround;

	public BackpackStabilizer stabilizer;

	public SFX_PlayOneShot sfx;

	private void Start()
	{
		DaEarlyWorm();
	}

	private void OnEnable()
	{
		DaEarlyWorm();
	}

	private void DaEarlyWorm()
	{
		bool flag = item.itemState == ItemState.Ground;
		bool flag2 = item.itemState == ItemState.InBackpack;
		if (Object.op_Implicit((Object)(object)item.cooking))
		{
			((Behaviour)rotate).enabled = flag && item.cooking.timesCookedLocal == 0;
			anim.SetBool("Cooked", item.cooking.timesCookedLocal > 0);
		}
		anim.SetBool("OnGround", flag);
		collHand.SetActive(!flag && !flag2);
		collGround.SetActive(flag && !flag2);
		((Behaviour)stabilizer).enabled = !flag2;
		sfx.playOnEnable = !flag2;
	}

	public void Cook()
	{
		anim.SetBool("Cooked", true);
		((Behaviour)rotate).enabled = false;
	}
}
