using XsdGenerator.Xsd.Enums;

namespace XsdGenerator.Xsd.Models.XsdTypes
{
	internal class XsdDecimalType : XsdTypeAbstract
	{
		public override XsdType Type => XsdType.Decimal;
		public decimal? MinValue { get; }
		public decimal? MaxValue { get; }
		public int? FractionDigits { get; }
		public int? TotalDigits { get; }


		public XsdDecimalType(string name, string value, decimal? minValue = null, decimal? maxValue = null, int? fractionDigits = null, int? totalDigits = null) : base(name, value)
		{
			MinValue = minValue;
			MaxValue = maxValue;
			FractionDigits = fractionDigits;
			TotalDigits = totalDigits;
		}
	}
}
