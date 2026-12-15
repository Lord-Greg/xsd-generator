using XsdGenerator.Validation;

namespace XsdGenerator.Validators
{
	internal static class FileValidator
	{
		public static ValidationResult Validate(string filePath)
		{
			// TODO: Implement validation logic here

			return new ValidationResult(ValidationStatus.Ok);
		}
	}
}
