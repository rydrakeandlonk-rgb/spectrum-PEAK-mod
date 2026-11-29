using System.Collections;
using UnityEngine;

namespace Peak;

public class JesterBells : MonoBehaviour
{
	public SFX_Instance sfx;

	public float jingleDistanceMin = 1f;

	public float jingleDistanceMax = 2f;

	private float _jingleDistance;

	private Vector3 prevPosition;

	public float accumulatedMovement;

	public float minimumVel = 10f;

	public float multiMin = 1f;

	public float multiMax = 2f;

	public int maxTimes = 3;

	private void Start()
	{
		_jingleDistance = Random.Range(jingleDistanceMin, jingleDistanceMax);
	}

	private void Update()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		float num = Vector3.Distance(((Component)this).transform.position, prevPosition);
		accumulatedMovement += num;
		if (accumulatedMovement >= _jingleDistance && num / Time.fixedDeltaTime > minimumVel)
		{
			Jingle();
		}
		prevPosition = ((Component)this).transform.position;
	}

	private void Jingle()
	{
		_jingleDistance = Random.Range(jingleDistanceMin, jingleDistanceMax);
		accumulatedMovement = 0f;
		((MonoBehaviour)this).StartCoroutine(Routine());
		IEnumerator Routine()
		{
			float x = Random.Range(1, maxTimes);
			for (int i = 0; (float)i < x; i++)
			{
				sfx.Play(((Component)this).transform.position);
				yield return (object)new WaitForSeconds(Random.Range(multiMin, multiMax));
			}
		}
	}
}
