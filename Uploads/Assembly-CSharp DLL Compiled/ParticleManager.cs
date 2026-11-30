using System.Collections.Generic;
using UnityEngine;

public class ParticleManager : MonoBehaviour
{
	public static ParticleManager instance;

	public List<ParticleCuller> particles = new List<ParticleCuller>();

	private int currentIndex;

	private const int particlesPerFrame = 3;

	private void Awake()
	{
		instance = this;
	}

	private void Update()
	{
		if (particles.Count != 0)
		{
			for (int i = 0; i < 3; i++)
			{
				particles[currentIndex].Scan();
				currentIndex = (currentIndex + 1) % particles.Count;
			}
		}
	}

	public void Register(ParticleCuller particle)
	{
		if (!particles.Contains(particle))
		{
			particles.Add(particle);
		}
	}

	public void Unregister(ParticleCuller particle)
	{
		particles.Remove(particle);
		if (currentIndex >= particles.Count)
		{
			currentIndex = 0;
		}
	}
}
