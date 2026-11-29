using Photon.Pun;
using UnityEngine;

public class BingBongStatus : MonoBehaviour
{
	private BingBongPowers bingBongPowers;

	private string descr = "Add status: [LMB]\n\nRemove status: [RMB]\n\nSelect all status: [F]\n\nPrev status: [V]\n\nNext status: [C]\n\n";

	private PhotonView view;

	private bool allStatusSelected;

	private CharacterAfflictions.STATUSTYPE currentStatusTarget;

	private void OnEnable()
	{
		bingBongPowers = ((Component)this).GetComponent<BingBongPowers>();
		bingBongPowers.SetTexts("STATUS", descr);
	}

	private void Start()
	{
		view = ((Component)this).GetComponent<PhotonView>();
	}

	private void Update()
	{
	}

	private Character GetTarget()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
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
