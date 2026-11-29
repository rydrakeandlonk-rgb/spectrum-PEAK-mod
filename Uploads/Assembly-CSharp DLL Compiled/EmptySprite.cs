using UnityEngine;

public static class EmptySprite
{
	private static Sprite instance;

	public static Sprite Get()
	{
		if ((Object)(object)instance == (Object)null)
		{
			instance = Resources.Load<Sprite>("procedural_ui_image_default_sprite");
		}
		return instance;
	}

	public static bool IsEmptySprite(Sprite s)
	{
		if ((Object)(object)Get() == (Object)(object)s)
		{
			return true;
		}
		return false;
	}
}
