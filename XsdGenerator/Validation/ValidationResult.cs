namespace XsdGenerator.Validation
{
	internal class ValidationResult
	{
		public ValidationStatus ValidationStatus { get; }
		public string? Message { get; }

		public ValidationResult(ValidationStatus validationStatus, string? message = null)
		{
			ValidationStatus = validationStatus;
			Message = message;
		}
	}
}
