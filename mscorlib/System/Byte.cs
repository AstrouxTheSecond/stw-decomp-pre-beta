using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents an 8-bit unsigned integer.</summary>
	// Token: 0x020000BA RID: 186
	[Token(Token = "0x20000BA")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public struct Byte : IComparable, IFormattable, IConvertible, IComparable<byte>, IEquatable<byte>
	{
		/// <summary>Compares this instance to a specified object and returns an indication of their relative values.</summary>
		/// <param name="value">An object to compare, or <see langword="null" />.</param>
		/// <returns>A signed integer that indicates the relative order of this instance and <paramref name="value" />.  
		///   Return Value  
		///
		///   Description  
		///
		///   Less than zero  
		///
		///   This instance is less than <paramref name="value" />.  
		///
		///   Zero  
		///
		///   This instance is equal to <paramref name="value" />.  
		///
		///   Greater than zero  
		///
		///   This instance is greater than <paramref name="value" />.  
		///
		///  -or-  
		///
		///  <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="value" /> is not a <see cref="T:System.Byte" />.</exception>
		// Token: 0x0600052B RID: 1323 RVA: 0x00004410 File Offset: 0x00002610
		[Token(Token = "0x600052B")]
		[Address(RVA = "0x997100", Offset = "0x996500", VA = "0x10997100", Slot = "4")]
		public int CompareTo(object value)
		{
			return 0;
		}

		/// <summary>Compares this instance to a specified 8-bit unsigned integer and returns an indication of their relative values.</summary>
		/// <param name="value">An 8-bit unsigned integer to compare.</param>
		/// <returns>A signed integer that indicates the relative order of this instance and <paramref name="value" />.  
		///   Return Value  
		///
		///   Description  
		///
		///   Less than zero  
		///
		///   This instance is less than <paramref name="value" />.  
		///
		///   Zero  
		///
		///   This instance is equal to <paramref name="value" />.  
		///
		///   Greater than zero  
		///
		///   This instance is greater than <paramref name="value" />.</returns>
		// Token: 0x0600052C RID: 1324 RVA: 0x00004428 File Offset: 0x00002628
		[Token(Token = "0x600052C")]
		[Address(RVA = "0x9970E0", Offset = "0x9964E0", VA = "0x109970E0", Slot = "23")]
		public int CompareTo(byte value)
		{
			return 0;
		}

		/// <summary>Returns a value indicating whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An object to compare with this instance, or <see langword="null" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> is an instance of <see cref="T:System.Byte" /> and equals the value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600052D RID: 1325 RVA: 0x00004440 File Offset: 0x00002640
		[Token(Token = "0x600052D")]
		[Address(RVA = "0x9971B0", Offset = "0x9965B0", VA = "0x109971B0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns a value indicating whether this instance and a specified <see cref="T:System.Byte" /> object represent the same value.</summary>
		/// <param name="obj">An object to compare to this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> is equal to this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600052E RID: 1326 RVA: 0x00004458 File Offset: 0x00002658
		[Token(Token = "0x600052E")]
		[Address(RVA = "0x9959F0", Offset = "0x994DF0", VA = "0x109959F0", Slot = "24")]
		public bool Equals(byte obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A hash code for the current <see cref="T:System.Byte" />.</returns>
		// Token: 0x0600052F RID: 1327 RVA: 0x00004470 File Offset: 0x00002670
		[Token(Token = "0x600052F")]
		[Address(RVA = "0x997220", Offset = "0x996620", VA = "0x10997220", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Converts the string representation of a number in a specified culture-specific format to its <see cref="T:System.Byte" /> equivalent.</summary>
		/// <param name="s">A string that contains a number to convert. The string is interpreted using the <see cref="F:System.Globalization.NumberStyles.Integer" /> style.</param>
		/// <param name="provider">An object that supplies culture-specific parsing information about <paramref name="s" />. If <paramref name="provider" /> is <see langword="null" />, the thread current culture is used.</param>
		/// <returns>A byte value that is equivalent to the number contained in <paramref name="s" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="s" /> is not of the correct format.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="s" /> represents a number less than <see cref="F:System.Byte.MinValue" /> or greater than <see cref="F:System.Byte.MaxValue" />.</exception>
		// Token: 0x06000530 RID: 1328 RVA: 0x00004488 File Offset: 0x00002688
		[Token(Token = "0x6000530")]
		[Address(RVA = "0x997380", Offset = "0x996780", VA = "0x10997380")]
		public static byte Parse(string s, IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>Converts the string representation of a number in a specified style and culture-specific format to its <see cref="T:System.Byte" /> equivalent.</summary>
		/// <param name="s">A string that contains a number to convert. The string is interpreted using the style specified by <paramref name="style" />.</param>
		/// <param name="style">A bitwise combination of enumeration values that indicates the style elements that can be present in <paramref name="s" />. A typical value to specify is <see cref="F:System.Globalization.NumberStyles.Integer" />.</param>
		/// <param name="provider">An object that supplies culture-specific information about the format of <paramref name="s" />. If <paramref name="provider" /> is <see langword="null" />, the thread current culture is used.</param>
		/// <returns>A byte value that is equivalent to the number contained in <paramref name="s" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="s" /> is not of the correct format.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="s" /> represents a number less than <see cref="F:System.Byte.MinValue" /> or greater than <see cref="F:System.Byte.MaxValue" />.  
		/// -or-  
		/// <paramref name="s" /> includes non-zero, fractional digits.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="style" /> is not a <see cref="T:System.Globalization.NumberStyles" /> value.  
		/// -or-  
		/// <paramref name="style" /> is not a combination of <see cref="F:System.Globalization.NumberStyles.AllowHexSpecifier" /> and <see cref="F:System.Globalization.NumberStyles.HexNumber" /> values.</exception>
		// Token: 0x06000531 RID: 1329 RVA: 0x000044A0 File Offset: 0x000026A0
		[Token(Token = "0x6000531")]
		[Address(RVA = "0x9973A0", Offset = "0x9967A0", VA = "0x109973A0")]
		public static byte Parse(string s, NumberStyles style, IFormatProvider provider)
		{
			return 0;
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x000044B8 File Offset: 0x000026B8
		[Token(Token = "0x6000532")]
		[Address(RVA = "0x997230", Offset = "0x996630", VA = "0x10997230")]
		private static byte Parse(string s, NumberStyles style, NumberFormatInfo info)
		{
			return 0;
		}

		/// <summary>Tries to convert the string representation of a number to its <see cref="T:System.Byte" /> equivalent, and returns a value that indicates whether the conversion succeeded.</summary>
		/// <param name="s">A string that contains a number to convert. The string is interpreted using the <see cref="F:System.Globalization.NumberStyles.Integer" /> style.</param>
		/// <param name="result">When this method returns, contains the <see cref="T:System.Byte" /> value equivalent to the number contained in <paramref name="s" /> if the conversion succeeded, or zero if the conversion failed. This parameter is passed uninitialized; any value originally supplied in <paramref name="result" /> will be overwritten.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="s" /> was converted successfully; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000533 RID: 1331 RVA: 0x000044D0 File Offset: 0x000026D0
		[Token(Token = "0x6000533")]
		[Address(RVA = "0x997AF0", Offset = "0x996EF0", VA = "0x10997AF0")]
		public static bool TryParse(string s, out byte result)
		{
			return default(bool);
		}

		/// <summary>Converts the string representation of a number in a specified style and culture-specific format to its <see cref="T:System.Byte" /> equivalent. A return value indicates whether the conversion succeeded or failed.</summary>
		/// <param name="s">A string containing a number to convert. The string is interpreted using the style specified by <paramref name="style" />.</param>
		/// <param name="style">A bitwise combination of enumeration values that indicates the style elements that can be present in <paramref name="s" />. A typical value to specify is <see cref="F:System.Globalization.NumberStyles.Integer" />.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="s" />. If <paramref name="provider" /> is <see langword="null" />, the thread current culture is used.</param>
		/// <param name="result">When this method returns, contains the 8-bit unsigned integer value equivalent to the number contained in <paramref name="s" /> if the conversion succeeded, or zero if the conversion failed. The conversion fails if the <paramref name="s" /> parameter is <see langword="null" /> or <see cref="F:System.String.Empty" />, is not of the correct format, or represents a number less than <see cref="F:System.Byte.MinValue" /> or greater than <see cref="F:System.Byte.MaxValue" />. This parameter is passed uninitialized; any value originally supplied in <paramref name="result" /> will be overwritten.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="s" /> was converted successfully; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="style" /> is not a <see cref="T:System.Globalization.NumberStyles" /> value.  
		/// -or-  
		/// <paramref name="style" /> is not a combination of <see cref="F:System.Globalization.NumberStyles.AllowHexSpecifier" /> and <see cref="F:System.Globalization.NumberStyles.HexNumber" /> values.</exception>
		// Token: 0x06000534 RID: 1332 RVA: 0x000044E8 File Offset: 0x000026E8
		[Token(Token = "0x6000534")]
		[Address(RVA = "0x997A40", Offset = "0x996E40", VA = "0x10997A40")]
		public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out byte result)
		{
			return default(bool);
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x00004500 File Offset: 0x00002700
		[Token(Token = "0x6000535")]
		[Address(RVA = "0x997AA0", Offset = "0x996EA0", VA = "0x10997AA0")]
		private static bool TryParse(string s, NumberStyles style, NumberFormatInfo info, out byte result)
		{
			return default(bool);
		}

		/// <summary>Converts the value of the current <see cref="T:System.Byte" /> object to its equivalent string representation.</summary>
		/// <returns>The string representation of the value of this object, which consists of a sequence of digits that range from 0 to 9 with no leading zeroes.</returns>
		// Token: 0x06000536 RID: 1334 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000536")]
		[Address(RVA = "0x9979B0", Offset = "0x996DB0", VA = "0x109979B0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Converts the value of the current <see cref="T:System.Byte" /> object to its equivalent string representation using the specified format.</summary>
		/// <param name="format">A numeric format string.</param>
		/// <returns>The string representation of the current <see cref="T:System.Byte" /> object, formatted as specified by the <paramref name="format" /> parameter.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="format" /> includes an unsupported specifier. Supported format specifiers are listed in the Remarks section.</exception>
		// Token: 0x06000537 RID: 1335 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000537")]
		[Address(RVA = "0x9979E0", Offset = "0x996DE0", VA = "0x109979E0")]
		public string ToString(string format)
		{
			return null;
		}

		/// <summary>Converts the numeric value of the current <see cref="T:System.Byte" /> object to its equivalent string representation using the specified culture-specific formatting information.</summary>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>The string representation of the value of this object in the format specified by the <paramref name="provider" /> parameter.</returns>
		// Token: 0x06000538 RID: 1336 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000538")]
		[Address(RVA = "0x997980", Offset = "0x996D80", VA = "0x10997980", Slot = "21")]
		public string ToString(IFormatProvider provider)
		{
			return null;
		}

		/// <summary>Converts the value of the current <see cref="T:System.Byte" /> object to its equivalent string representation using the specified format and culture-specific formatting information.</summary>
		/// <param name="format">A standard or custom numeric format string.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>The string representation of the current <see cref="T:System.Byte" /> object, formatted as specified by the <paramref name="format" /> and <paramref name="provider" /> parameters.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="format" /> includes an unsupported specifier. Supported format specifiers are listed in the Remarks section.</exception>
		// Token: 0x06000539 RID: 1337 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000539")]
		[Address(RVA = "0x997A10", Offset = "0x996E10", VA = "0x10997A10", Slot = "5")]
		public string ToString(string format, IFormatProvider provider)
		{
			return null;
		}

		/// <summary>Returns the <see cref="T:System.TypeCode" /> for value type <see cref="T:System.Byte" />.</summary>
		/// <returns>The enumerated constant, <see cref="F:System.TypeCode.Byte" />.</returns>
		// Token: 0x0600053A RID: 1338 RVA: 0x00004518 File Offset: 0x00002718
		[Token(Token = "0x600053A")]
		[Address(RVA = "0x5B4590", Offset = "0x5B3990", VA = "0x105B4590", Slot = "6")]
		public TypeCode GetTypeCode()
		{
			return TypeCode.Empty;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToBoolean(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>
		///   <see langword="true" /> if the value of the current instance is not zero; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600053B RID: 1339 RVA: 0x00004530 File Offset: 0x00002730
		[Token(Token = "0x600053B")]
		[Address(RVA = "0x9973D0", Offset = "0x9967D0", VA = "0x109973D0", Slot = "7")]
		bool IConvertible.ToBoolean(IFormatProvider provider)
		{
			return default(bool);
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToChar(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Char" />.</returns>
		// Token: 0x0600053C RID: 1340 RVA: 0x00004548 File Offset: 0x00002748
		[Token(Token = "0x600053C")]
		[Address(RVA = "0x997430", Offset = "0x996830", VA = "0x10997430", Slot = "8")]
		char IConvertible.ToChar(IFormatProvider provider)
		{
			return '\0';
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToSByte(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to an <see cref="T:System.SByte" />.</returns>
		// Token: 0x0600053D RID: 1341 RVA: 0x00004560 File Offset: 0x00002760
		[Token(Token = "0x600053D")]
		[Address(RVA = "0x997730", Offset = "0x996B30", VA = "0x10997730", Slot = "9")]
		sbyte IConvertible.ToSByte(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToByte(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, unchanged.</returns>
		// Token: 0x0600053E RID: 1342 RVA: 0x00004578 File Offset: 0x00002778
		[Token(Token = "0x600053E")]
		[Address(RVA = "0x916F40", Offset = "0x916340", VA = "0x10916F40", Slot = "10")]
		byte IConvertible.ToByte(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt16(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to an <see cref="T:System.Int16" />.</returns>
		// Token: 0x0600053F RID: 1343 RVA: 0x00004590 File Offset: 0x00002790
		[Token(Token = "0x600053F")]
		[Address(RVA = "0x997610", Offset = "0x996A10", VA = "0x10997610", Slot = "11")]
		short IConvertible.ToInt16(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt16(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.UInt16" />.</returns>
		// Token: 0x06000540 RID: 1344 RVA: 0x000045A8 File Offset: 0x000027A8
		[Token(Token = "0x6000540")]
		[Address(RVA = "0x997860", Offset = "0x996C60", VA = "0x10997860", Slot = "12")]
		ushort IConvertible.ToUInt16(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt32(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to an <see cref="T:System.Int32" />.</returns>
		// Token: 0x06000541 RID: 1345 RVA: 0x000045C0 File Offset: 0x000027C0
		[Token(Token = "0x6000541")]
		[Address(RVA = "0x997670", Offset = "0x996A70", VA = "0x10997670", Slot = "13")]
		int IConvertible.ToInt32(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt32(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.UInt32" />.</returns>
		// Token: 0x06000542 RID: 1346 RVA: 0x000045D8 File Offset: 0x000027D8
		[Token(Token = "0x6000542")]
		[Address(RVA = "0x9978C0", Offset = "0x996CC0", VA = "0x109978C0", Slot = "14")]
		uint IConvertible.ToUInt32(IFormatProvider provider)
		{
			return 0U;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt64(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to an <see cref="T:System.Int64" />.</returns>
		// Token: 0x06000543 RID: 1347 RVA: 0x000045F0 File Offset: 0x000027F0
		[Token(Token = "0x6000543")]
		[Address(RVA = "0x9976D0", Offset = "0x996AD0", VA = "0x109976D0", Slot = "15")]
		long IConvertible.ToInt64(IFormatProvider provider)
		{
			return 0L;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt64(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.UInt64" />.</returns>
		// Token: 0x06000544 RID: 1348 RVA: 0x00004608 File Offset: 0x00002808
		[Token(Token = "0x6000544")]
		[Address(RVA = "0x997920", Offset = "0x996D20", VA = "0x10997920", Slot = "16")]
		ulong IConvertible.ToUInt64(IFormatProvider provider)
		{
			return 0UL;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToSingle(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Single" />.</returns>
		// Token: 0x06000545 RID: 1349 RVA: 0x00004620 File Offset: 0x00002820
		[Token(Token = "0x6000545")]
		[Address(RVA = "0x997790", Offset = "0x996B90", VA = "0x10997790", Slot = "17")]
		float IConvertible.ToSingle(IFormatProvider provider)
		{
			return 0f;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToDouble(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Double" />.</returns>
		// Token: 0x06000546 RID: 1350 RVA: 0x00004638 File Offset: 0x00002838
		[Token(Token = "0x6000546")]
		[Address(RVA = "0x9975B0", Offset = "0x9969B0", VA = "0x109975B0", Slot = "18")]
		double IConvertible.ToDouble(IFormatProvider provider)
		{
			return 0.0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToDecimal(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Decimal" />.</returns>
		// Token: 0x06000547 RID: 1351 RVA: 0x00004650 File Offset: 0x00002850
		[Token(Token = "0x6000547")]
		[Address(RVA = "0x997540", Offset = "0x996940", VA = "0x10997540", Slot = "19")]
		decimal IConvertible.ToDecimal(IFormatProvider provider)
		{
			return 0m;
		}

		/// <summary>This conversion is not supported. Attempting to use this method throws an <see cref="T:System.InvalidCastException" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>This conversion is not supported. No value is returned.</returns>
		/// <exception cref="T:System.InvalidCastException">In all cases.</exception>
		// Token: 0x06000548 RID: 1352 RVA: 0x00004668 File Offset: 0x00002868
		[Token(Token = "0x6000548")]
		[Address(RVA = "0x997490", Offset = "0x996890", VA = "0x10997490", Slot = "20")]
		DateTime IConvertible.ToDateTime(IFormatProvider provider)
		{
			return default(DateTime);
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToType(System.Type,System.IFormatProvider)" />.</summary>
		/// <param name="type">The type to which to convert this <see cref="T:System.Byte" /> value.</param>
		/// <param name="provider">An <see cref="T:System.IFormatProvider" /> implementation that supplies information about the format of the returned value.</param>
		/// <returns>The value of the current instance, converted to <paramref name="type" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="type" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The requested type conversion is not supported.</exception>
		// Token: 0x06000549 RID: 1353 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000549")]
		[Address(RVA = "0x9977F0", Offset = "0x996BF0", VA = "0x109977F0", Slot = "22")]
		object IConvertible.ToType(Type type, IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x04000210 RID: 528
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000210")]
		private byte m_value;

		/// <summary>Represents the largest possible value of a <see cref="T:System.Byte" />. This field is constant.</summary>
		// Token: 0x04000211 RID: 529
		[Token(Token = "0x4000211")]
		public const byte MaxValue = 255;

		/// <summary>Represents the smallest possible value of a <see cref="T:System.Byte" />. This field is constant.</summary>
		// Token: 0x04000212 RID: 530
		[Token(Token = "0x4000212")]
		public const byte MinValue = 0;
	}
}
