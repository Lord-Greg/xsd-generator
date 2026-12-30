using XsdGenerator.Xsd.Interfaces;
using XsdGenerator.Xsd.Models.XsdTypes;

namespace XsdGenerator.Xsd.Models
{
	internal class XsdNode
	{
		// TODO: Add some id-like property for easier node referencing and processing
		public string Name { get; }
		public IXsdType Type { get; }
		// TODO: More advanced structure for Attributes (datatype, nullable, etc)
		public Dictionary<string, IXsdType> Attributes { get; } = new Dictionary<string, IXsdType>();
		public List<XsdNode>? Children => (Type as XsdComplexType)?.ChildElements;

		public XsdNode(string name, IXsdType type)
		{
			Name = name;
			Type = type;
		}
	}
}
