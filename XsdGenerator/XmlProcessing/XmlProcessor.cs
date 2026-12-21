using System.Xml;
using XsdGenerator.Xsd;
using XsdGenerator.Xsd.Models;

namespace XsdGenerator.XmlProcesing
{
	internal class XmlProcessor
	{
		public string FilePath { get; }

		private XsdNodeBuilder _rootNodeBuilder { get; set; }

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
			_rootNodeBuilder = new XsdNodeBuilder("root"); // Placeholder root node, will be replaced with the actual root element of the XML document.

			do
			{
				ProcessNode(xmlReader, _rootNodeBuilder);
			}
			while (xmlReader.Read());

			XsdNode rootNode = _rootNodeBuilder.Build();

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
