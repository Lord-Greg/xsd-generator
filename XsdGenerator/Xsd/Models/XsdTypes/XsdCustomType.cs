using XsdGenerator.Xsd.Enums;
using XsdGenerator.Xsd.Interfaces;

namespace XsdGenerator.Xsd.Models.XsdTypes
{
	// TODO: Rethink, if XsdNode class, isn't actually enough for the job.
	internal class XsdCustomType : XsdTypeAbstract
	{
		public override XsdType Type => XsdType.Custom;
		public List<IXsdType> Attributes { get; } = new List<IXsdType>();
		public List<IXsdType> ChildElements { get; } = new List<IXsdType>();

		public XsdCustomType(XsdNode xsdNode) : base(xsdNode.Name, string.Empty)
		{
			if(xsdNode.Type.Type != XsdType.Complex)
			{
				throw new ArgumentException($"XsdCustomType can only be created from a complex XsdNode. Provided node type: {xsdNode.Type.Type}");
			}

			foreach (var attribute in xsdNode.Attributes)
			{
				Attributes.Add(attribute.Value);
			}

			foreach (var childNode in xsdNode.Children!)
			{
				ChildElements.Add(childNode.Type);
			}
		}
	}
}
