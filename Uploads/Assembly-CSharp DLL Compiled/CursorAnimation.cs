using UnityEngine;

public class CursorAnimation : MonoBehaviour
{
	public Texture2D cursorOpen;

	public Texture2D curserClosed;

	private Vector2 cursorHotspot = new Vector2(32f, 32f);

	private void Start()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Cursor.SetCursor(cursorOpen, cursorHotspot, (CursorMode)0);
	}

	private void Update()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (Input.GetMouseButtonDown(0))
		{
			Cursor.SetCursor(curserClosed, cursorHotspot, (CursorMode)0);
		}
		else if (Input.GetMouseButtonUp(0))
		{
			Cursor.SetCursor(cursorOpen, cursorHotspot, (CursorMode)0);
		}
	}

	public CursorAnimation()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
	}
}
