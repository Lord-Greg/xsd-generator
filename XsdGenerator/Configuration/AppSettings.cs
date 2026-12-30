using System.Collections.Immutable;

namespace XsdGenerator.Configuration
{
	public static class AppSettings
	{
		public static class DataFormat
		{
			/// <see cref="System.Xml.XmlConvert.CreateAllDateTimeFormats()"/>
			public static readonly ImmutableArray<string> DateTimeFormats = [
				"yyyy-MM-ddTHH:mm:ss.FFFFFFFzzzzzz",
				"yyyy-MM-ddTHH:mm:ss.FFFFFFF",
				"yyyy-MM-ddTHH:mm:ss.FFFFFFFZ"
			];
			/// <see cref="System.Xml.XmlConvert.CreateAllDateTimeFormats()"/>
			public static readonly ImmutableArray<string> DateFormat = [
				"yyyy-MM-dd",
				"yyyy-MM-ddZ",
				"yyyy-MM-ddzzzzzz",
			];
			/// <see cref="System.Xml.XmlConvert.CreateAllDateTimeFormats()"/>
			public static readonly ImmutableArray<string> TimeFormat = [
				"HH:mm:ss.FFFFFFF",
				"HH:mm:ss.FFFFFFFZ",
				"HH:mm:ss.FFFFFFFzzzzzz",
			];
		}

		public static class DataPrecision
		{
			public const int BooleanMaxLength = 5;
			public const int IntegerMaxLength = 11;
			public const int LongMaxLength = 20;
			public const int DecimalMaxIntegerDigits = 20;
			/// <remarks>
			/// https://www.w3.org/TR/xmlschema-2/#decimal - 18 is minimum.
			/// </remarks>
			public const int DecimalMaxFractionalDigits = 18;
			public const int DecimalMaxLength = DecimalMaxIntegerDigits + DecimalMaxFractionalDigits + 1;
			public static readonly int DateTimeMinLength = 19;
			public static readonly int DateTimeMaxLength = DataFormat.DateTimeFormats.Max(el => el.Length);
			public static readonly int DateFormatMinLength = 10;
			public static readonly int DateFormatMaxLength = DataFormat.DateFormat.Max(el => el.Length);
			public static readonly int TimeFormatMinLength = 8;
			public static readonly int TimeFormatMaxLength = DataFormat.TimeFormat.Max(el => el.Length);
			public static readonly int MaxNonStringValueLength = new int[] {
				BooleanMaxLength, IntegerMaxLength, LongMaxLength, DecimalMaxLength, DateTimeMaxLength, DateFormatMaxLength, TimeFormatMaxLength
			}.Max();
		}

		public static class Performance
		{
			/// <summary>
			/// Minimum frequency of usage of a character in configured language's texts. Values with lower usage frequency will be ignored in string checking logic.
			/// </summary>
			public const decimal MinCharacterUsageFrequencyInStringChecking = 0.01m;
			/// <summary>
			/// Maximum number of characters, which will be checked in string checking logic. If a string has more characters than this limit, only first N characters will be checked.
			/// </summary>
			public const int MaxCharactersToCheckInStringChecking = 10;
		}
	}
}
