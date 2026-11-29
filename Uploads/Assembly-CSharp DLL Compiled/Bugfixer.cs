using Photon.Pun;
using UnityEngine;

public class Bugfixer : MonoBehaviour
{
	public bool useLocalCharacter;

	private void Start()
	{
	}

	private void Update()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (Input.GetKey((KeyCode)304) && Input.GetKeyDown((KeyCode)46))
		{
			Character target = GetTarget();
			if ((Object)(object)target != (Object)null)
			{
				PhotonNetwork.Instantiate("BugfixOnYou", Vector3.zero, Quaternion.identity, (byte)0, (object[])null).GetComponent<Bugfix>().AttachBug(((MonoBehaviourPun)target).photonView.ViewID);
			}
		}
	}

	private Character GetTarget()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (useLocalCharacter)
		{
			return Character.localCharacter;
		}
		Character result = null;
		float num = float.MaxValue;
		foreach (Character allCharacter in Character.AllCharacters)
		{
			float num2 = Vector3.Angle(((Component)MainCamera.instance).transform.forward, allCharacter.Center - ((Component)MainCamera.instance).transform.position);
			if (num2 < num)
			{
				num = num2;
				result = allCharacter;
			}
		}
		return result;
	}
}
