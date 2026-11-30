using UnityEngine;

public class setright : MonoBehaviour
{
	public Vector3 right;

	public Vector3 up;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void go()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).transform.right = right;
		((Component)this).transform.up = up;
	}
}
