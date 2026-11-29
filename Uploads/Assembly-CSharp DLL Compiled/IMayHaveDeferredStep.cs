public interface IMayHaveDeferredStep
{
	DeferredStepTiming DeferredTiming { get; }

	IDeferredStep ConstructDeferred(IMayHaveDeferredStep source);
}
