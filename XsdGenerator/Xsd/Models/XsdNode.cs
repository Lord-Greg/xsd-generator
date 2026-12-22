namespace XsdGenerator.Xsd.Models
{
	internal class XsdNode
	{
		// TODO: Add some id-like property for easier node referencing and processing
		public string Name { get; }
		public string? Value { get; }
		// TODO: More advanced structure for Attributes (datatype, nullable, etc)
		public Dictionary<string, string> Attributes { get; } = new Dictionary<string, string>();
		// TODO: Children as simple datatype (like hash or xpath) for more performant proccessing
		public List<XsdNode> Children { get; } = new List<XsdNode>();

		public XsdNode(string name, string? value = null)
		{
			Name = name;
			Value = value;
		}
	}
}
