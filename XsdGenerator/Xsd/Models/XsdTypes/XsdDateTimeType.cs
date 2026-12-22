using XsdGenerator.Xsd.Enums;

namespace XsdGenerator.Xsd.Models.XsdTypes
{
	internal class XsdDateTimeType : XsdTypeAbstract
	{
		public override XsdType Type => XsdType.DateTime;

		public XsdDateTimeType(string name, string value) : base(name, value)
		{
		}
	}
}
