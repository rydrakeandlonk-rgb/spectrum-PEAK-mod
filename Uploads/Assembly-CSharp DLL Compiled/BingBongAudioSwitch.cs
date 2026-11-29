using UnityEngine;

public class BingBongAudioSwitch : MonoBehaviour
{
	public GameObject refObject;

	public SFX_PlayOneShot[] clipOriginal;

	public SFX_PlayOneShot[] clipReplace;

	public GameObject[] enableLoop;

	public GameObject[] disableLoop;

	public void Init()
	{
		if (refObject.activeSelf)
		{
			for (int i = 0; i < enableLoop.Length; i++)
			{
				enableLoop[i].SetActive(true);
			}
			for (int j = 0; j < disableLoop.Length; j++)
			{
				disableLoop[j].SetActive(false);
			}
			for (int k = 0; k < clipOriginal.Length; k++)
			{
				((Behaviour)clipOriginal[k]).enabled = false;
			}
			for (int l = 0; l < clipReplace.Length; l++)
			{
				((Behaviour)clipReplace[l]).enabled = true;
			}
		}
		if (!refObject.activeSelf)
		{
			for (int m = 0; m < enableLoop.Length; m++)
			{
				enableLoop[m].SetActive(false);
			}
			for (int n = 0; n < disableLoop.Length; n++)
			{
				disableLoop[n].SetActive(true);
			}
			for (int num = 0; num < clipOriginal.Length; num++)
			{
				((Behaviour)clipOriginal[num]).enabled = true;
			}
			for (int num2 = 0; num2 < clipReplace.Length; num2++)
			{
				((Behaviour)clipReplace[num2]).enabled = false;
			}
		}
	}
}
