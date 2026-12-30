using XsdGenerator.Xsd.Enums;

namespace XsdGenerator.Xsd.Models.XsdTypes
{
	internal class XsdDateType : XsdTypeAbstract
	{
		public override XsdType Type => XsdType.Date;

		public XsdDateType(string name, string value) : base(name, value)
		{
		}
	}
}
