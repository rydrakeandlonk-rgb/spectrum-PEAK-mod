public class Action_OverrideCamera : ItemAction
{
	public CameraOverride cameraOverride;

	public override void RunAction()
	{
		MainCamera.instance.SetCameraOverride(cameraOverride);
	}
}
