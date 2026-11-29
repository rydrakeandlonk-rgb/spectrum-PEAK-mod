using UnityEngine;

namespace Peak;

public class FinalCutsceneTrigger : MonoBehaviour
{
	public PeakHandler peakHandler;

	public void ContinueFinalCutscene()
	{
		peakHandler.ContinueFinalCutscene();
	}
}
