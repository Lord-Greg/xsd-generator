using XsdGenerator.Xsd.Enums;
using XsdGenerator.Xsd.Interfaces;

namespace XsdGenerator.Xsd.Models.XsdTypes
{
	internal class XsdComplexType : XsdTypeAbstract
	{
		public override XsdType Type => XsdType.Complex;
		public List<IXsdType> ChildrenElements { get; } = new List<IXsdType>();

		public XsdComplexType(string name, string value, IEnumerable<IXsdType> childrenElements) : base(name, value)
		{
			ChildrenElements.AddRange(childrenElements);
		}
	}
}
