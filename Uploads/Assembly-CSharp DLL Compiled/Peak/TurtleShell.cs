using UnityEngine;

namespace Peak;

public class TurtleShell : MonoBehaviour
{
	private Character attachedCharacter;

	public void Initialize(Character character)
	{
		attachedCharacter = character;
		Object.Destroy((Object)(object)((Component)this).gameObject, 2f);
	}

	private void Update()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)attachedCharacter != (Object)null)
		{
			((Component)this).transform.position = attachedCharacter.Center;
		}
	}
}
