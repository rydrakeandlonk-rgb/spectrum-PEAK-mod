using UnityEngine;

public class SegTest : MonoBehaviour
{
	[Range(0f, 1f)]
	public float val;

	private ConfigurableJoint joint2;

	private void Start()
	{
		ConfigurableJoint component = ((Component)((Component)this).transform.GetChild(0)).GetComponent<ConfigurableJoint>();
		joint2 = ((Component)((Component)this).transform.GetChild(1)).GetComponent<ConfigurableJoint>();
		((Joint)joint2).connectedBody = ((Component)component).GetComponent<Rigidbody>();
	}

	private void Update()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		((Joint)joint2).connectedAnchor = new Vector3(0f, Mathf.Lerp(0.5f, -0.5f, val), 0f);
	}
}
