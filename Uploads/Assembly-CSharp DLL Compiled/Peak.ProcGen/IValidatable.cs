namespace Peak.ProcGen;

public interface IValidatable
{
	ValidationState ValidationState { get; }

	ValidationState DoValidation();
}
