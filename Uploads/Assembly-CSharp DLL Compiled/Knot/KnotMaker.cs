using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using pworld.Scripts.Extensions;

namespace Knot;

public class KnotMaker : MonoBehaviour
{
	public TiedKnotVisualizer visualizer;

	public TextMeshProUGUI scoreText;

	public float score;

	public float minKnotSpacing = 0.01f;

	public int maxPartJumpAllowed = 10;

	public float width = 0.07f;

	[SerializeField]
	private float grabDistance;

	public bool grabbedRope;

	private void Update()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		((TMP_Text)scoreText).text = score.ToString();
		if (Input.GetKey((KeyCode)27))
		{
			Clear();
		}
		if (Input.GetKeyDown((KeyCode)323) && TryGrab())
		{
			grabbedRope = true;
			TieKnotFillToPoint(Input.mousePosition);
		}
		if (grabbedRope)
		{
			TieKnotFillToPoint(Input.mousePosition);
			if (MouseToPlaneRaycast(out var position, Input.mousePosition))
			{
				visualizer.knot.Add(new TiedKnotVisualizer.KnotPart(quality: false, ExtSwizzle.xyo(position), -1));
				visualizer.Refresh();
				ExtCollections.RemoveLast<TiedKnotVisualizer.KnotPart>(visualizer.knot);
			}
		}
		else
		{
			visualizer.Refresh();
		}
		if (Input.GetKeyUp((KeyCode)323))
		{
			grabbedRope = false;
		}
	}

	private bool TryGrab()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		RaycastHit[] source = Physics.SphereCastAll(Camera.main.ScreenPointToRay(Input.mousePosition), width);
		if (visualizer.knot.Count == 0)
		{
			return source.Any((RaycastHit hit) => hit.transform.GetSiblingIndex() < maxPartJumpAllowed);
		}
		if (visualizer.knot.Count > 0 && MouseToPlaneRaycast(out var position, Input.mousePosition))
		{
			Vector3 val = ExtSwizzle.xyo(position);
			List<TiedKnotVisualizer.KnotPart> knot = visualizer.knot;
			float num = Vector3.Distance(val, ExtSwizzle.xyo(knot[knot.Count - 1].position));
			Debug.Log((object)$"distance: {num}");
			if (num < grabDistance)
			{
				return true;
			}
		}
		return false;
	}

	public bool MouseToPlaneRaycast(out Vector3 position, Vector3 mousePosition)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		Ray val = Camera.main.ScreenPointToRay(mousePosition);
		Plane val2 = new Plane(((Component)Camera.main).transform.forward, ((Object)(object)KnotTemplateBoss.me != (Object)null) ? KnotTemplateBoss.me.displayRoot.position : Vector3.zero);
		float num = default;
		if (val2.Raycast(val, ref num))
		{
			position = val.direction * num + val.origin;
			return true;
		}
		position = Vector3.zero;
		return false;
	}

	public void Clear()
	{
		score = 0f;
		grabbedRope = false;
		visualizer.knot.Clear();
	}

	private void TieKnotFillToPoint(Vector3 mousePosition)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		if (visualizer.knot.Count == 0)
		{
			TieKnot(mousePosition);
			return;
		}
		Camera main = Camera.main;
		List<TiedKnotVisualizer.KnotPart> knot = visualizer.knot;
		Vector3 val = main.WorldToScreenPoint(knot[knot.Count - 1].position);
		int num = Mathf.FloorToInt(Vector3.Distance(val, mousePosition) / minKnotSpacing);
		num = Mathf.Min(num, 100);
		Vector3 val2 = val - mousePosition;
		Vector3 normalized = val2.normalized;
		for (int i = 0; i < num; i++)
		{
			TieKnot(val + -normalized * (minKnotSpacing * (float)(i + 1)));
		}
	}

	private void TieKnot(Vector3 mousePosition)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		RaycastHit[] array = Physics.SphereCastAll(Camera.main.ScreenPointToRay(mousePosition), width);
		if (array.Length != 0)
		{
			int templateProgress = 0;
			if (visualizer.count > 0 && visualizer.knot.Any((TiedKnotVisualizer.KnotPart knot) => knot.part != -1))
			{
				templateProgress = visualizer.knot.Last((TiedKnotVisualizer.KnotPart knot) => knot.part != -1).part;
			}
			RaycastHit val = (from hit in array.ToList()
				orderby Mathf.Abs(hit.transform.GetSiblingIndex() - (templateProgress + 1))
				select hit).First();
			int num = ((Component)val.collider).transform.GetSiblingIndex();
			int num2 = templateProgress - 1;
			int num3 = templateProgress + maxPartJumpAllowed;
			bool quality = true;
			if (num > templateProgress && num < num3)
			{
				templateProgress = num;
			}
			if (num <= num2)
			{
				quality = false;
				num = -1;
				score--;
			}
			if (num >= num3)
			{
				quality = false;
				num = -1;
				score--;
			}
			AddKnotPositionAtMousePosition(quality, num);
		}
		else
		{
			score--;
			AddKnotPositionAtMousePosition(quality: false, -1);
		}
		void AddKnotPositionAtMousePosition(bool flag, int hitPart)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			if (MouseToPlaneRaycast(out var position, mousePosition))
			{
				visualizer.knot.Add(new TiedKnotVisualizer.KnotPart(flag, ExtSwizzle.xyo(position), hitPart));
				Debug.Log((object)$"Quality: {flag}, Position: {ExtSwizzle.xyo(position)}");
			}
		}
	}
}
