using Photon.Pun;
using TMPro;
using UnityEngine;

[DefaultExecutionOrder(1000000)]
public class BingBongPowers : MonoBehaviour
{
	public TextMeshProUGUI titleText;

	public TextMeshProUGUI descriptionText;

	public Transform tooltipBar;

	private void Start()
	{
		SetGodCamStyle();
		((Behaviour)((Component)this).GetComponentInChildren<Canvas>()).enabled = ((Component)this).GetComponent<PhotonView>().IsMine;
	}

	private void SetGodCamStyle()
	{
		MainCameraMovement component = ((Component)MainCamera.instance).GetComponent<MainCameraMovement>();
		component.godcam.lookSens = 20f;
		component.godcam.lookDrag = 5f;
		component.godcam.force = 15f;
		component.godcam.drag = 3f;
		component.godcam.canOrbit = false;
	}

	private void LateUpdate()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		TogglePowers();
		((Component)this).transform.position = ((Component)MainCamera.instance).transform.position;
		((Component)this).transform.rotation = ((Component)MainCamera.instance).transform.rotation;
	}

	private void TogglePowers()
	{
		if (Input.GetKeyDown((KeyCode)49))
		{
			ToggleID(0);
		}
		if (Input.GetKeyDown((KeyCode)50))
		{
			ToggleID(1);
		}
		if (Input.GetKeyDown((KeyCode)51))
		{
			ToggleID(2);
		}
	}

	private void ToggleID(int id)
	{
		((Behaviour)((Component)this).GetComponent<BingBongPhysics>()).enabled = false;
		((Behaviour)((Component)this).GetComponent<BingBongTimeControl>()).enabled = false;
		((Behaviour)((Component)this).GetComponent<BingBongStatus>()).enabled = false;
		if (id == 0)
		{
			((Behaviour)((Component)this).GetComponent<BingBongPhysics>()).enabled = true;
		}
		if (id == 1)
		{
			((Behaviour)((Component)this).GetComponent<BingBongTimeControl>()).enabled = true;
		}
		if (id == 2)
		{
			((Behaviour)((Component)this).GetComponent<BingBongStatus>()).enabled = true;
		}
		for (int i = 0; i < tooltipBar.childCount; i++)
		{
			if (i == id)
			{
				((Component)tooltipBar.GetChild(i)).GetComponent<CanvasGroup>().alpha = 1f;
			}
			else
			{
				((Component)tooltipBar.GetChild(i)).GetComponent<CanvasGroup>().alpha = 0.5f;
			}
		}
	}

	public void SetTexts(string titleDescr, string description)
	{
		((TMP_Text)titleText).text = titleDescr;
		((TMP_Text)descriptionText).text = description;
	}

	public void SetTip(string tip, int toolID)
	{
		((TMP_Text)((Component)tooltipBar.GetChild(toolID).Find("Tip")).GetComponent<TextMeshProUGUI>()).text = tip;
	}
}
