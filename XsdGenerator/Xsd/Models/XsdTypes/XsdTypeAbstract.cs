using System.ComponentModel;
using XsdGenerator.Xsd.Enums;
using XsdGenerator.Xsd.Interfaces;

namespace XsdGenerator.Xsd.Models.XsdTypes
{
	internal abstract class XsdTypeAbstract : IXsdType
	{
		public string Name { get; }
		[Obsolete("This property is for debugging purposes only.")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string Value { get; }
		public abstract XsdType Type { get; }

		public XsdTypeAbstract(string name, string value)
		{
			Name = name;
#if DEBUG
#pragma warning disable CS0618 // Type or member is obsolete
			Value = value;
#pragma warning restore CS0618 // Type or member is obsolete
#endif
		}
	}
}
