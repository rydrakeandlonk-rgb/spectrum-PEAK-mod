using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.ProceduralImage;

public class UI_Stamina : MonoBehaviour
{
	public ProceduralImage fill;

	private void Update()
	{
		((Image)fill).fillAmount = Character.localCharacter.data.currentStamina;
	}
}
