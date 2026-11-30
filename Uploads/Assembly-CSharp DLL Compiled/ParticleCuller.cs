using UnityEngine;

public class ParticleCuller : MonoBehaviour
{
	public ParticleSystem[] systems;

	public float cullDistance = 50f;

	private bool _isRegistered;

	private void OnDrawGizmosSelected()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireSphere(((Component)this).transform.position, cullDistance);
	}

	public void Update()
	{
		if (!_isRegistered && Object.op_Implicit((Object)(object)ParticleManager.instance))
		{
			ParticleManager.instance.Register(this);
			_isRegistered = true;
		}
	}

	public void OnDisable()
	{
		if (_isRegistered && Object.op_Implicit((Object)(object)ParticleManager.instance))
		{
			ParticleManager.instance.Unregister(this);
		}
		_isRegistered = false;
	}

	public void Scan()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!Object.op_Implicit((Object)(object)Character.observedCharacter))
		{
			return;
		}
		bool flag = Vector3.Distance(Character.observedCharacter.Center, ((Component)this).transform.position) < cullDistance;
		for (int i = 0; i < systems.Length; i++)
		{
			if (flag && !systems[i].isPlaying)
			{
				systems[i].Play();
			}
			if (!flag && systems[i].isPlaying)
			{
				systems[i].Stop();
			}
		}
	}
}
