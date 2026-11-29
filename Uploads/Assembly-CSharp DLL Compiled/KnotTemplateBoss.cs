using System.Collections.Generic;
using Knot;
using UnityEngine;
using pworld.Scripts.Extensions;

public class KnotTemplateBoss : MonoBehaviour
{
	public Transform displayRoot;

	public List<KnotTemplate> startTemplates = new List<KnotTemplate>();

	public LinkedList<KnotTemplate> templates = new LinkedList<KnotTemplate>();

	private LinkedListNode<KnotTemplate> current;

	public static KnotTemplateBoss me;

	public LinkedListNode<KnotTemplate> Current
	{
		get
		{
			return current;
		}
		set
		{
			ExtTransform.KillAllChildren(displayRoot, true, false, false);
			current = value;
			Object.Instantiate<KnotTemplate>(current.Value, displayRoot);
		}
	}

	private void Awake()
	{
		me = this;
	}

	private void Start()
	{
		templates = new LinkedList<KnotTemplate>(startTemplates);
		Current = templates.First;
	}

	public void Next()
	{
		Current = ((current.Next != null) ? Current.Next : templates.First);
		Object.FindFirstObjectByType<KnotMaker>().Clear();
		Object.FindFirstObjectByType<KnotUnmaker>().grabbing = false;
		Object.FindFirstObjectByType<TiedKnotVisualizer>().Clear();
	}

	public void Previous()
	{
		Current = ((Current.Previous != null) ? current.Previous : templates.Last);
		Object.FindFirstObjectByType<KnotMaker>().Clear();
		Object.FindFirstObjectByType<KnotUnmaker>().grabbing = false;
		Object.FindFirstObjectByType<TiedKnotVisualizer>().Clear();
	}

	private void Update()
	{
	}
}
