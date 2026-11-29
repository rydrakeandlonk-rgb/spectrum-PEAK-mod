using System;
using UnityEngine;

namespace Peak;

[RequireComponent(typeof(ExplosionEffect))]
public class ExplosionEffectOptimizer : MonoBehaviour
{
	[Serializable]
	public struct ExplosionSettings
	{
		public int PointCount;

		public int SubPointCount;
	}

	private int PointCount => 0;

	private int SubPointCount => 0;
}
