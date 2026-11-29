using System;
using System.Collections.Generic;
using System.Diagnostics;
using Sirenix.Utilities;
using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using Zorro.Core;

[BurstCompile]
public class BasicGrassSpawner : MonoBehaviour
{
	public Transform placableParent;

	public Material grassMaterial;

	public ComputeShader grassComputeShader;

	public void Generate()
	{
		SpawnRoutine();
		static float GetPerlin(Vector3 worldPos)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			return Mathf.Clamp01(Mathf.PerlinNoise(worldPos.x * 0.1f + worldPos.y * 0.02f, worldPos.z * 0.1f));
		}
		Optionable<RaycastHit> Raycast(Vector3 pos, Vector3 direction, float distance)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			RaycastHit val = default;
			if (Physics.Raycast(new Ray(pos, direction), ref val, distance) && Vector3.Angle(val.normal, Vector3.up) < 45f && TransformExtensions.IsGrandChildOf(val.transform, placableParent) && (((Component)val.collider).gameObject.layer == 20 || ((Component)val.collider).tag.Contains("Stone")))
			{
				return Optionable<RaycastHit>.Some(val);
			}
			return Optionable<RaycastHit>.None;
		}
		void SpawnRoutine()
		{
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_02db: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0313: Unknown result type (might be due to invalid IL or missing references)
			//IL_0318: Unknown result type (might be due to invalid IL or missing references)
			//IL_031d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0321: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_033a: Unknown result type (might be due to invalid IL or missing references)
			//IL_032c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0398: Unknown result type (might be due to invalid IL or missing references)
			//IL_039d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0401: Unknown result type (might be due to invalid IL or missing references)
			//IL_040b: Unknown result type (might be due to invalid IL or missing references)
			//IL_041d: Unknown result type (might be due to invalid IL or missing references)
			//IL_044b: Unknown result type (might be due to invalid IL or missing references)
			//IL_044d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0244: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_024d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0252: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			//IL_0265: Unknown result type (might be due to invalid IL or missing references)
			//IL_0269: Unknown result type (might be due to invalid IL or missing references)
			//IL_026e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			LinqExtensions.ForEach<GrassChunk>((IEnumerable<GrassChunk>)((Component)this).GetComponentsInChildren<GrassChunk>(), (Action<GrassChunk>)((GrassChunk chunk) =>
			{
				Object.DestroyImmediate((Object)(object)((Component)chunk).gameObject);
			}));
			NativeList<GrassPoint> val = new NativeList<GrassPoint>(100000, AllocatorHandle.op_Implicit((Allocator)4));
			int num = Mathf.RoundToInt(((Component)this).transform.localScale.x);
			int num2 = Mathf.RoundToInt(((Component)this).transform.localScale.y);
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			for (int num3 = 0; num3 < num; num3++)
			{
				float num4 = (float)num3 / (float)num;
				if (stopwatch.ElapsedMilliseconds > 10)
				{
					stopwatch.Reset();
					stopwatch.Start();
				}
				for (int num5 = 0; num5 < num2; num5++)
				{
					float num6 = (float)num5 / (float)num2;
					Vector3 pos = ((Component)this).transform.TransformPoint(new Vector3(Mathf.Lerp(-0.5f, 0.5f, num4), Mathf.Lerp(-0.5f, 0.5f, num6), 0f));
					Optionable<RaycastHit> val2 = Raycast(pos, ((Component)this).transform.forward, 500f);
					float num7 = 0.2f;
					if (val2.IsSome)
					{
						RaycastHit value = val2.Value;
						float num8 = GetPerlin(value.point);
						RaycastHit value2 = val2.Value;
						if (num8 > num7)
						{
							num8 = math.remap(num7, 1f, 0f, 1f, num8);
							GrassPoint grassPoint = new GrassPoint
							{
								worldPos = float3.op_Implicit(value2.point),
								normal = float3.op_Implicit(value2.normal),
								scale = num8
							};
							val.Add(ref grassPoint);
						}
						int num9 = Random.Range(10, 20);
						for (int num10 = 0; num10 < num9; num10++)
						{
							Vector3 val3 = Random.insideUnitSphere * 2f;
							val2 = Raycast(value2.point + value2.normal * 4f + val3, -value2.normal, 500f);
							if (val2.IsSome)
							{
								value = val2.Value;
								float num11 = GetPerlin(value.point);
								if (num11 > num7)
								{
									num11 = math.remap(num7, 1f, 0f, 1f, num11);
									GrassPoint grassPoint = default;
									value = val2.Value;
									grassPoint.worldPos = float3.op_Implicit(value.point);
									value = val2.Value;
									grassPoint.normal = float3.op_Implicit(value.normal);
									grassPoint.scale = num11;
									val.Add(ref grassPoint);
								}
							}
						}
					}
				}
			}
			grassMaterial.EnableKeyword("PROCEDURAL_INSTANCING_ON");
			stopwatch.Reset();
			stopwatch.Start();
			Dictionary<int3, List<GrassPoint>> dictionary = new Dictionary<int3, List<GrassPoint>>();
			int num12 = 0;
			Enumerator<GrassPoint> enumerator = val.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					GrassPoint current = enumerator.Current;
					if (stopwatch.ElapsedMilliseconds > 10)
					{
						_ = (float)num12 / (float)val.Length;
						stopwatch.Reset();
						stopwatch.Start();
					}
					int3 chunkFromPosition = GrassChunking.GetChunkFromPosition(current.worldPos);
					if (!dictionary.ContainsKey(chunkFromPosition))
					{
						dictionary.Add(chunkFromPosition, new List<GrassPoint>());
					}
					dictionary[chunkFromPosition].Add(current);
					num12++;
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
			stopwatch.Reset();
			stopwatch.Start();
			int count = dictionary.Count;
			int num13 = 0;
			foreach (KeyValuePair<int3, List<GrassPoint>> item in dictionary)
			{
				int3 key = item.Key;
				if (stopwatch.ElapsedMilliseconds > 10)
				{
					_ = (float)num13 / (float)count;
					stopwatch.Reset();
					stopwatch.Start();
				}
				Debug.Log((object)$"Chunk: {key}");
				GameObject val4 = new GameObject($"Chunk {key}");
				val4.transform.position = float3.op_Implicit(float3.op_Implicit(key) * GrassChunking.CHUNK_SIZE);
				val4.AddComponent<GrassChunk>().SetData(item.Value);
				val4.transform.SetParent(((Component)this).transform);
				GrassRenderer grassRenderer = val4.AddComponent<GrassRenderer>();
				grassRenderer.grassComputeShader = grassComputeShader;
				grassRenderer.m_grassRenderMaterial = grassMaterial;
				grassRenderer.CurrentChunk = key;
				num13++;
			}
			val.Dispose();
		}
	}
}
