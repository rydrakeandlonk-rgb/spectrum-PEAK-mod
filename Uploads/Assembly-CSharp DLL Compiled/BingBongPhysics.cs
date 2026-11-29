using Photon.Pun;
using UnityEngine;

[DefaultExecutionOrder(1000001)]
public class BingBongPhysics : MonoBehaviour
{
	public enum PhysicsType
	{
		Blow,
		Suck,
		ForcePush,
		ForcePush_Gentle,
		ForceGrab
	}

	public PhysicsType physicsType;

	private PhotonView view;

	private BingBongPowers bingBongPowers;

	private string descr = "Blow: [R]\n\nSuck: [T]\n\nForce Grab: [F]\n\nForce Push: [C]\n\nForce Push Gentle: [V]";

	private float counter;

	public GameObject effect_Blow;

	public GameObject effect_Suck;

	public GameObject effect_Push;

	public GameObject effect_Push_Gentle;

	public GameObject effect_Grab;

	private void OnEnable()
	{
		bingBongPowers = ((Component)this).GetComponent<BingBongPowers>();
		bingBongPowers.SetTexts("PHYSICS", descr);
	}

	private void Start()
	{
		view = ((Component)this).GetComponent<PhotonView>();
	}

	private void Update()
	{
		CheckInuput();
		float cD = GetCD();
		bool auto = GetAuto();
		counter += Time.unscaledDeltaTime;
		if (!(counter < cD) && (!auto || Input.GetKey((KeyCode)323)) && (auto || Input.GetKeyDown((KeyCode)323)))
		{
			DoEffect();
			counter = 0f;
		}
	}

	private void DoEffect()
	{
	}

	private GameObject GetEffect()
	{
		if (physicsType == PhysicsType.Blow)
		{
			return effect_Blow;
		}
		if (physicsType == PhysicsType.Suck)
		{
			return effect_Suck;
		}
		if (physicsType == PhysicsType.ForcePush)
		{
			return effect_Push;
		}
		if (physicsType == PhysicsType.ForcePush_Gentle)
		{
			return effect_Push_Gentle;
		}
		if (physicsType == PhysicsType.ForceGrab)
		{
			return effect_Grab;
		}
		return null;
	}

	private bool GetAuto()
	{
		if (physicsType == PhysicsType.Blow)
		{
			return true;
		}
		if (physicsType == PhysicsType.Suck)
		{
			return true;
		}
		if (physicsType == PhysicsType.ForcePush)
		{
			return false;
		}
		if (physicsType == PhysicsType.ForcePush_Gentle)
		{
			return false;
		}
		_ = physicsType;
		_ = 4;
		return true;
	}

	private float GetCD()
	{
		if (physicsType == PhysicsType.Blow)
		{
			return 0.25f;
		}
		if (physicsType == PhysicsType.Suck)
		{
			return 0.25f;
		}
		if (physicsType == PhysicsType.ForcePush)
		{
			return 0f;
		}
		if (physicsType == PhysicsType.ForcePush_Gentle)
		{
			return 0f;
		}
		_ = physicsType;
		_ = 4;
		return 0.25f;
	}

	private void CheckInuput()
	{
		if (Input.GetKeyDown((KeyCode)114))
		{
			SetState(PhysicsType.Blow);
		}
		if (Input.GetKeyDown((KeyCode)116))
		{
			SetState(PhysicsType.Suck);
		}
		if (Input.GetKeyDown((KeyCode)102))
		{
			SetState(PhysicsType.ForceGrab);
		}
		if (Input.GetKeyDown((KeyCode)99))
		{
			SetState(PhysicsType.ForcePush);
		}
		if (Input.GetKeyDown((KeyCode)118))
		{
			SetState(PhysicsType.ForcePush_Gentle);
		}
	}

	private void SetState(PhysicsType setType)
	{
		physicsType = setType;
		bingBongPowers.SetTip(setType.ToString(), 0);
	}
}
