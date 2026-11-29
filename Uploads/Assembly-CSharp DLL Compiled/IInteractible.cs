using UnityEngine;

public interface IInteractible
{
	bool IsInteractible(Character interactor);

	void Interact(Character interactor);

	void HoverEnter();

	void HoverExit();

	Vector3 Center();

	Transform GetTransform();

	string GetInteractionText();

	string GetName();
}
