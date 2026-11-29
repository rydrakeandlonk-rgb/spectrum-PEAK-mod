public interface IInteractibleConstant : IInteractible
{
	bool holdOnFinish { get; }

	bool IsConstantlyInteractable(Character interactor);

	float GetInteractTime(Character interactor);

	void Interact_CastFinished(Character interactor);

	void CancelCast(Character interactor);

	void ReleaseInteract(Character interactor);
}
