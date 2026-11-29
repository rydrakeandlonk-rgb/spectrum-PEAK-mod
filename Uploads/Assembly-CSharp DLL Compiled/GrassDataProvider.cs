using UnityEngine;

public abstract class GrassDataProvider : MonoBehaviour
{
	public abstract bool IsDirty();

	public abstract ComputeBuffer GetData();
}
