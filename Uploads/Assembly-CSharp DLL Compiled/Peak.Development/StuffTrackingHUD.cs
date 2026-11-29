using Peak.Island;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Peak.Development;

public class StuffTrackingHUD : MonoBehaviour
{
	[SerializeField]
	private float MaxRange = 500f;

	[SerializeField]
	private float maxScale = 1.5f;

	[FormerlySerializedAs("MinScale")]
	[SerializeField]
	private float minScale = 0.1f;

	[SerializeField]
	private AnimationCurve scaleCurve;

	[SerializeField]
	private Image crosshair;

	[SerializeField]
	private Color defaultColor = Color.cornsilk;

	[SerializeField]
	private Color filteredPassColor = Color.lightGreen;

	[SerializeField]
	private Color filterFailColor = Color.dimGray;

	private RectTransform _rect;

	private GameObject _trackingTarget;

	private Transform _tfToTrack;

	private Renderer _targetRenderer;

	public static string Filter { get; set; } = string.Empty;

	private void Start()
	{
		_rect = ((Component)this).GetComponent<RectTransform>();
	}

	private void LateUpdate()
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		if (!Object.op_Implicit((Object)(object)_trackingTarget))
		{
			Debug.Log((object)"Tracking target is missing! Destroying self.");
			Object.Destroy((Object)(object)((Component)crosshair).gameObject);
			Object.Destroy((Object)(object)((Component)this).gameObject);
			return;
		}
		Vector3 val;
		if (!Object.op_Implicit((Object)(object)_tfToTrack))
		{
			if (!Object.op_Implicit((Object)(object)_targetRenderer) || !_targetRenderer.enabled)
			{
				val = _trackingTarget.transform.position;
			}
			else
			{
				Bounds bounds = _targetRenderer.bounds;
				val = bounds.center;
			}
		}
		else
		{
			val = _tfToTrack.position;
		}
		Vector3 val2 = val;
		Vector3 val3 = MainCamera.instance.cam.WorldToScreenPoint(val2);
		((Behaviour)crosshair).enabled = val3.z > 0f;
		if (((Behaviour)crosshair).enabled)
		{
			Vector3 position = ((Transform)_rect).position;
			position.x = val3.x;
			position.y = val3.y;
			((Transform)_rect).position = position;
			bool flag = ((Object)_trackingTarget).name.ToLowerInvariant().Contains(Filter);
			float num = Mathf.Clamp01(val3.z / MaxRange);
			float num2 = Mathf.Lerp(maxScale, minScale, scaleCurve.Evaluate(num));
			if (!flag)
			{
				num2 *= 0.5f;
			}
			((Component)crosshair).transform.localScale = Vector3.one * num2;
			Color color;
			if (!flag)
			{
				color = filterFailColor;
				color.a = Mathf.Max(0.51f, num2);
			}
			else if (Filter != string.Empty)
			{
				color = filteredPassColor;
				color.a = 1f;
			}
			else
			{
				color = defaultColor;
				color.a = Mathf.Max(0.51f, num2);
			}
			((Graphic)crosshair).color = color;
		}
	}

	public void Track(GameObject go)
	{
		_trackingTarget = go;
		VoiceThief voiceThief = default;
		if (_trackingTarget.TryGetComponent<VoiceThief>(ref voiceThief))
		{
			_tfToTrack = _trackingTarget.transform.Find("Head");
			return;
		}
		_targetRenderer = go.GetComponentInChildren<Renderer>(true);
		if ((Object)(object)_targetRenderer == (Object)null)
		{
			_targetRenderer = ((Component)go.transform.parent).GetComponentInChildren<Renderer>(true);
		}
	}

	private void OnDisable()
	{
		if (Object.op_Implicit((Object)(object)crosshair))
		{
			((Behaviour)crosshair).enabled = false;
		}
	}

	public StuffTrackingHUD()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
	}
}
