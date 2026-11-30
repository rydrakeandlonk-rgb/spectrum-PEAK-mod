using UnityEngine;
using UnityEngine.Audio;
using Zorro.Core;

[CreateAssetMenu(fileName = "StaticReferences", menuName = "Peak/StaticReferences")]
public class StaticReferences : SingletonAsset<StaticReferences>
{
	public AudioMixerGroup masterMixerGroup;
}
