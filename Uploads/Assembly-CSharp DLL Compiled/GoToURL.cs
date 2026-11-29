using UnityEngine;

public class GoToURL : MonoBehaviour
{
	public string URL;

	public void Click()
	{
		Application.OpenURL(URL);
	}
}
