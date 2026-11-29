using Unity.Mathematics;
using UnityEngine;

public static class GrassChunking
{
	public static readonly float CHUNK_SIZE = 35f;

	public static readonly float CHUNK_SIZE_INV = 1f / CHUNK_SIZE;

	public static int3 GetChunkFromPosition(float3 p)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		int num = Mathf.FloorToInt(p.x * CHUNK_SIZE_INV);
		int num2 = Mathf.FloorToInt(p.y * CHUNK_SIZE_INV);
		int num3 = Mathf.FloorToInt(p.z * CHUNK_SIZE_INV);
		return new int3(num, num2, num3);
	}

	public static bool ShouldDrawChunk(int3 cameraChunk, int3 renderChunk)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (Mathf.Abs(cameraChunk.x - renderChunk.x) > 1)
		{
			return false;
		}
		if (Mathf.Abs(cameraChunk.y - renderChunk.y) > 1)
		{
			return false;
		}
		if (Mathf.Abs(cameraChunk.z - renderChunk.z) > 1)
		{
			return false;
		}
		return true;
	}
}
