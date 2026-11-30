using UnityEngine;

public class PassportTab : MonoBehaviour
{
	public PassportManager manager;

	public Customization.Type type;

	public Animator anim;

	private bool opened;

	public void SetTab()
	{
		if (!opened)
		{
			manager.OpenTab(type);
		}
	}

	public void Open()
	{
		anim.SetBool("Open", true);
		opened = true;
	}

	public void Close()
	{
		anim.SetBool("Open", false);
		opened = false;
	}
}
