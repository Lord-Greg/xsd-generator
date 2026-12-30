using XsdGenerator.Xsd.Models;

namespace XsdGenerator.Xsd
{
	internal sealed class XsdNodeBuilder
	{
		private readonly string _name;
		private readonly Dictionary<string, string> _attributes = new Dictionary<string, string>();
		private readonly List<XsdNode> _children = new List<XsdNode>();
		private string? _value;
		private readonly XsdTypeFactory _typeFactory = new XsdTypeFactory();

		public XsdNodeBuilder(string name)
		{
			ArgumentException.ThrowIfNullOrWhiteSpace(name);
			_name = name;
		}

		public XsdNodeBuilder WithValue(string? value)
		{
			_value = value;
			return this;
		}

		public XsdNodeBuilder AddAttribute(string name, string value)
		{
			ArgumentException.ThrowIfNullOrWhiteSpace(name);
			ArgumentNullException.ThrowIfNull(value);
			_attributes.Add(name, value);
			return this;
		}

		public XsdNodeBuilder AddChild(XsdNode child)
		{
			ArgumentNullException.ThrowIfNull(child);
			_children.Add(child);
			return this;
		}

		public XsdNode Build()
		{
			var type = _typeFactory.CreateXsdType(_name, _value, _children);
			var node = new XsdNode(_name, type);

			foreach (var attribute in _attributes)
			{
				node.Attributes.Add(attribute.Key, _typeFactory.CreateXsdType(attribute.Key, attribute.Value));
			}

			return node;
		}
	}
}
