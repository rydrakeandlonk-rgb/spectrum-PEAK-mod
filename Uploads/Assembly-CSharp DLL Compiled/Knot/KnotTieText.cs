using UnityEngine;
using pworld.Scripts.Extensions;
using pworld.Scripts.PPhys;

namespace Knot;

public class KnotTieText : MonoBehaviour
{
	public float velocity;

	public PPhysSpringBase spring;

	public float lifeTime;

	private float timeAlive;

	private void Awake()
	{
		spring = ((Component)this).GetComponent<PPhysSpringBase>();
	}

	private void Start()
	{
	}

	private void Update()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		timeAlive += Time.deltaTime;
		if (timeAlive > lifeTime)
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
		}
		if (timeAlive > lifeTime - 1f)
		{
			spring.Target = ExtDataTypes.ToVec(0);
		}
		Transform transform = ((Component)this).transform;
		transform.position += Vector3.up * (Time.deltaTime * velocity);
	}
}
