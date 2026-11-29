using UnityEngine;
using Zorro.Core;

public class GoToAirport : MonoBehaviour
{
	public void GoFromMainMenu()
	{
		RetrievableResourceSingleton<LoadingScreenHandler>.Instance.Load(LoadingScreen.LoadingScreenType.Plane, null, RetrievableResourceSingleton<LoadingScreenHandler>.Instance.LoadSceneProcess("Airport", networked: false, yieldForCharacterSpawn: true));
	}
}
