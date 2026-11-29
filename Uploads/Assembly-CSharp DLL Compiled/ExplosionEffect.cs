using System.Collections;
using UnityEngine;

public class ExplosionEffect : MonoBehaviour
{
	private static readonly int k_Random = Shader.PropertyToID("_Random");

	public float speed = 1f;

	public GameObject explosionOrb;

	public float baseScale = 1f;

	public float explosionRadius = 5f;

	public float spawnRadiusFactor = 0.8f;

	public float childSizeFactor = 0.9f;

	public float minDelay = 0.4f;

	public float maxDelay = 0.5f;

	public float minSpeed = 0.75f;

	public float maxSpeed = 1.25f;

	private ExplosionOrb[] explosionPoints;

	public int explosionPointCount = 4;

	public int subExplosionPointCount = 2;

	private void Start()
	{
		GetPoints();
		ExplosionOrb[] array = explosionPoints;
		foreach (ExplosionOrb item in array)
		{
			((MonoBehaviour)this).StartCoroutine(IExplode(item));
		}
		IEnumerator IExplode(ExplosionOrb explosionOrb)
		{
			yield return (object)new WaitForSeconds(explosionOrb.delay / (speed * explosionOrb.speed));
			GameObject val = Object.Instantiate<GameObject>(this.explosionOrb, explosionOrb.position, HelperFunctions.GetRandomRotationWithUp(explosionOrb.direction));
			val.GetComponentInChildren<Animator>().speed = speed * explosionOrb.speed;
			val.transform.localScale = Vector3.one * (explosionOrb.size * baseScale);
			MeshRenderer componentInChildren = val.GetComponentInChildren<MeshRenderer>();
			MaterialPropertyBlock val2 = new MaterialPropertyBlock();
			((Renderer)componentInChildren).GetPropertyBlock(val2);
			val2.SetFloat(k_Random, Random.value);
			((Renderer)componentInChildren).SetPropertyBlock(val2);
		}
	}

	private void GetPoints()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		int num = 1 + explosionPointCount + subExplosionPointCount * explosionPointCount;
		explosionPoints = new ExplosionOrb[num];
		explosionPoints[0] = new ExplosionOrb(((Component)this).transform.position, Vector3.up);
		int num2 = 0;
		float size = childSizeFactor * childSizeFactor;
		for (int i = 0; i < explosionPointCount; i++)
		{
			num2++;
			Vector3 val = Random.onUnitSphere * explosionRadius * spawnRadiusFactor;
			val.y = Mathf.Abs(val.y);
			explosionPoints[num2] = new ExplosionOrb(((Component)this).transform.position + val, val, Random.Range(minDelay, maxDelay), childSizeFactor, Random.Range(minSpeed, maxSpeed));
			int num3 = num2;
			for (int j = 0; j < subExplosionPointCount; j++)
			{
				num2++;
				Vector3 position = explosionPoints[num3].position;
				val = Random.onUnitSphere * explosionRadius * explosionPoints[num3].size * spawnRadiusFactor;
				val.y = Mathf.Abs(val.y);
				explosionPoints[num2] = new ExplosionOrb(position + val, val, explosionPoints[num3].delay + Random.Range(minDelay, maxDelay), size, explosionPoints[num3].speed + Random.Range(minSpeed, maxSpeed));
			}
		}
	}

	public void OnDrawGizmosSelected()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (explosionPoints != null && explosionPoints.Length != 0)
		{
			ExplosionOrb[] array = explosionPoints;
			for (int i = 0; i < array.Length; i++)
			{
				ExplosionOrb explosionOrb = array[i];
				Gizmos.color = Color.red;
				Gizmos.DrawWireSphere(explosionOrb.position, explosionRadius * explosionOrb.size);
			}
		}
	}
}
