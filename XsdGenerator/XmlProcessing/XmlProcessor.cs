using System.Xml;
using XsdGenerator.Xsd;
using XsdGenerator.Xsd.Models;

namespace XsdGenerator.XmlProcesing
{
	internal class XmlProcessor
	{
		public string FilePath { get; }

		private XsdNode _rootNode { get; set; }

		public XmlProcessor(string filePath)
		{
			FilePath = filePath;
		}

		public bool Process()
		{
			using var xmlReader = XmlReader.Create(FilePath);
			_rootNode = new XsdNode("root"); // Placeholder root node, will be replaced with the actual root element of the XML document.

			while (xmlReader.Read())
			{
				ProccessNode(xmlReader, _rootNode);
			}

			// Some simple returning value, for now
			return true;
		}

		private void ProccessNode(XmlReader xmlReader, XsdNode parentNode)
		{
			XsdNodeBuilder nodeBuilder = new XsdNodeBuilder(xmlReader.Name);

			if (xmlReader.NodeType == XmlNodeType.Element)
			{
				if (xmlReader.HasAttributes)
				{
					while (xmlReader.MoveToNextAttribute())
					{
						nodeBuilder.AddAttribute(xmlReader.Name, xmlReader.Value);
					}
					xmlReader.MoveToElement(); // Move back to the element node.
				}
			}
			else if (xmlReader.NodeType == XmlNodeType.Text)
			{
				nodeBuilder.WithValue(xmlReader.Value);
			}
			else if (xmlReader.NodeType == XmlNodeType.EndElement)
			{
				XsdNode node = nodeBuilder.Build();
				parentNode.Children.Add(node);
			}

			// TODO: Childrens proccessing
		}
	}
}
