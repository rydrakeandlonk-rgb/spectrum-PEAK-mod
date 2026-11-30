using System;
using UnityEngine;

public class TrackNetworkedObject : MonoBehaviour
{
	public int trackedObjectID = -1;

	public TrackableNetworkObject trackedObject;

	public Vector3 offset;

	private float lostTrackableTick;

	private void OnEnable()
	{
		TrackableNetworkObject.OnTrackableObjectCreated = (Action<int>)Delegate.Combine(TrackableNetworkObject.OnTrackableObjectCreated, new Action<int>(TryReattachToTrackedObject));
		TrackableNetworkObject.OnTrackableObjectConsumed = (Action<int>)Delegate.Combine(TrackableNetworkObject.OnTrackableObjectConsumed, new Action<int>(TryConsumeTrackedObject));
	}

	private void OnDisable()
	{
		TrackableNetworkObject.OnTrackableObjectCreated = (Action<int>)Delegate.Remove(TrackableNetworkObject.OnTrackableObjectCreated, new Action<int>(TryReattachToTrackedObject));
		TrackableNetworkObject.OnTrackableObjectConsumed = (Action<int>)Delegate.Remove(TrackableNetworkObject.OnTrackableObjectConsumed, new Action<int>(TryConsumeTrackedObject));
	}

	private void TryReattachToTrackedObject(int ID)
	{
		TryGetTrackedObject();
	}

	private void TryConsumeTrackedObject(int ID)
	{
		if (trackedObjectID == ID)
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
		}
	}

	private void TryGetTrackedObject()
	{
		if (trackedObjectID == -1)
		{
			Debug.LogError((object)"TrackNetworkObject has a value of -1. This should never happen.");
			((Behaviour)this).enabled = false;
			return;
		}
		TrackableNetworkObject trackableObject = TrackableNetworkObject.GetTrackableObject(trackedObjectID);
		if ((Object)(object)trackableObject != (Object)null)
		{
			SetObject(trackableObject);
			lostTrackableTick = 0f;
			return;
		}
		lostTrackableTick += Time.deltaTime;
		if (lostTrackableTick > 0.3f)
		{
			Debug.Log((object)$"Object {((object)((Component)this).gameObject).GetHashCode()} timed out. Destroying...");
			Object.Destroy((Object)(object)((Component)this).gameObject);
		}
	}

	public void SetObject(TrackableNetworkObject trackableObject)
	{
		trackedObject = trackableObject;
		trackedObjectID = trackableObject.instanceID;
		trackedObject.currentTracker = this;
		Debug.Log((object)$"Object {((object)((Component)this).gameObject).GetHashCode()} Reconnected to trackable object {trackedObjectID} with photon ID {trackableObject.photonView.ViewID}");
	}

	private void LateUpdate()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)trackedObject == (Object)null)
		{
			TryGetTrackedObject();
		}
		if ((Object)(object)trackedObject != (Object)null)
		{
			((Component)this).transform.rotation = ((Component)trackedObject).transform.rotation;
			((Component)this).transform.position = ((Component)trackedObject).transform.TransformPoint(offset);
		}
	}
}
