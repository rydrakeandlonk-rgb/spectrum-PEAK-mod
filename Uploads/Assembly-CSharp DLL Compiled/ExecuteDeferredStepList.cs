using System.Collections.Generic;

public struct ExecuteDeferredStepList(List<IDeferredStep> steps) : IDeferredStep
{
	private List<IDeferredStep> _steps = steps;

	public void DeferredGo()
	{
		foreach (IDeferredStep step in _steps)
		{
			step.DeferredGo();
		}
	}
}
