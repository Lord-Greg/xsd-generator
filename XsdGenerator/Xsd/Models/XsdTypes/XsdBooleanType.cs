using XsdGenerator.Xsd.Enums;

namespace XsdGenerator.Xsd.Models.XsdTypes
{
	internal class XsdBooleanType : XsdTypeAbstract
	{
		public override XsdType Type => XsdType.Boolean;

		public XsdBooleanType(string name, string value) : base(name, value)
		{
		}
	}
}
