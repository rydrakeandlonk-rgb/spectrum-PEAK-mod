using System;
using UnityEngine;

[Serializable]
public class MatAndID
{
	public Material mat;

	public int id;

	public MatAndID(Material mat, int id)
	{
		this.mat = mat;
		this.id = id;
	}
}
