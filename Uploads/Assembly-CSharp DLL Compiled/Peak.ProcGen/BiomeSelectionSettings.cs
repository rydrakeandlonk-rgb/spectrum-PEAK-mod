using System.Collections.Generic;
using UnityEngine;

namespace Peak.ProcGen;

[CreateAssetMenu(menuName = "Peak/BiomeSelector")]
public class BiomeSelectionSettings : ScriptableObject
{
	public List<BiomeSelection> Settings = new List<BiomeSelection>();
}
