using UnityEngine;

public class IsLookedAt : MonoBehaviour
{
	public AnimatedMouth mouth;

	public CharacterInteractible characterInteractible;

	public float visibleDistance = 8f;

	public float visibleAngle = 45f;

	public float angleDistRatio = 45f;

	public Transform playerNamePos;

	private int index;

	public static float VisibilityDistance { get; private set; }

	private void Start()
	{
		if ((Object)(object)characterInteractible.character == (Object)(object)Character.localCharacter)
		{
			((Component)this).gameObject.SetActive(false);
			return;
		}
		GUIManager.instance.playerNames.Init(characterInteractible, (int result) =>
		{
			index = result;
		});
		VisibilityDistance = visibleDistance;
	}

	private void Update()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		bool visible = false;
		if (mouth.character.data.isBlind || mouth.character.refs.afflictions.isStruggling)
		{
			GUIManager.instance.playerNames.UpdateName(index, playerNamePos.position, visible, mouth.amplitudeIndex);
			return;
		}
		float num = Vector3.Distance(((Component)MainCamera.instance).transform.position, ((Component)this).transform.position);
		float num2 = Vector3.Angle(((Component)MainCamera.instance).transform.forward, ((Component)this).transform.position - ((Component)MainCamera.instance).transform.position);
		if (num < visibleDistance && num2 < visibleAngle + (visibleDistance - num) / visibleDistance * angleDistRatio)
		{
			visible = true;
		}
		GUIManager.instance.playerNames.UpdateName(index, playerNamePos.position, visible, mouth.amplitudeIndex);
	}

	private void OnDisable()
	{
		GUIManager.instance.playerNames.DisableName(index);
	}
}
