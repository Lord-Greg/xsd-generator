using XsdGenerator.Xsd.Enums;

namespace XsdGenerator.Xsd.Models.XsdTypes
{
	internal class XsdTimeType : XsdTypeAbstract
	{
		public override XsdType Type => XsdType.Time;

		public XsdTimeType(string name, string value) : base(name, value)
		{
		}
	}
}
