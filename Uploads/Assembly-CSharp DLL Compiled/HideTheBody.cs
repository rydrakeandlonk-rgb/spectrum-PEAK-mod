using UnityEngine;
using UnityEngine.Serialization;

public class HideTheBody : MonoBehaviour
{
	public bool isDummy;

	public SkinnedMeshRenderer body;

	public Renderer headRend;

	public CustomizationRefs refs;

	public Transform face;

	public GameObject shadowCaster;

	public GameObject shadowCasterHat;

	public SkinnedMeshRenderer[] costumes;

	[FormerlySerializedAs("Sash")]
	public SkinnedMeshRenderer sash;

	public Renderer medal;

	private bool isShowing = true;

	private Character character;

	private int VERTEXGHOST = Shader.PropertyToID("_VertexGhost");

	private void Start()
	{
		character = ((Component)this).GetComponentInParent<Character>();
		Toggle(show: true);
	}

	private void Update()
	{
		bool flag = !character.IsLocal || character.data.fullyPassedOut || character.data.dead || isDummy;
		if (!character.IsLocal && (Object)(object)character.data.carrier != (Object)null && character.data.carrier.IsLocal)
		{
			flag = false;
		}
		if (flag != isShowing)
		{
			Toggle(flag);
		}
	}

	public void Refresh()
	{
		Toggle(isShowing);
	}

	private void Toggle(bool show)
	{
		isShowing = show;
		shadowCaster.SetActive(!show);
		shadowCasterHat.SetActive(!show);
		if (show)
		{
			SetShowing((Renderer)(object)body, 0f);
			SetShowing(headRend, 0f);
			SetShowing((Renderer)(object)sash, 0f);
			SetShowing(medal, 0f);
			for (int i = 0; i < costumes.Length; i++)
			{
				SetShowing((Renderer)(object)costumes[i], 0f);
			}
			Renderer[] componentsInChildren = ((Component)face).GetComponentsInChildren<Renderer>();
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				SetShowing(componentsInChildren[j], 0f);
			}
			for (int k = 0; k < refs.playerHats.Length; k++)
			{
				SetShowing(refs.playerHats[k], 0f);
			}
		}
		else
		{
			SetShowing((Renderer)(object)body, 1f);
			SetShowing(headRend, 1f);
			SetShowing((Renderer)(object)sash, 1f);
			SetShowing(medal, 1f);
			for (int l = 0; l < costumes.Length; l++)
			{
				SetShowing((Renderer)(object)costumes[l], 1f);
			}
			Renderer[] componentsInChildren2 = ((Component)face).GetComponentsInChildren<Renderer>();
			for (int m = 0; m < componentsInChildren2.Length; m++)
			{
				SetShowing(componentsInChildren2[m], 1f);
			}
			for (int n = 0; n < refs.playerHats.Length; n++)
			{
				SetShowing(refs.playerHats[n], 1f);
			}
		}
	}

	public void SetShowing(Renderer r, float x)
	{
		Material[] materials = r.materials;
		Material[] array = materials;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetFloat(VERTEXGHOST, x);
		}
		r.materials = materials;
	}
}
