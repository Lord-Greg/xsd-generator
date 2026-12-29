using System.Buffers;
using XsdGenerator.Configuration;

namespace XsdGenerator.Xsd.Helpers
{
	internal class StringHelper
	{
		/*
		 * Here are some researches' results about characters used by different datatypes in XML, and characters' frequency in english texts:
		 * In further analysis, we'll ignore datatypes like hexbinary, uri, etc., and treat them all as casual strings, because they're too uncommon and can be easily transformed to their true datatype at later point.
		 * Also, term "special characters" is limited to characters on common (latin) keyboard, as the other character are extremely uncommon.
		 *
		 * All characters used by common datatypes other than string (logical, numeric, time, etc) are:
		 * * Lowercases: a e f l r s t u
		 * * Uppercases: D E F H I M N P S T Y Z
		 * * Special characters: + - . :
		 * * Numerics: 0 1 2 3 4 5 6 7 8 9
		 *
		 * So characters unique to string datatype are:
		 * * Lowercases: b c d g h i j k m n o p q v w x y z
		 * * Uppercases: A B C G J K L O Q R U V W X
		 * * Special characters: ! " # $ % & ' ( ) * , / ; < = > ? @ [ \ ] ^ _ ` { | } ~
		 *
		 * We can also check a statistics of frequency, which character apper in english-language texts. If we order our string-unique character by that frequency (in descending order), we'll get:
		 * n i o d h c m p g y b w , v k C A x B " ' R U q L G J O W j z / > K ) ( V Q X ; ? ^ & [ ] ! $ * ~ _ @ { # % \ ` | }
		 */

		private static readonly Dictionary<char, decimal> _stringUniqueCharactersUsageFrequency = new Dictionary<char, decimal> {
			{ 'n', 5.5037m },
			{ 'i', 5.4806m },
			{ 'o', 5.4190m },
			{ 'd', 3.1889m },
			{ 'h', 2.6192m },
			{ 'c', 2.5003m },
			{ 'm', 1.8140m },
			{ 'p', 1.7362m },
			{ 'g', 1.2805m },
			{ 'y', 1.0894m },
			{ 'b', 1.0346m },
			{ 'w', 0.9566m },
			{ ',', 0.8634m },
			{ 'v', 0.7819m },
			{ 'k', 0.4946m },
			{ 'C', 0.2987m },
			{ 'A', 0.2477m },
			{ 'x', 0.2306m },
			{ 'B', 0.1739m },
			{ '"', 0.1575m },
			{ '\'', 0.1508m },
			{ 'R', 0.1104m },
			{ 'U', 0.1043m },
			{ 'q', 0.1009m },
			{ 'L', 0.1004m },
			{ 'G', 0.0931m },
			{ 'J', 0.0881m },
			{ 'O', 0.0821m },
			{ 'W', 0.0805m },
			{ 'j', 0.0618m },
			{ 'z', 0.0576m },
			{ '/', 0.0520m },
			{ ' ', 0.0441m },
			{ '>', 0.0440m },
			{ 'K', 0.0381m },
			{ ')', 0.0331m },
			{ '(', 0.0331m },
			{ 'V', 0.0256m },
			{ 'Q', 0.0100m },
			{ 'X', 0.0066m },
			{ ';', 0.000742m },
			{ '?', 0.000463m },
			{ '^', 0.000222m },
			{ '&', 0.000203m },
			{ '[', 0.000070m },
			{ ']', 0.000063m },
			{ '!', 0.000051m },
			{ '$', 0.000051m },
			{ '*', 0.000044m },
			{ '~', 0.000019m },
			{ '_', 0.000013m },
			{ '@', 0.000006m },
			{ '{', 0.000006m },
			{ '#', 0.0000001m },
			{ '%', 0.0000001m },
			{ '\\', 0.0000001m },
			{ '`', 0.0000001m },
			{ '|', 0.0000001m },
			{ '}', 0.0000001m  }
		};
		private static readonly SearchValues<char> _stringUniqueCharacters = SearchValues.Create(_stringUniqueCharactersUsageFrequency
			.Where(el => el.Value >= AppSettings.Performance.MinCharacterUsageFrequencyInStringChecking)
			.OrderByDescending(el => el.Value)
			.Select(el => el.Key)
			.ToArray()
		);

		public bool IsDefinitelyString(string value)
		{
			if (value.Length > AppSettings.DataPrecision.MaxNonStringValueLength)
			{
				return true;
			}

			int charactersToCheck = Math.Min(value.Length, AppSettings.Performance.MaxCharactersToCheckInStringChecking);
			
			for (int i = 0; i < charactersToCheck; i++)
			{
				if (_stringUniqueCharacters.Contains(value[i]))
				{
					return true;
				}
			}

			return false;
		}
	}
}
