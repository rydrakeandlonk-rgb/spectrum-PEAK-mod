using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;
using Zorro.Core.Compute;

[ExecuteInEditMode]
public class GrassRenderer : MonoBehaviour
{
	public int3 CurrentChunk = int3.zero;

	public ComputeShader grassComputeShader;

	private ComputeKernel grassGeometryKernel;

	private ComputeBuffer GeometryBuffer;

	private ComputeBuffer ArgumentsBuffer;

	private ComputeBuffer GrassPointsBuffer;

	private const int MAX_GRASS = 10000;

	private const int DRAW_STRIDE = 148;

	private const int INDIRECT_DRAW_ARGS_STIDE = 16;

	private int[] argsBufferReset = new int[4] { 0, 1, 0, 0 };

	public Material m_grassRenderMaterial;

	private GrassDataProvider DataProvider;

	private void OnEnable()
	{
		ComputeBuffer geometryBuffer = GeometryBuffer;
		if (geometryBuffer != null)
		{
			geometryBuffer.Dispose();
		}
		ComputeBuffer argumentsBuffer = ArgumentsBuffer;
		if (argumentsBuffer != null)
		{
			argumentsBuffer.Dispose();
		}
		ComputeBuffer grassPointsBuffer = GrassPointsBuffer;
		if (grassPointsBuffer != null)
		{
			grassPointsBuffer.Dispose();
		}
		DataProvider = ((Component)this).GetComponent<GrassDataProvider>();
	}

	private void OnDisable()
	{
		ComputeBuffer geometryBuffer = GeometryBuffer;
		if (geometryBuffer != null)
		{
			geometryBuffer.Dispose();
		}
		ComputeBuffer argumentsBuffer = ArgumentsBuffer;
		if (argumentsBuffer != null)
		{
			argumentsBuffer.Dispose();
		}
		ComputeBuffer grassPointsBuffer = GrassPointsBuffer;
		if (grassPointsBuffer != null)
		{
			grassPointsBuffer.Dispose();
		}
		GeometryBuffer = null;
		ArgumentsBuffer = null;
		GrassPointsBuffer = null;
	}

	private void Render()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Expected Obj, but got Unknown
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected Obj, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected Obj, but got Unknown
		if (!Object.op_Implicit((Object)(object)DataProvider))
		{
			DataProvider = ((Component)this).GetComponent<GrassDataProvider>();
		}
		if (GrassPointsBuffer == null || DataProvider.IsDirty())
		{
			ComputeBuffer grassPointsBuffer = GrassPointsBuffer;
			if (grassPointsBuffer != null)
			{
				grassPointsBuffer.Dispose();
			}
			GrassPointsBuffer = DataProvider.GetData();
		}
		Camera val = null;
		if (Application.isPlaying)
		{
			val = MainCamera.instance.cam;
		}
		if (GrassChunking.ShouldDrawChunk(GrassChunking.GetChunkFromPosition(float3.op_Implicit(((Component)val).transform.position)), CurrentChunk))
		{
			if (GeometryBuffer == null)
			{
				GeometryBuffer = new ComputeBuffer(10000, 148, (ComputeBufferType)2);
				ArgumentsBuffer = new ComputeBuffer(1, 16, (ComputeBufferType)256);
			}
			GeometryBuffer.SetCounterValue(0u);
			ArgumentsBuffer.SetData((Array)argsBufferReset);
			grassComputeShader.SetBuffer(grassGeometryKernel.kernelID, "GeometryBuffer", GeometryBuffer);
			grassComputeShader.SetBuffer(grassGeometryKernel.kernelID, "IndirectArgsBuffer", ArgumentsBuffer);
			grassComputeShader.SetBuffer(grassGeometryKernel.kernelID, "GrassPoints", GrassPointsBuffer);
			grassComputeShader.SetFloat("_Time", Time.realtimeSinceStartup);
			grassComputeShader.SetVector("_CameraWSPos", Vector4.op_Implicit(((Component)val).transform.position));
			MaterialPropertyBlock val2 = new MaterialPropertyBlock();
			val2.SetBuffer("GeometryBuffer", GeometryBuffer);
			uint num = default;
			uint num2 = default;
			uint num3 = default;
			grassComputeShader.GetKernelThreadGroupSizes(grassGeometryKernel.kernelID, ref num, ref num2, ref num3);
			grassGeometryKernel.Dispatch(new int3(GrassPointsBuffer.count, 1, 1));
			Graphics.DrawProceduralIndirect(m_grassRenderMaterial, new Bounds(((Component)this).transform.position, Vector3.one * 500f), (MeshTopology)0, ArgumentsBuffer, 0, (Camera)null, val2, (ShadowCastingMode)0, true, 0);
		}
	}

	public GrassRenderer()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
	}
}
