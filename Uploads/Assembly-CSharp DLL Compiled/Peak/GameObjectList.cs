using UnityEngine;

namespace Peak;

[CreateAssetMenu(fileName = "GameObjectList", menuName = "Scriptable Objects/GameObjectList")]
public class GameObjectList : ScriptableObject
{
	public GameObject[] gameObjects;
}
