using XsdGenerator.Xsd.Models;

namespace XsdGenerator.Xsd
{
	internal sealed class XsdNodeBuilder
	{
		private readonly string _name;
		private readonly Dictionary<string, string> _attributes = new();
		private readonly List<XsdNode> _children = new();
		private string? _value;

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
			var node = new XsdNode(_name, _value);

			foreach (var attribute in _attributes)
			{
				node.Attributes.Add(attribute.Key, attribute.Value);
			}

			node.Children.AddRange(_children);
			return node;
		}
	}
}
