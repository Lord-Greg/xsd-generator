using XsdGenerator.Xsd.Enums;

namespace XsdGenerator.Xsd.Models.XsdTypes
{
	internal class XsdIntegerType : XsdTypeAbstract
	{
		public override XsdType Type => XsdType.Integer;
		public int? MinValue { get; }
		public int? MaxValue { get; }
		public int? TotalDigits { get; }
		
		public XsdIntegerType(string name, string value, int? minValue = null, int? maxValue = null, int? totalDigits = null) : base(name, value)
		{
			MinValue = minValue;
			MaxValue = maxValue;
			TotalDigits = totalDigits;
		}
	}
}
