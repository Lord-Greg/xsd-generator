namespace XsdGenerator.Xsd.Enums
{
	/// <remarks>
	/// The lower value, the worse (more general) a type is.
	/// </remarks>
	internal enum XsdType
	{
		Undetermined = 0,
		String = 10,
		DateTime = 20,
		Date = 30,
		Time = 40,
		Decimal = 50,
		Integer = 60,
		Boolean = 70,
		Complex = 100
	}
}
