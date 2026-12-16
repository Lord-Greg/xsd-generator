using System.Xml;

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
			using var xmlReader = XmlReader.Create(FilePath);
			
			// Some simple returning value, for now
			return true;
		}
	}
}
