using XsdGenerator.Xsd.Enums;

namespace XsdGenerator.Xsd.Models.XsdTypes
{
	internal class XsdStringType : XsdTypeAbstract
	{
		public override XsdType Type => XsdType.String;
		public int? Length { get; }
		public int? MinLength { get; }
		public int? MaxLength { get; }
		public List<string> AllowedValues { get; } = new List<string>();

		public XsdStringType(string name, string value, int? length = null, int? minLength = null, int? maxLength = null) : base(name, value)
		{
			Length = length;
			MinLength = minLength;
			MaxLength = maxLength;
		}
	}
}
