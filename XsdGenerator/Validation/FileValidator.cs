using XsdGenerator.Validation;

namespace XsdGenerator.Validators
{
	internal static class FileValidator
	{
		public static ValidationResult Validate(string filePath)
		{
			FileInfo fileInfo;

			#region Error sevity section

			if (string.IsNullOrWhiteSpace(filePath))
			{
				return new ValidationResult(ValidationStatus.Error, "File path is empty.");
			}
			if (!File.Exists(filePath))
			{
				return new ValidationResult(ValidationStatus.Error, $"File does not exist: \"{filePath}\".");
			}

			fileInfo = new FileInfo(filePath);

			if (fileInfo.Length == 0)
			{
				return new ValidationResult(ValidationStatus.Error, $"File is empty.");
			}

			#endregion Error sevity section


			#region Warning sevity section

			if (fileInfo.Extension.ToLower() != ".xml")
			{
				return new ValidationResult(ValidationStatus.Warning, $"File extension is not .xml: \"{fileInfo.Extension}\".");
			}
			// TODO: Introduce a system parameter to configure the recomended file size
			if (fileInfo.Length > 100 * 1024 * 1024) // 100 MB
			{
				return new ValidationResult(ValidationStatus.Warning, $"File size is greater than 100 MB: {fileInfo.Length / (1024 * 1024)} MB.");
			}

			#endregion Warning sevity section

			return new ValidationResult(ValidationStatus.Ok);
		}
	}
}
