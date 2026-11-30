using Peak.Network;
using Photon.Pun;
using UnityEngine;

public class MagicBeanVine : MonoBehaviour
{
	public Transform vineOriginTransform;

	public float maxWidth = 1.5f;

	public float maxLength = 20f;

	private float currentLength = 0.01f;

	public float growingSpeed = 1f;

	public float rotationSpeed = 10f;

	public AnimationCurve xzScaleCurve;

	public AnimationCurve rotationSpeedCurve;

	private bool _isGrowing;

	private void Update()
	{
		if (_isGrowing)
		{
			currentLength = Mathf.MoveTowards(currentLength, maxLength, growingSpeed * Time.deltaTime);
			Grow();
			if (currentLength >= maxLength && NetCode.Session.IsHost)
			{
				((Component)this).GetComponent<PhotonView>().RPC("RPC_GrowVine", (RpcTarget)6, new object[2]
				{
					maxLength,
					float.MinValue
				});
			}
		}
	}

	private void Grow()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		float num = currentLength / maxLength;
		float num2 = xzScaleCurve.Evaluate(num) * maxWidth;
		((Component)vineOriginTransform).transform.localScale = new Vector3(num2, currentLength, num2);
		((Component)vineOriginTransform).transform.Rotate(0f, rotationSpeed * rotationSpeedCurve.Evaluate(num), 0f);
		_isGrowing = currentLength < maxLength;
	}

	[PunRPC]
	public void RPC_GrowVine(float length, float startTime, PhotonMessageInfo info)
	{
		float num = (float)PhotonNetwork.Time - startTime;
		maxLength = length;
		currentLength = Mathf.Clamp(num * growingSpeed, 0f, maxLength);
		Grow();
	}
}
