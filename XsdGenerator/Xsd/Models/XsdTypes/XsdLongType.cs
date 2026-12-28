using XsdGenerator.Xsd.Enums;

namespace XsdGenerator.Xsd.Models.XsdTypes
{
	internal class XsdLongType : XsdTypeAbstract
	{
		public override XsdType Type => XsdType.Long;
		public long? MinValue { get; }
		public long? MaxValue { get; }
		public int? TotalDigits { get; }
		
		public XsdLongType(string name, string value, long? minValue = null, long? maxValue = null, int? totalDigits = null) : base(name, value)
		{
			MinValue = minValue;
			MaxValue = maxValue;
			TotalDigits = totalDigits;
		}
	}
}
