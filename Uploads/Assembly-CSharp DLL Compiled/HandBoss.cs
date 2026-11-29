using System.Collections.Generic;
using Knot;
using UnityEngine;
using UnityEngine.UI;
using pworld.Scripts.Extensions;

public class HandBoss : MonoBehaviour
{
	public GameObject grabMaking;

	public GameObject grabUnmaking;

	public GameObject idle;

	public Image handImage;

	public KnotMaker knotMaker;

	public KnotUnmaker knotUnmaker;

	public LineRenderer lr;

	private void Start()
	{
		Cursor.visible = false;
	}

	private void DisableAll()
	{
		grabMaking.SetActive(false);
		grabUnmaking.SetActive(false);
		idle.SetActive(false);
		((Component)lr).gameObject.SetActive(false);
	}

	private void Update()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		DisableAll();
		((Component)this).transform.position = Input.mousePosition;
		if (knotMaker.grabbedRope)
		{
			grabMaking.SetActive(true);
		}
		else if (knotUnmaker.grabbing)
		{
			((Component)lr).gameObject.SetActive(true);
			LineRenderer val = lr;
			List<TiedKnotVisualizer.KnotPart> knot = knotUnmaker.visualizer.knot;
			Vector3 position = knot[knot.Count - 1].position;
			List<TiedKnotVisualizer.KnotPart> knot2 = knotUnmaker.visualizer.knot;
			val.SetPosition(0, ExtSwizzle.xyn(position, knot2[knot2.Count - 1].position.z - 1f));
			lr.startColor = knotUnmaker.lineColor;
			lr.endColor = knotUnmaker.lineColor;
			grabUnmaking.SetActive(true);
			Camera main = Camera.main;
			List<TiedKnotVisualizer.KnotPart> knot3 = knotUnmaker.visualizer.knot;
			main.WorldToScreenPoint(knot3[knot3.Count - 1].position);
			LineRenderer val2 = lr;
			Vector3 val3 = Camera.main.ScreenToWorldPoint(Input.mousePosition);
			List<TiedKnotVisualizer.KnotPart> knot4 = knotUnmaker.visualizer.knot;
			val2.SetPosition(1, ExtSwizzle.xyn(val3, knot4[knot4.Count - 1].position.z - 1f));
		}
		else
		{
			idle.SetActive(true);
		}
	}
}
