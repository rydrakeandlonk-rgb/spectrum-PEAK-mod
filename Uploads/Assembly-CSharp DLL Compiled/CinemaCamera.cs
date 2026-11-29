using UnityEngine;

public class CinemaCamera : MonoBehaviour
{
	public bool on;

	public Transform cam;

	private GameObject rootObj;

	private Fog fog;

	private GUIManager gM;

	private Camera oldCam;

	private Vector3 vel;

	private Vector3 rot;

	private bool t;

	public Transform ambience;

	private void Start()
	{
		fog = Object.FindFirstObjectByType<Fog>();
		gM = Object.FindAnyObjectByType<GUIManager>();
		oldCam = Camera.main;
		rootObj = ((Component)((Component)this).transform.root).gameObject;
	}

	private void Update()
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		if (t)
		{
			rootObj.SetActive(false);
		}
		if ((Application.isEditor || Debug.isDebugBuild) && Input.GetKey((KeyCode)99) && Input.GetKeyDown((KeyCode)109))
		{
			on = true;
		}
		if (on)
		{
			ambience.parent = ((Component)this).transform;
			if (Object.op_Implicit((Object)(object)fog))
			{
				((Component)fog).gameObject.SetActive(false);
			}
			if (Object.op_Implicit((Object)(object)oldCam))
			{
				((Component)oldCam).gameObject.SetActive(false);
			}
			((Component)this).transform.parent = null;
			cam.parent = null;
			((Component)cam).gameObject.SetActive(true);
			vel = Vector3.Lerp(vel, Vector3.zero, 1f * Time.deltaTime);
			rot = Vector3.Lerp(rot, Vector3.zero, 2.5f * Time.deltaTime);
			float num = 0.05f;
			rot.y += Input.GetAxis("Mouse X") * num * 0.05f;
			rot.x += Input.GetAxis("Mouse Y") * num * 0.05f;
			if (Input.GetKey((KeyCode)100))
			{
				vel.x += num * Time.deltaTime;
			}
			if (Input.GetKey((KeyCode)97))
			{
				vel.x -= num * Time.deltaTime;
			}
			if (Input.GetKey((KeyCode)119))
			{
				vel.z += num * Time.deltaTime;
			}
			if (Input.GetKey((KeyCode)115))
			{
				vel.z -= num * Time.deltaTime;
			}
			if (Input.GetKey((KeyCode)32))
			{
				vel.y += num * Time.deltaTime;
			}
			if (Input.GetKey((KeyCode)306))
			{
				vel.y -= num * Time.deltaTime;
			}
			if (Input.GetKey((KeyCode)301))
			{
				vel = Vector3.Lerp(vel, Vector3.zero, 5f * Time.deltaTime);
			}
			((Component)cam).transform.Rotate(Vector3.up * rot.y, (Space)0);
			((Component)cam).transform.Rotate(((Component)this).transform.right * (0f - rot.x));
			((Component)cam).transform.Translate(Vector3.right * vel.x, (Space)1);
			((Component)cam).transform.Translate(Vector3.forward * vel.z, (Space)1);
			((Component)cam).transform.Translate(Vector3.up * vel.y, (Space)0);
			t = true;
		}
	}
}
