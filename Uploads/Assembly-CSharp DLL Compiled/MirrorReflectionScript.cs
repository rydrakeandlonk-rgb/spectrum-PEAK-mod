using UnityEngine;

public class MirrorReflectionScript : MonoBehaviour
{
	private MirrorCameraScript childScript;

	private void Start()
	{
		childScript = ((Component)((Component)this).gameObject.transform.parent).gameObject.GetComponentInChildren<MirrorCameraScript>();
		if ((Object)(object)childScript == (Object)null)
		{
			Debug.LogError((object)"Child script (MirrorCameraScript) should be in sibling object");
		}
	}

	private void OnWillRenderObject()
	{
		childScript.RenderMirror();
	}
}
