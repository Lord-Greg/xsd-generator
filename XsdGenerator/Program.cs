using XsdGenerator.Validation;
using XsdGenerator.Validators;
using System.CommandLine;
using XsdGenerator.XmlProcesing;

string filePath = string.Empty;

#region Command line arguments parsing

RootCommand rootCommand = new RootCommand("XSD Generator");

var fileOption = new Option<string>("--file", "-f")
{
	Description = "Path to the XML file to be converted to XSD.",
	Required = true
};

rootCommand.Options.Add(fileOption);

rootCommand.SetAction(parseResult =>
{
	filePath = parseResult.GetValue(fileOption)!;
});

rootCommand.Parse(args).Invoke();

#endregion Command line arguments parsing

#region Validation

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

#endregion Validation

#region Preocessing

var xmlProcessor = new XmlProcessor(filePath);
var processingSuccess = xmlProcessor.Process();

Console.WriteLine(processingSuccess ? "XML processing completed successfully." : "XML processing failed.");

#endregion Preocessing
