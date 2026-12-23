using XsdGenerator.Xsd.Enums;

namespace XsdGenerator.Xsd.Models.XsdTypes
{
	internal class XsdComplexType : XsdTypeAbstract
	{
		public override XsdType Type => XsdType.Complex;
		public List<XsdNode> ChildElements { get; } = new List<XsdNode>();

		public XsdComplexType(string name, string value, IEnumerable<XsdNode> childElements) : base(name, value)
		{
			ChildElements.AddRange(childElements);
		}
	}
}
