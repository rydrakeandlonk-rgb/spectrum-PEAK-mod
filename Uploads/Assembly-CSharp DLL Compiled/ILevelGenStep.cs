using System.Collections;

public interface ILevelGenStep
{
	IEnumerator Execute();

	void ExecuteImmediately();

	void Clear();
}
