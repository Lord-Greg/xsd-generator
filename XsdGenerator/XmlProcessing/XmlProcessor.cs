using System.Xml;
using XsdGenerator.Xsd;
using XsdGenerator.Xsd.Models;

namespace XsdGenerator.XmlProcesing
{
	internal class XmlProcessor
	{
		public string FilePath { get; }

		public XmlProcessor(string filePath)
		{
			FilePath = filePath;
		}

		public bool Process()
		{
			var xmlReaderSettings = new XmlReaderSettings
			{
				IgnoreWhitespace = true,
				DtdProcessing = DtdProcessing.Ignore
			};

			using var xmlReader = XmlReader.Create(FilePath, xmlReaderSettings);
			var _rootNodeBuilder = new XsdNodeBuilder("root"); // Placeholder root node, will be replaced with the actual root element of the XML document.

			do
			{
				ProcessNode(xmlReader, _rootNodeBuilder);
			}
			while (xmlReader.Read());

			XsdNode rootNode = _rootNodeBuilder.Build();

			// Valid XML document should always have exact one root element, but in practise, we often have different structure.
			// In a case of that, we must add (leave) artificial root node, for XSD's sake.
			if(rootNode.Name == "root" && rootNode.Children?.Count == 1)
			{
				// Remove the artificial root node and use the actual root element of the XML document.
				rootNode = rootNode.Children[0];
			}

			// Some simple returning value, for now
			return true;
		}

		private void ProcessNode(XmlReader xmlReader, XsdNodeBuilder parentNodeBuilder)
		{
			bool reachedEndOfNode = false;

			while (!reachedEndOfNode && xmlReader.Read())
			{
				switch (xmlReader.NodeType)
				{
					case XmlNodeType.Element:
						{
							XsdNodeBuilder currentNodeBuilder = new XsdNodeBuilder(xmlReader.Name);
							if (xmlReader.HasAttributes)
							{
								while (xmlReader.MoveToNextAttribute())
								{
									currentNodeBuilder.AddAttribute(xmlReader.Name, xmlReader.Value);
								}
								xmlReader.MoveToElement(); // Move back to the element node.
							}

							ProcessNode(xmlReader, currentNodeBuilder);
							parentNodeBuilder.AddChild(currentNodeBuilder.Build());

							break;
						}

					case XmlNodeType.Text:
						parentNodeBuilder.WithValue(xmlReader.Value);
						break;
					case XmlNodeType.EndElement:
						reachedEndOfNode = true;
						return;
				}
			}
		}
	}
}
