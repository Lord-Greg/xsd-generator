using XsdGenerator.Xsd.Enums;
using XsdGenerator.Xsd.Interfaces;
using XsdGenerator.Xsd.Models;
using XsdGenerator.Xsd.Models.XsdTypes;

namespace XsdGenerator.Xsd
{
	internal class XsdTypeFactory
	{
		public IXsdType CreateXsdType(string nodeName, string? nodeValue, IEnumerable<XsdNode>? childElements = null)
		{
			var type = DetermineXsdType(nodeValue, childElements);

			switch (type)
			{
				case XsdType.Undetermined:
					return new XsdStringType(nodeName, nodeValue);
				case XsdType.String:
					return new XsdStringType(nodeName, nodeValue);
				case XsdType.DateTime:
					return new XsdDateTimeType(nodeName, nodeValue);
				case XsdType.Date:
					return new XsdDateType(nodeName, nodeValue);
				case XsdType.Time:
					return new XsdTimeType(nodeName, nodeValue);
				case XsdType.Decimal:
					return new XsdDecimalType(nodeName, nodeValue);
				case XsdType.Integer:
					return new XsdIntegerType(nodeName, nodeValue);
				case XsdType.Boolean:
					return new XsdBooleanType(nodeName, nodeValue);
				case XsdType.Complex:
					return new XsdComplexType(nodeName, nodeValue, childElements);
				default:
					throw new ArgumentException($"Unsupported XSD type: {type}");
			}
		}

		private XsdType DetermineXsdType(string? nodeValue, IEnumerable<XsdNode>? childElements = null)
		{
			// TODO: Implement as strategy?

			// TODO: Implement advanced and efficient logic to determine each type.
			if (childElements != null && childElements.Any())
			{
				return XsdType.Complex;
			}
			else if (string.IsNullOrWhiteSpace(nodeValue))
			{
				return XsdType.Undetermined;
			}
			else if (nodeValue.Length > 11) // Max length of a 32-bit integer is 10 digits, plus one for negative sign.
			{
				return XsdType.String;
			}
			else
			{
				return XsdType.Integer;
			}
		}
	}
}
