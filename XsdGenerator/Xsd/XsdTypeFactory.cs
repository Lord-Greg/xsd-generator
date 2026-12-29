using System.Globalization;
using XsdGenerator.Configuration;
using XsdGenerator.Xsd.Enums;
using XsdGenerator.Xsd.Helpers;
using XsdGenerator.Xsd.Interfaces;
using XsdGenerator.Xsd.Models;
using XsdGenerator.Xsd.Models.XsdTypes;

namespace XsdGenerator.Xsd
{
	internal class XsdTypeFactory
	{
		private static readonly string[] _dateTimeFormats = [.. AppSettings.DataFormat.DateTimeFormats];
		private static readonly string[] _dateFormat = [.. AppSettings.DataFormat.DateFormat];
		private static readonly string[] _timeFormat = [.. AppSettings.DataFormat.TimeFormat];
		private readonly StringHelper _stringHelper = new StringHelper();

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

			// TODO: Refactor
			if (childElements != null && childElements.Any())
			{
				return XsdType.Complex;
			}
			else if (string.IsNullOrWhiteSpace(nodeValue))
			{
				return XsdType.Undetermined;
			}
			else if (_stringHelper.IsDefinitelyString(nodeValue))
			{
				return XsdType.String;
			}
			else if(IsBoolean(nodeValue))
			{
				return XsdType.Boolean;
			}
			else if (IsDecimal(nodeValue))
			{
				return XsdType.Decimal;
			}
			else if (IsInteger(nodeValue))
			{
				return XsdType.Integer;
			}
			else if (IsLong(nodeValue))
			{
				return XsdType.Long;
			}
			else if (IsDateTime(nodeValue))
			{
				return XsdType.DateTime;
			}
			else if(IsDate(nodeValue))
			{
				return XsdType.Date;
			}
			else if(IsTime(nodeValue))
			{
				return XsdType.Time;
			}
			else
			{
				return XsdType.String;
			}
		}

		// TODO: Support edge cases, eg "INF", "NaN", etc.
		private bool IsBoolean(string nodeValue)
		{
			return nodeValue.Length <= AppSettings.DataPrecision.BooleanMaxLength && (nodeValue == "true" || nodeValue == "false" || nodeValue == "1" || nodeValue == "0");
		}
		private bool IsDecimal(string nodeValue)
		{
			return nodeValue.Length <= AppSettings.DataPrecision.DecimalMaxLength && nodeValue.Contains('.') && decimal.TryParse(nodeValue, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out _);
		}

		private bool IsInteger(string nodeValue)
		{
			return nodeValue.Length <= AppSettings.DataPrecision.IntegerMaxLength && int.TryParse(nodeValue, out _);
		}
		private bool IsLong(string nodeValue)
		{
			return nodeValue.Length <= AppSettings.DataPrecision.LongMaxLength && long.TryParse(nodeValue, out _);
		}
		private bool IsDateTime(string nodeValue)
		{
			return nodeValue.Length >= AppSettings.DataPrecision.DateTimeMinLength && nodeValue.Length <= AppSettings.DataPrecision.DateTimeMaxLength 
				&& nodeValue.Contains('T')
				&& DateTime.TryParseExact(nodeValue, _dateTimeFormats, DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None, out _);
		}
		private bool IsDate(string nodeValue)
		{
			return nodeValue.Length >= AppSettings.DataPrecision.DateFormatMinLength && nodeValue.Length <= AppSettings.DataPrecision.DateFormatMaxLength
				&& nodeValue.Contains('-')
				&& DateTime.TryParseExact(nodeValue, _dateFormat, DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None, out _);
		}
		private bool IsTime(string nodeValue)
		{
			return nodeValue.Length >= AppSettings.DataPrecision.TimeFormatMinLength && nodeValue.Length <= AppSettings.DataPrecision.TimeFormatMaxLength
				&& nodeValue.Contains(':')
				&& DateTime.TryParseExact(nodeValue, _timeFormat, DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None, out _);
		}
	}
}
