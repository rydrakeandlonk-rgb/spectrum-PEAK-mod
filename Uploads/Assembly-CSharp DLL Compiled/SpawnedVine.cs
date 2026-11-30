using System.Collections;
using UnityEngine;
using pworld.Scripts.Extensions;

public class SpawnedVine : MonoBehaviour
{
	private static readonly int JitterAmount = Shader.PropertyToID("_JitterAmount");

	private JungleVine vine;

	public MeshRenderer vineRenderer;

	public float vineWaveDecay = 0.5f;

	public GameObject startObject;

	public GameObject endObject;

	private void Start()
	{
		vine = ((Component)this).GetComponent<JungleVine>();
		SpawnVine();
	}

	public void SpawnVine()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)startObject != (Object)null)
		{
			startObject.transform.position = ((Component)vine.colliderRoot.GetChild(0)).transform.position;
			Vector3 position = vine.GetPosition(1f);
			position = new Vector3(position.x, startObject.transform.position.y, position.z);
			startObject.transform.LookAt(position);
			if ((Object)(object)endObject != (Object)null)
			{
				endObject.transform.forward = ((Component)ExtTransform.GetLastChild(vine.colliderRoot)).transform.up;
			}
		}
		if ((Object)(object)endObject != (Object)null)
		{
			endObject.transform.position = vine.GetPosition(1f);
		}
		((MonoBehaviour)this).StartCoroutine(waveFX());
		IEnumerator waveFX()
		{
			float normalizedTime = 0f;
			while (normalizedTime < 1f)
			{
				normalizedTime += Time.deltaTime / vineWaveDecay;
				float num = Mathf.Lerp(100f, 0f, normalizedTime);
				((Renderer)vineRenderer).material.SetFloat(JitterAmount, num);
				yield return null;
			}
		}
	}
}
