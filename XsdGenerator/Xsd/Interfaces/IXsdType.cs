using System.ComponentModel;
using XsdGenerator.Xsd.Enums;

namespace XsdGenerator.Xsd.Interfaces
{
	internal interface IXsdType
	{
		public string Name { get; }
		[Obsolete("This property is for debugging purposes only.")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string Value { get; }
		public XsdType Type { get; }
	}
}
