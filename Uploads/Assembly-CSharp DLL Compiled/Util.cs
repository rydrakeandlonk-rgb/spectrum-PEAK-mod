using System;
using System.Collections.Generic;
using UnityEngine;

public static class Util
{
	private static Random r;

	public static Random random
	{
		get
		{
			if (r == null)
			{
				r = new Random();
			}
			return r;
		}
	}

	public static float RangeLerp(float min, float max, float minParam, float maxParam, float param, bool clamp = true, AnimationCurve curve = null)
	{
		if (maxParam - minParam == 0f)
		{
			return min;
		}
		float num = Mathf.Clamp((param - minParam) / (maxParam - minParam), 0f, 1f);
		if (curve != null && curve.keys.Length != 0)
		{
			num = curve.Evaluate(num);
		}
		float num2 = max - min;
		return min + num2 * num;
	}

	public static T RandomSelection<T>(this IEnumerable<T> enumerable, Func<T, int> weightFunc)
	{
		int num = 0;
		T val = default;
		foreach (T item in enumerable)
		{
			int num2 = weightFunc(item);
			if (random.Next(num + num2) >= num)
			{
				val = item;
			}
			num += num2;
		}
		_ = (object)val;
		return val;
	}

	public static Vector2 FlattenVector3(Vector3 original)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(original.x, original.z);
	}

	public static float GenerateNormalDistribution(float mean, float stdDev)
	{
		double d = 1.0 - (double)Random.value;
		double num = 1.0 - (double)Random.value;
		float num2 = (float)(Math.Sqrt(-2.0 * Math.Log(d)) * Math.Cos(Math.PI * 2.0 * num));
		return mean + num2 * stdDev;
	}

	public static bool Coinflip()
	{
		return (double)Random.value > 0.5;
	}

	public static Vector3 ZeroY(Vector3 v)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		v.y = 0f;
		return v;
	}
}
