using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents a double-precision floating-point number.</summary>
	// Token: 0x020000D5 RID: 213
	[Token(Token = "0x20000D5")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public struct Double : IComparable, IFormattable, IConvertible, IComparable<double>, IEquatable<double>
	{
		/// <summary>Returns a value indicating whether the specified number evaluates to negative or positive infinity</summary>
		/// <param name="d">A double-precision floating-point number.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="d" /> evaluates to <see cref="F:System.Double.PositiveInfinity" /> or <see cref="F:System.Double.NegativeInfinity" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600078F RID: 1935 RVA: 0x00007278 File Offset: 0x00005478
		[Token(Token = "0x600078F")]
		[Address(RVA = "0x3D8850", Offset = "0x3D7C50", VA = "0x103D8850")]
		public static bool IsInfinity(double d)
		{
			return default(bool);
		}

		/// <summary>Returns a value indicating whether the specified number evaluates to positive infinity.</summary>
		/// <param name="d">A double-precision floating-point number.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="d" /> evaluates to <see cref="F:System.Double.PositiveInfinity" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000790 RID: 1936 RVA: 0x00007290 File Offset: 0x00005490
		[Token(Token = "0x6000790")]
		[Address(RVA = "0x3D88C0", Offset = "0x3D7CC0", VA = "0x103D88C0")]
		public static bool IsPositiveInfinity(double d)
		{
			return default(bool);
		}

		/// <summary>Returns a value indicating whether the specified number evaluates to negative infinity.</summary>
		/// <param name="d">A double-precision floating-point number.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="d" /> evaluates to <see cref="F:System.Double.NegativeInfinity" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000791 RID: 1937 RVA: 0x000072A8 File Offset: 0x000054A8
		[Token(Token = "0x6000791")]
		[Address(RVA = "0x3D88A0", Offset = "0x3D7CA0", VA = "0x103D88A0")]
		public static bool IsNegativeInfinity(double d)
		{
			return default(bool);
		}

		/// <summary>Returns a value that indicates whether the specified value is not a number (<see cref="F:System.Double.NaN" />).</summary>
		/// <param name="d">A double-precision floating-point number.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="d" /> evaluates to <see cref="F:System.Double.NaN" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000792 RID: 1938 RVA: 0x000072C0 File Offset: 0x000054C0
		[Token(Token = "0x6000792")]
		[Address(RVA = "0x3D8870", Offset = "0x3D7C70", VA = "0x103D8870")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static bool IsNaN(double d)
		{
			return default(bool);
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x000072D8 File Offset: 0x000054D8
		[Token(Token = "0x6000793")]
		[Address(RVA = "0x3D87D0", Offset = "0x3D7BD0", VA = "0x103D87D0")]
		public static bool IsFinite(double d)
		{
			return default(bool);
		}

		/// <summary>Compares this instance to a specified object and returns an integer that indicates whether the value of this instance is less than, equal to, or greater than the value of the specified object.</summary>
		/// <param name="value">An object to compare, or <see langword="null" />.</param>
		/// <returns>A signed number indicating the relative values of this instance and <paramref name="value" />.  
		///   Value  
		///
		///   Description  
		///
		///   A negative integer  
		///
		///   This instance is less than <paramref name="value" />.  
		///
		///  -or-  
		///
		///  This instance is not a number (<see cref="F:System.Double.NaN" />) and <paramref name="value" /> is a number.  
		///
		///   Zero  
		///
		///   This instance is equal to <paramref name="value" />.  
		///
		///  -or-  
		///
		///  This instance and <paramref name="value" /> are both <see langword="Double.NaN" />, <see cref="F:System.Double.PositiveInfinity" />, or <see cref="F:System.Double.NegativeInfinity" /> A positive integer  
		///
		///   This instance is greater than <paramref name="value" />.  
		///
		///  -or-  
		///
		///  This instance is a number and <paramref name="value" /> is not a number (<see cref="F:System.Double.NaN" />).  
		///
		///  -or-  
		///
		///  <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="value" /> is not a <see cref="T:System.Double" />.</exception>
		// Token: 0x06000794 RID: 1940 RVA: 0x000072F0 File Offset: 0x000054F0
		[Token(Token = "0x6000794")]
		[Address(RVA = "0x3D8470", Offset = "0x3D7870", VA = "0x103D8470", Slot = "4")]
		public int CompareTo(object value)
		{
			return 0;
		}

		/// <summary>Compares this instance to a specified double-precision floating-point number and returns an integer that indicates whether the value of this instance is less than, equal to, or greater than the value of the specified double-precision floating-point number.</summary>
		/// <param name="value">A double-precision floating-point number to compare.</param>
		/// <returns>A signed number indicating the relative values of this instance and <paramref name="value" />.  
		///   Return Value  
		///
		///   Description  
		///
		///   Less than zero  
		///
		///   This instance is less than <paramref name="value" />.  
		///
		///  -or-  
		///
		///  This instance is not a number (<see cref="F:System.Double.NaN" />) and <paramref name="value" /> is a number.  
		///
		///   Zero  
		///
		///   This instance is equal to <paramref name="value" />.  
		///
		///  -or-  
		///
		///  Both this instance and <paramref name="value" /> are not a number (<see cref="F:System.Double.NaN" />), <see cref="F:System.Double.PositiveInfinity" />, or <see cref="F:System.Double.NegativeInfinity" />.  
		///
		///   Greater than zero  
		///
		///   This instance is greater than <paramref name="value" />.  
		///
		///  -or-  
		///
		///  This instance is a number and <paramref name="value" /> is not a number (<see cref="F:System.Double.NaN" />).</returns>
		// Token: 0x06000795 RID: 1941 RVA: 0x00007308 File Offset: 0x00005508
		[Token(Token = "0x6000795")]
		[Address(RVA = "0x3D8380", Offset = "0x3D7780", VA = "0x103D8380", Slot = "23")]
		public int CompareTo(double value)
		{
			return 0;
		}

		/// <summary>Returns a value indicating whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An object to compare with this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> is an instance of <see cref="T:System.Double" /> and equals the value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000796 RID: 1942 RVA: 0x00007320 File Offset: 0x00005520
		[Token(Token = "0x6000796")]
		[Address(RVA = "0x3D86A0", Offset = "0x3D7AA0", VA = "0x103D86A0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns a value indicating whether this instance and a specified <see cref="T:System.Double" /> object represent the same value.</summary>
		/// <param name="obj">A <see cref="T:System.Double" /> object to compare to this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> is equal to this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000797 RID: 1943 RVA: 0x00007338 File Offset: 0x00005538
		[Token(Token = "0x6000797")]
		[Address(RVA = "0x3D85D0", Offset = "0x3D79D0", VA = "0x103D85D0", Slot = "24")]
		public bool Equals(double obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06000798 RID: 1944 RVA: 0x00007350 File Offset: 0x00005550
		[Token(Token = "0x6000798")]
		[Address(RVA = "0x3D87C0", Offset = "0x3D7BC0", VA = "0x103D87C0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation.</summary>
		/// <returns>The string representation of the value of this instance.</returns>
		// Token: 0x06000799 RID: 1945 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000799")]
		[Address(RVA = "0x3D91D0", Offset = "0x3D85D0", VA = "0x103D91D0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation, using the specified format.</summary>
		/// <param name="format">A numeric format string.</param>
		/// <returns>The string representation of the value of this instance as specified by <paramref name="format" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="format" /> is invalid.</exception>
		// Token: 0x0600079A RID: 1946 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600079A")]
		[Address(RVA = "0x3D9150", Offset = "0x3D8550", VA = "0x103D9150")]
		public string ToString(string format)
		{
			return null;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation using the specified culture-specific format information.</summary>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>The string representation of the value of this instance as specified by <paramref name="provider" />.</returns>
		// Token: 0x0600079B RID: 1947 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600079B")]
		[Address(RVA = "0x3D9190", Offset = "0x3D8590", VA = "0x103D9190", Slot = "21")]
		public string ToString(IFormatProvider provider)
		{
			return null;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation using the specified format and culture-specific format information.</summary>
		/// <param name="format">A numeric format string.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>The string representation of the value of this instance as specified by <paramref name="format" /> and <paramref name="provider" />.</returns>
		// Token: 0x0600079C RID: 1948 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600079C")]
		[Address(RVA = "0x3D9110", Offset = "0x3D8510", VA = "0x103D9110", Slot = "5")]
		public string ToString(string format, IFormatProvider provider)
		{
			return null;
		}

		/// <summary>Converts the string representation of a number to its double-precision floating-point number equivalent.</summary>
		/// <param name="s">A string that contains a number to convert.</param>
		/// <returns>A double-precision floating-point number that is equivalent to the numeric value or symbol specified in <paramref name="s" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="s" /> does not represent a number in a valid format.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="s" /> represents a number that is less than <see cref="F:System.Double.MinValue" /> or greater than <see cref="F:System.Double.MaxValue" />.</exception>
		// Token: 0x0600079D RID: 1949 RVA: 0x00007368 File Offset: 0x00005568
		[Token(Token = "0x600079D")]
		[Address(RVA = "0x3D88E0", Offset = "0x3D7CE0", VA = "0x103D88E0")]
		public static double Parse(string s)
		{
			return 0.0;
		}

		/// <summary>Converts the string representation of a number in a specified culture-specific format to its double-precision floating-point number equivalent.</summary>
		/// <param name="s">A string that contains a number to convert.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="s" />.</param>
		/// <returns>A double-precision floating-point number that is equivalent to the numeric value or symbol specified in <paramref name="s" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="s" /> does not represent a number in a valid format.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="s" /> represents a number that is less than <see cref="F:System.Double.MinValue" /> or greater than <see cref="F:System.Double.MaxValue" />.</exception>
		// Token: 0x0600079E RID: 1950 RVA: 0x00007380 File Offset: 0x00005580
		[Token(Token = "0x600079E")]
		[Address(RVA = "0x3D89C0", Offset = "0x3D7DC0", VA = "0x103D89C0")]
		public static double Parse(string s, IFormatProvider provider)
		{
			return 0.0;
		}

		/// <summary>Converts the string representation of a number in a specified style and culture-specific format to its double-precision floating-point number equivalent.</summary>
		/// <param name="s">A string that contains a number to convert.</param>
		/// <param name="style">A bitwise combination of enumeration values that indicate the style elements that can be present in <paramref name="s" />. A typical value to specify is <see cref="F:System.Globalization.NumberStyles.Float" /> combined with <see cref="F:System.Globalization.NumberStyles.AllowThousands" />.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="s" />.</param>
		/// <returns>A double-precision floating-point number that is equivalent to the numeric value or symbol specified in <paramref name="s" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="s" /> does not represent a numeric value.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="style" /> is not a <see cref="T:System.Globalization.NumberStyles" /> value.  
		/// -or-  
		/// <paramref name="style" /> is the <see cref="F:System.Globalization.NumberStyles.AllowHexSpecifier" /> value.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="s" /> represents a number that is less than <see cref="F:System.Double.MinValue" /> or greater than <see cref="F:System.Double.MaxValue" />.</exception>
		// Token: 0x0600079F RID: 1951 RVA: 0x00007398 File Offset: 0x00005598
		[Token(Token = "0x600079F")]
		[Address(RVA = "0x3D8950", Offset = "0x3D7D50", VA = "0x103D8950")]
		public static double Parse(string s, NumberStyles style, IFormatProvider provider)
		{
			return 0.0;
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x000073B0 File Offset: 0x000055B0
		[Token(Token = "0x60007A0")]
		[Address(RVA = "0x3D8A30", Offset = "0x3D7E30", VA = "0x103D8A30")]
		private static double Parse(string s, NumberStyles style, NumberFormatInfo info)
		{
			return 0.0;
		}

		/// <summary>Converts the string representation of a number in a specified style and culture-specific format to its double-precision floating-point number equivalent. A return value indicates whether the conversion succeeded or failed.</summary>
		/// <param name="s">A string containing a number to convert.</param>
		/// <param name="style">A bitwise combination of <see cref="T:System.Globalization.NumberStyles" /> values that indicates the permitted format of <paramref name="s" />. A typical value to specify is <see cref="F:System.Globalization.NumberStyles.Float" /> combined with <see cref="F:System.Globalization.NumberStyles.AllowThousands" />.</param>
		/// <param name="provider">An <see cref="T:System.IFormatProvider" /> that supplies culture-specific formatting information about <paramref name="s" />.</param>
		/// <param name="result">When this method returns, contains a double-precision floating-point number equivalent of the numeric value or symbol contained in <paramref name="s" />, if the conversion succeeded, or zero if the conversion failed. The conversion fails if the <paramref name="s" /> parameter is <see langword="null" /> or <see cref="F:System.String.Empty" />, is not in a format compliant with <paramref name="style" />, represents a number less than <see cref="F:System.SByte.MinValue" /> or greater than <see cref="F:System.SByte.MaxValue" />, or if <paramref name="style" /> is not a valid combination of <see cref="T:System.Globalization.NumberStyles" /> enumerated constants. This parameter is passed uninitialized; any value originally supplied in <paramref name="result" /> will be overwritten.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="s" /> was converted successfully; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="style" /> is not a <see cref="T:System.Globalization.NumberStyles" /> value.  
		/// -or-  
		/// <paramref name="style" /> includes the <see cref="F:System.Globalization.NumberStyles.AllowHexSpecifier" /> value.</exception>
		// Token: 0x060007A1 RID: 1953 RVA: 0x000073C8 File Offset: 0x000055C8
		[Token(Token = "0x60007A1")]
		[Address(RVA = "0x3D9210", Offset = "0x3D8610", VA = "0x103D9210")]
		public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out double result)
		{
			return default(bool);
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x000073E0 File Offset: 0x000055E0
		[Token(Token = "0x60007A2")]
		[Address(RVA = "0x3D9330", Offset = "0x3D8730", VA = "0x103D9330")]
		private static bool TryParse(string s, NumberStyles style, NumberFormatInfo info, out double result)
		{
			return default(bool);
		}

		/// <summary>Returns the <see cref="T:System.TypeCode" /> for value type <see cref="T:System.Double" />.</summary>
		/// <returns>The enumerated constant, <see cref="F:System.TypeCode.Double" />.</returns>
		// Token: 0x060007A3 RID: 1955 RVA: 0x000073F8 File Offset: 0x000055F8
		[Token(Token = "0x60007A3")]
		[Address(RVA = "0x1F4CF0", Offset = "0x1F40F0", VA = "0x101F4CF0", Slot = "6")]
		public TypeCode GetTypeCode()
		{
			return TypeCode.Empty;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToBoolean(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>
		///   <see langword="true" /> if the value of the current instance is not zero; otherwise, <see langword="false" />.</returns>
		// Token: 0x060007A4 RID: 1956 RVA: 0x00007410 File Offset: 0x00005610
		[Token(Token = "0x60007A4")]
		[Address(RVA = "0x3D8A40", Offset = "0x3D7E40", VA = "0x103D8A40", Slot = "7")]
		bool IConvertible.ToBoolean(IFormatProvider provider)
		{
			return default(bool);
		}

		/// <summary>This conversion is not supported. Attempting to use this method throws an <see cref="T:System.InvalidCastException" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>This conversion is not supported. No value is returned.</returns>
		/// <exception cref="T:System.InvalidCastException">In all cases.</exception>
		// Token: 0x060007A5 RID: 1957 RVA: 0x00007428 File Offset: 0x00005628
		[Token(Token = "0x60007A5")]
		[Address(RVA = "0x3D8B20", Offset = "0x3D7F20", VA = "0x103D8B20", Slot = "8")]
		char IConvertible.ToChar(IFormatProvider provider)
		{
			return '\0';
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToSByte(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to an <see cref="T:System.SByte" />.</returns>
		// Token: 0x060007A6 RID: 1958 RVA: 0x00007440 File Offset: 0x00005640
		[Token(Token = "0x60007A6")]
		[Address(RVA = "0x3D8E60", Offset = "0x3D8260", VA = "0x103D8E60", Slot = "9")]
		sbyte IConvertible.ToSByte(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToByte(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Byte" />.</returns>
		// Token: 0x060007A7 RID: 1959 RVA: 0x00007458 File Offset: 0x00005658
		[Token(Token = "0x60007A7")]
		[Address(RVA = "0x3D8AB0", Offset = "0x3D7EB0", VA = "0x103D8AB0", Slot = "10")]
		byte IConvertible.ToByte(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt16(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to an <see cref="T:System.Int16" />.</returns>
		// Token: 0x060007A8 RID: 1960 RVA: 0x00007470 File Offset: 0x00005670
		[Token(Token = "0x60007A8")]
		[Address(RVA = "0x3D8D10", Offset = "0x3D8110", VA = "0x103D8D10", Slot = "11")]
		short IConvertible.ToInt16(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt16(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.UInt16" />.</returns>
		// Token: 0x060007A9 RID: 1961 RVA: 0x00007488 File Offset: 0x00005688
		[Token(Token = "0x60007A9")]
		[Address(RVA = "0x3D8FC0", Offset = "0x3D83C0", VA = "0x103D8FC0", Slot = "12")]
		ushort IConvertible.ToUInt16(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt32(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to an <see cref="T:System.Int32" />.</returns>
		// Token: 0x060007AA RID: 1962 RVA: 0x000074A0 File Offset: 0x000056A0
		[Token(Token = "0x60007AA")]
		[Address(RVA = "0x3D8D80", Offset = "0x3D8180", VA = "0x103D8D80", Slot = "13")]
		int IConvertible.ToInt32(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt32(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.UInt32" />.</returns>
		// Token: 0x060007AB RID: 1963 RVA: 0x000074B8 File Offset: 0x000056B8
		[Token(Token = "0x60007AB")]
		[Address(RVA = "0x3D9030", Offset = "0x3D8430", VA = "0x103D9030", Slot = "14")]
		uint IConvertible.ToUInt32(IFormatProvider provider)
		{
			return 0U;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt64(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to an <see cref="T:System.Int64" />.</returns>
		// Token: 0x060007AC RID: 1964 RVA: 0x000074D0 File Offset: 0x000056D0
		[Token(Token = "0x60007AC")]
		[Address(RVA = "0x3D8DF0", Offset = "0x3D81F0", VA = "0x103D8DF0", Slot = "15")]
		long IConvertible.ToInt64(IFormatProvider provider)
		{
			return 0L;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt64(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.UInt64" />.</returns>
		// Token: 0x060007AD RID: 1965 RVA: 0x000074E8 File Offset: 0x000056E8
		[Token(Token = "0x60007AD")]
		[Address(RVA = "0x3D90A0", Offset = "0x3D84A0", VA = "0x103D90A0", Slot = "16")]
		ulong IConvertible.ToUInt64(IFormatProvider provider)
		{
			return 0UL;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToSingle(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Single" />.</returns>
		// Token: 0x060007AE RID: 1966 RVA: 0x00007500 File Offset: 0x00005700
		[Token(Token = "0x60007AE")]
		[Address(RVA = "0x3D8ED0", Offset = "0x3D82D0", VA = "0x103D8ED0", Slot = "17")]
		float IConvertible.ToSingle(IFormatProvider provider)
		{
			return 0f;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToDouble(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, unchanged.</returns>
		// Token: 0x060007AF RID: 1967 RVA: 0x00007518 File Offset: 0x00005718
		[Token(Token = "0x60007AF")]
		[Address(RVA = "0x3D8D00", Offset = "0x3D8100", VA = "0x103D8D00", Slot = "18")]
		double IConvertible.ToDouble(IFormatProvider provider)
		{
			return 0.0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToDecimal(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Decimal" />.</returns>
		// Token: 0x060007B0 RID: 1968 RVA: 0x00007530 File Offset: 0x00005730
		[Token(Token = "0x60007B0")]
		[Address(RVA = "0x3D8C80", Offset = "0x3D8080", VA = "0x103D8C80", Slot = "19")]
		decimal IConvertible.ToDecimal(IFormatProvider provider)
		{
			return 0m;
		}

		/// <summary>This conversion is not supported. Attempting to use this method throws an <see cref="T:System.InvalidCastException" /></summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>This conversion is not supported. No value is returned.</returns>
		/// <exception cref="T:System.InvalidCastException">In all cases.</exception>
		// Token: 0x060007B1 RID: 1969 RVA: 0x00007548 File Offset: 0x00005748
		[Token(Token = "0x60007B1")]
		[Address(RVA = "0x3D8BD0", Offset = "0x3D7FD0", VA = "0x103D8BD0", Slot = "20")]
		DateTime IConvertible.ToDateTime(IFormatProvider provider)
		{
			return default(DateTime);
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToType(System.Type,System.IFormatProvider)" />.</summary>
		/// <param name="type">The type to which to convert this <see cref="T:System.Double" /> value.</param>
		/// <param name="provider">An <see cref="T:System.IFormatProvider" /> implementation that supplies culture-specific information about the format of the returned value.</param>
		/// <returns>The value of the current instance, converted to <paramref name="type" />.</returns>
		// Token: 0x060007B2 RID: 1970 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60007B2")]
		[Address(RVA = "0x3D8F40", Offset = "0x3D8340", VA = "0x103D8F40", Slot = "22")]
		object IConvertible.ToType(Type type, IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60007B3")]
		[Address(RVA = "0x3D9410", Offset = "0x3D8810", VA = "0x103D9410")]
		static Double()
		{
		}

		// Token: 0x0400032A RID: 810
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400032A")]
		internal double m_value;

		/// <summary>Represents the smallest possible value of a <see cref="T:System.Double" />. This field is constant.</summary>
		// Token: 0x0400032B RID: 811
		[Token(Token = "0x400032B")]
		public const double MinValue = -1.7976931348623157E+308;

		/// <summary>Represents the largest possible value of a <see cref="T:System.Double" />. This field is constant.</summary>
		// Token: 0x0400032C RID: 812
		[Token(Token = "0x400032C")]
		public const double MaxValue = 1.7976931348623157E+308;

		/// <summary>Represents the smallest positive <see cref="T:System.Double" /> value that is greater than zero. This field is constant.</summary>
		// Token: 0x0400032D RID: 813
		[Token(Token = "0x400032D")]
		public const double Epsilon = 5E-324;

		/// <summary>Represents negative infinity. This field is constant.</summary>
		// Token: 0x0400032E RID: 814
		[Token(Token = "0x400032E")]
		public const double NegativeInfinity = double.NegativeInfinity;

		/// <summary>Represents positive infinity. This field is constant.</summary>
		// Token: 0x0400032F RID: 815
		[Token(Token = "0x400032F")]
		public const double PositiveInfinity = double.PositiveInfinity;

		/// <summary>Represents a value that is not a number (<see langword="NaN" />). This field is constant.</summary>
		// Token: 0x04000330 RID: 816
		[Token(Token = "0x4000330")]
		public const double NaN = double.NaN;

		// Token: 0x04000331 RID: 817
		[Token(Token = "0x4000331")]
		internal static double NegativeZero;
	}
}
