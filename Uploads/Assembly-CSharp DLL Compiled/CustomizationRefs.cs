using UnityEngine;

public class CustomizationRefs : MonoBehaviour
{
	public CharacterCustomization customization;

	public SkinnedMeshRenderer mainRenderer;

	public SkinnedMeshRenderer mainRendererShadow;

	public Renderer[] PlayerRenderers;

	public Renderer[] EyeRenderers;

	public Renderer mouthRenderer;

	private bool _accessoryEnabled = true;

	public Renderer accessoryRenderer;

	public Renderer shorts;

	public Renderer skirt;

	public Renderer skirtShadow;

	public Renderer shortsShadow;

	public Renderer[] playerHats;

	public MeshFilter hatShadowMeshFilter;

	public Renderer sashRenderer;

	public Renderer medalRenderer;

	public Renderer blindRenderer;

	public Renderer chickenRenderer;

	public Renderer[] stoneRenderers;

	public Renderer headShadow;

	public Renderer skeletonRenderer;

	public Mesh skeletonFirstPerson;

	public Mesh skeletonThirdPerson;

	public Mesh mushroomManMesh;

	public Material mushroomManMaterial;

	public Material skeletonFirstPersonMat;

	public Material skeletonThirdPersonMat;

	public Material[] sashAscentMaterials;

	public Transform hatTransform;

	public Renderer[] AllRenderers;

	public GameObject thirdEye;

	public bool accessoryEnabled
	{
		get
		{
			return _accessoryEnabled;
		}
		set
		{
			_accessoryEnabled = value;
			accessoryRenderer.enabled = _accessoryEnabled;
		}
	}

	public void SetSkeleton(bool active, bool isLocal)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (active)
		{
			for (int i = 0; i < AllRenderers.Length; i++)
			{
				AllRenderers[i].enabled = false;
			}
			((Component)skeletonRenderer).gameObject.SetActive(true);
			if (isLocal)
			{
				((SkinnedMeshRenderer)skeletonRenderer).sharedMesh = skeletonFirstPerson;
				skeletonRenderer.material = skeletonFirstPersonMat;
			}
			else
			{
				((SkinnedMeshRenderer)skeletonRenderer).sharedMesh = skeletonThirdPerson;
				skeletonRenderer.material = skeletonThirdPersonMat;
			}
			mainRendererShadow.sharedMesh = skeletonThirdPerson;
			skirtShadow.enabled = false;
			shortsShadow.enabled = false;
			if (Object.op_Implicit((Object)(object)headShadow))
			{
				headShadow.enabled = false;
			}
			sashRenderer.enabled = true;
			medalRenderer.enabled = true;
			accessoryEnabled = false;
			thirdEye.GetComponent<Renderer>().enabled = false;
		}
		else
		{
			for (int j = 0; j < AllRenderers.Length; j++)
			{
				AllRenderers[j].enabled = true;
			}
			((Component)skeletonRenderer).gameObject.SetActive(false);
			mainRendererShadow.sharedMesh = mainRenderer.sharedMesh;
			skirtShadow.enabled = true;
			shortsShadow.enabled = true;
			headShadow.enabled = true;
			thirdEye.GetComponent<Renderer>().enabled = true;
			accessoryEnabled = !thirdEye.activeSelf;
		}
	}

	public void SetMushroomMan(bool active)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (active)
		{
			customization.HideAllRenderers();
			((Component)skeletonRenderer).gameObject.SetActive(true);
			((SkinnedMeshRenderer)skeletonRenderer).sharedMesh = mushroomManMesh;
			skeletonRenderer.material = mushroomManMaterial;
			((Renderer)mainRendererShadow).enabled = false;
			skirtShadow.enabled = false;
			shortsShadow.enabled = false;
			headShadow.enabled = false;
			sashRenderer.enabled = false;
			medalRenderer.enabled = false;
			thirdEye.GetComponent<Renderer>().enabled = false;
			return;
		}
		customization.ShowAllRenderers();
		((Component)skeletonRenderer).gameObject.SetActive(false);
		((Renderer)mainRendererShadow).enabled = true;
		skirtShadow.enabled = true;
		shortsShadow.enabled = true;
		headShadow.enabled = true;
		sashRenderer.enabled = true;
		medalRenderer.enabled = true;
		thirdEye.GetComponent<Renderer>().enabled = true;
		if (thirdEye.activeSelf)
		{
			accessoryEnabled = false;
		}
	}
}
