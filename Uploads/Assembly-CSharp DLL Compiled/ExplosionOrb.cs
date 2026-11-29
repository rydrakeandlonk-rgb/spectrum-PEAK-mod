using UnityEngine;

internal readonly struct ExplosionOrb(Vector3 pos, Vector3 dir, float delay = 0f, float size = 1f, float speed = 1f)
{
	public readonly Vector3 position = pos;

	public readonly Vector3 direction = dir;

	public readonly float delay = delay;

	public readonly float size = size;

	public readonly float speed = speed;
}
