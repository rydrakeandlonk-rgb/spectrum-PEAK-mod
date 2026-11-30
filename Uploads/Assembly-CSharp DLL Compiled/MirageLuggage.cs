using UnityEngine;

public class MirageLuggage : MonoBehaviour
{
	private Renderer[] renderers;

	private void OnEnable()
	{
		setMirageState(1f);
	}

	private void setMirageState(float mirageState)
	{
		renderers = ((Component)this).GetComponentsInChildren<Renderer>();
		for (int i = 0; i < renderers.Length; i++)
		{
			Material[] materials = renderers[i].materials;
			for (int j = 0; j < materials.Length; j++)
			{
				materials[j].SetFloat("_DoMirage", mirageState);
			}
		}
	}

	private void Update()
	{
	}

	private void OnDisable()
	{
		setMirageState(0f);
	}
}
