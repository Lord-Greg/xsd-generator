using XsdGenerator.Validation;
using XsdGenerator.Validators;

string filePath = args[0];

var validationResult = FileValidator.Validate(filePath);

switch (validationResult.ValidationStatus)
{
	case ValidationStatus.Ok:
		Console.WriteLine("File is valid.");
		break;
	case ValidationStatus.Warning:
		Console.WriteLine("File is valid with warnings:");
		Console.WriteLine($"Warning: {validationResult.Message}");
		Console.WriteLine("Do you want to continue? (y/n)");

		var input = Console.ReadLine();
		if (!new[] { "y", "yes" }.Contains(input?.ToLower()))
		{
			return;
		}
		break;
	case ValidationStatus.Error:
		Console.WriteLine("File is invalid.");
		Console.WriteLine($"Error: {validationResult.Message}");
		return;
}

// TODO: Begin generating XSD file here
