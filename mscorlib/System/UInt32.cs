using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents a 32-bit unsigned integer.</summary>
	// Token: 0x0200014B RID: 331
	[Token(Token = "0x200014B")]
	[Attribute(Name = "CLSCompliantAttribute", RVA = "0x97E0", Offset = "0x8BE0")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x97E0", Offset = "0x8BE0")]
	[Serializable]
	public struct UInt32 : IComparable, IFormattable, IConvertible, IComparable<uint>, IEquatable<uint>
	{
		/// <summary>Compares this instance to a specified object and returns an indication of their relative values.</summary>
		/// <param name="value">An object to compare, or <see langword="null" />.</param>
		/// <returns>A signed number indicating the relative values of this instance and <paramref name="value" />.  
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
		///   <paramref name="value" /> is not a <see cref="T:System.UInt32" />.</exception>
		// Token: 0x06000D33 RID: 3379 RVA: 0x0000B628 File Offset: 0x00009828
		[Token(Token = "0x6000D33")]
		[Address(RVA = "0xFF75E0", Offset = "0xFF69E0", VA = "0x10FF75E0", Slot = "4")]
		public int CompareTo(object value)
		{
			return 0;
		}

		/// <summary>Compares this instance to a specified 32-bit unsigned integer and returns an indication of their relative values.</summary>
		/// <param name="value">An unsigned integer to compare.</param>
		/// <returns>A signed number indicating the relative values of this instance and <paramref name="value" />.  
		///   Return value  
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
		// Token: 0x06000D34 RID: 3380 RVA: 0x0000B640 File Offset: 0x00009840
		[Token(Token = "0x6000D34")]
		[Address(RVA = "0xFF7690", Offset = "0xFF6A90", VA = "0x10FF7690", Slot = "23")]
		public int CompareTo(uint value)
		{
			return 0;
		}

		/// <summary>Returns a value indicating whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An object to compare with this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> is an instance of <see cref="T:System.UInt32" /> and equals the value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000D35 RID: 3381 RVA: 0x0000B658 File Offset: 0x00009858
		[Token(Token = "0x6000D35")]
		[Address(RVA = "0xFF76B0", Offset = "0xFF6AB0", VA = "0x10FF76B0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns a value indicating whether this instance is equal to a specified <see cref="T:System.UInt32" />.</summary>
		/// <param name="obj">A value to compare to this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> has the same value as this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000D36 RID: 3382 RVA: 0x0000B670 File Offset: 0x00009870
		[Token(Token = "0x6000D36")]
		[Address(RVA = "0x82E9D0", Offset = "0x82DDD0", VA = "0x1082E9D0", Slot = "24")]
		public bool Equals(uint obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06000D37 RID: 3383 RVA: 0x0000B688 File Offset: 0x00009888
		[Token(Token = "0x6000D37")]
		[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation.</summary>
		/// <returns>The string representation of the value of this instance, consisting of a sequence of digits ranging from 0 to 9, without a sign or leading zeroes.</returns>
		// Token: 0x06000D38 RID: 3384 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000D38")]
		[Address(RVA = "0xFF7DA0", Offset = "0xFF71A0", VA = "0x10FF7DA0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation using the specified culture-specific format information.</summary>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>The string representation of the value of this instance, which consists of a sequence of digits ranging from 0 to 9, without a sign or leading zeros.</returns>
		// Token: 0x06000D39 RID: 3385 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000D39")]
		[Address(RVA = "0xFF7DD0", Offset = "0xFF71D0", VA = "0x10FF7DD0", Slot = "21")]
		public string ToString(IFormatProvider provider)
		{
			return null;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation using the specified format.</summary>
		/// <param name="format">A numeric format string.</param>
		/// <returns>The string representation of the value of this instance as specified by <paramref name="format" />.</returns>
		/// <exception cref="T:System.FormatException">The <paramref name="format" /> parameter is invalid.</exception>
		// Token: 0x06000D3A RID: 3386 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000D3A")]
		[Address(RVA = "0xFF7D70", Offset = "0xFF7170", VA = "0x10FF7D70")]
		public string ToString(string format)
		{
			return null;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation using the specified format and culture-specific format information.</summary>
		/// <param name="format">A numeric format string.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information about this instance.</param>
		/// <returns>The string representation of the value of this instance as specified by <paramref name="format" /> and <paramref name="provider" />.</returns>
		/// <exception cref="T:System.FormatException">The <paramref name="format" /> parameter is invalid.</exception>
		// Token: 0x06000D3B RID: 3387 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000D3B")]
		[Address(RVA = "0xFF7D40", Offset = "0xFF7140", VA = "0x10FF7D40", Slot = "5")]
		public string ToString(string format, IFormatProvider provider)
		{
			return null;
		}

		/// <summary>Converts the string representation of a number to its 32-bit unsigned integer equivalent.</summary>
		/// <param name="s">A string representing the number to convert.</param>
		/// <returns>A 32-bit unsigned integer equivalent to the number contained in <paramref name="s" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="s" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">The <paramref name="s" /> parameter is not of the correct format.</exception>
		/// <exception cref="T:System.OverflowException">The <paramref name="s" /> parameter represents a number that is less than <see cref="F:System.UInt32.MinValue" /> or greater than <see cref="F:System.UInt32.MaxValue" />.</exception>
		// Token: 0x06000D3C RID: 3388 RVA: 0x0000B6A0 File Offset: 0x000098A0
		[Token(Token = "0x6000D3C")]
		[Address(RVA = "0xFF7720", Offset = "0xFF6B20", VA = "0x10FF7720")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static uint Parse(string s)
		{
			return 0U;
		}

		/// <summary>Converts the string representation of a number in a specified culture-specific format to its 32-bit unsigned integer equivalent.</summary>
		/// <param name="s">A string that represents the number to convert.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="s" />.</param>
		/// <returns>A 32-bit unsigned integer equivalent to the number specified in <paramref name="s" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="s" /> is not in the correct style.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="s" /> represents a number that is less than <see cref="F:System.UInt32.MinValue" /> or greater than <see cref="F:System.UInt32.MaxValue" />.</exception>
		// Token: 0x06000D3D RID: 3389 RVA: 0x0000B6B8 File Offset: 0x000098B8
		[Token(Token = "0x6000D3D")]
		[Address(RVA = "0xFF7740", Offset = "0xFF6B40", VA = "0x10FF7740")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static uint Parse(string s, IFormatProvider provider)
		{
			return 0U;
		}

		/// <summary>Converts the string representation of a number in a specified style and culture-specific format to its 32-bit unsigned integer equivalent.</summary>
		/// <param name="s">A string representing the number to convert. The string is interpreted by using the style specified by the <paramref name="style" /> parameter.</param>
		/// <param name="style">A bitwise combination of enumeration values that indicates the style elements that can be present in <paramref name="s" />. A typical value to specify is <see cref="F:System.Globalization.NumberStyles.Integer" />.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="s" />.</param>
		/// <returns>A 32-bit unsigned integer equivalent to the number specified in <paramref name="s" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="style" /> is not a <see cref="T:System.Globalization.NumberStyles" /> value.  
		/// -or-  
		/// <paramref name="style" /> is not a combination of <see cref="F:System.Globalization.NumberStyles.AllowHexSpecifier" /> and <see cref="F:System.Globalization.NumberStyles.HexNumber" /> values.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="s" /> is not in a format compliant with <paramref name="style" />.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="s" /> represents a number that is less than <see cref="F:System.UInt32.MinValue" /> or greater than <see cref="F:System.UInt32.MaxValue" />.  
		/// -or-  
		/// <paramref name="s" /> includes non-zero, fractional digits.</exception>
		// Token: 0x06000D3E RID: 3390 RVA: 0x0000B6D0 File Offset: 0x000098D0
		[Token(Token = "0x6000D3E")]
		[Address(RVA = "0xFF7760", Offset = "0xFF6B60", VA = "0x10FF7760")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static uint Parse(string s, NumberStyles style, IFormatProvider provider)
		{
			return 0U;
		}

		/// <summary>Tries to convert the string representation of a number in a specified style and culture-specific format to its 32-bit unsigned integer equivalent. A return value indicates whether the conversion succeeded or failed.</summary>
		/// <param name="s">A string that represents the number to convert. The string is interpreted by using the style specified by the <paramref name="style" /> parameter.</param>
		/// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="s" />. A typical value to specify is <see cref="F:System.Globalization.NumberStyles.Integer" />.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="s" />.</param>
		/// <param name="result">When this method returns, contains the 32-bit unsigned integer value equivalent to the number contained in <paramref name="s" />, if the conversion succeeded, or zero if the conversion failed. The conversion fails if the <paramref name="s" /> parameter is <see langword="null" /> or <see cref="F:System.String.Empty" />, is not in a format compliant with <paramref name="style" />, or represents a number that is less than <see cref="F:System.UInt32.MinValue" /> or greater than <see cref="F:System.UInt32.MaxValue" />. This parameter is passed uninitialized; any value originally supplied in <paramref name="result" /> will be overwritten.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="s" /> was converted successfully; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="style" /> is not a <see cref="T:System.Globalization.NumberStyles" /> value.  
		/// -or-  
		/// <paramref name="style" /> is not a combination of <see cref="F:System.Globalization.NumberStyles.AllowHexSpecifier" /> and <see cref="F:System.Globalization.NumberStyles.HexNumber" /> values.</exception>
		// Token: 0x06000D3F RID: 3391 RVA: 0x0000B6E8 File Offset: 0x000098E8
		[Token(Token = "0x6000D3F")]
		[Address(RVA = "0xFF7E00", Offset = "0xFF7200", VA = "0x10FF7E00")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out uint result)
		{
			return default(bool);
		}

		/// <summary>Returns the <see cref="T:System.TypeCode" /> for value type <see cref="T:System.UInt32" />.</summary>
		/// <returns>The enumerated constant, <see cref="F:System.TypeCode.UInt32" />.</returns>
		// Token: 0x06000D40 RID: 3392 RVA: 0x0000B700 File Offset: 0x00009900
		[Token(Token = "0x6000D40")]
		[Address(RVA = "0x3FB360", Offset = "0x3FA760", VA = "0x103FB360", Slot = "6")]
		public TypeCode GetTypeCode()
		{
			return TypeCode.Empty;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToBoolean(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>
		///   <see langword="true" /> if the value of the current instance is not zero; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000D41 RID: 3393 RVA: 0x0000B718 File Offset: 0x00009918
		[Token(Token = "0x6000D41")]
		[Address(RVA = "0xFF7790", Offset = "0xFF6B90", VA = "0x10FF7790", Slot = "7")]
		bool IConvertible.ToBoolean(IFormatProvider provider)
		{
			return default(bool);
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToChar(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Char" />.</returns>
		// Token: 0x06000D42 RID: 3394 RVA: 0x0000B730 File Offset: 0x00009930
		[Token(Token = "0x6000D42")]
		[Address(RVA = "0xFF7850", Offset = "0xFF6C50", VA = "0x10FF7850", Slot = "8")]
		char IConvertible.ToChar(IFormatProvider provider)
		{
			return '\0';
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToSByte(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to an <see cref="T:System.SByte" />.</returns>
		// Token: 0x06000D43 RID: 3395 RVA: 0x0000B748 File Offset: 0x00009948
		[Token(Token = "0x6000D43")]
		[Address(RVA = "0xFF7B50", Offset = "0xFF6F50", VA = "0x10FF7B50", Slot = "9")]
		sbyte IConvertible.ToSByte(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToByte(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Byte" />.</returns>
		// Token: 0x06000D44 RID: 3396 RVA: 0x0000B760 File Offset: 0x00009960
		[Token(Token = "0x6000D44")]
		[Address(RVA = "0xFF77F0", Offset = "0xFF6BF0", VA = "0x10FF77F0", Slot = "10")]
		byte IConvertible.ToByte(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt16(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to an <see cref="T:System.Int16" />.</returns>
		// Token: 0x06000D45 RID: 3397 RVA: 0x0000B778 File Offset: 0x00009978
		[Token(Token = "0x6000D45")]
		[Address(RVA = "0xFF7A30", Offset = "0xFF6E30", VA = "0x10FF7A30", Slot = "11")]
		short IConvertible.ToInt16(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt16(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.UInt16" />.</returns>
		// Token: 0x06000D46 RID: 3398 RVA: 0x0000B790 File Offset: 0x00009990
		[Token(Token = "0x6000D46")]
		[Address(RVA = "0xFF7C80", Offset = "0xFF7080", VA = "0x10FF7C80", Slot = "12")]
		ushort IConvertible.ToUInt16(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt32(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to an <see cref="T:System.Int32" />.</returns>
		// Token: 0x06000D47 RID: 3399 RVA: 0x0000B7A8 File Offset: 0x000099A8
		[Token(Token = "0x6000D47")]
		[Address(RVA = "0xFF7A90", Offset = "0xFF6E90", VA = "0x10FF7A90", Slot = "13")]
		int IConvertible.ToInt32(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt32(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, unchanged.</returns>
		// Token: 0x06000D48 RID: 3400 RVA: 0x0000B7C0 File Offset: 0x000099C0
		[Token(Token = "0x6000D48")]
		[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660", Slot = "14")]
		uint IConvertible.ToUInt32(IFormatProvider provider)
		{
			return 0U;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt64(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to an <see cref="T:System.Int64" />.</returns>
		// Token: 0x06000D49 RID: 3401 RVA: 0x0000B7D8 File Offset: 0x000099D8
		[Token(Token = "0x6000D49")]
		[Address(RVA = "0xFF7AF0", Offset = "0xFF6EF0", VA = "0x10FF7AF0", Slot = "15")]
		long IConvertible.ToInt64(IFormatProvider provider)
		{
			return 0L;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt64(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.UInt64" />.</returns>
		// Token: 0x06000D4A RID: 3402 RVA: 0x0000B7F0 File Offset: 0x000099F0
		[Token(Token = "0x6000D4A")]
		[Address(RVA = "0xFF7CE0", Offset = "0xFF70E0", VA = "0x10FF7CE0", Slot = "16")]
		ulong IConvertible.ToUInt64(IFormatProvider provider)
		{
			return 0UL;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToSingle(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Single" />.</returns>
		// Token: 0x06000D4B RID: 3403 RVA: 0x0000B808 File Offset: 0x00009A08
		[Token(Token = "0x6000D4B")]
		[Address(RVA = "0xFF7BB0", Offset = "0xFF6FB0", VA = "0x10FF7BB0", Slot = "17")]
		float IConvertible.ToSingle(IFormatProvider provider)
		{
			return 0f;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToDouble(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Double" />.</returns>
		// Token: 0x06000D4C RID: 3404 RVA: 0x0000B820 File Offset: 0x00009A20
		[Token(Token = "0x6000D4C")]
		[Address(RVA = "0xFF79D0", Offset = "0xFF6DD0", VA = "0x10FF79D0", Slot = "18")]
		double IConvertible.ToDouble(IFormatProvider provider)
		{
			return 0.0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToDecimal(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Decimal" />.</returns>
		// Token: 0x06000D4D RID: 3405 RVA: 0x0000B838 File Offset: 0x00009A38
		[Token(Token = "0x6000D4D")]
		[Address(RVA = "0xFF7960", Offset = "0xFF6D60", VA = "0x10FF7960", Slot = "19")]
		decimal IConvertible.ToDecimal(IFormatProvider provider)
		{
			return 0m;
		}

		/// <summary>This conversion is not supported. Attempting to use this method throws an <see cref="T:System.InvalidCastException" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>This conversion is not supported. No value is returned.</returns>
		/// <exception cref="T:System.InvalidCastException">In all cases.</exception>
		// Token: 0x06000D4E RID: 3406 RVA: 0x0000B850 File Offset: 0x00009A50
		[Token(Token = "0x6000D4E")]
		[Address(RVA = "0xFF78B0", Offset = "0xFF6CB0", VA = "0x10FF78B0", Slot = "20")]
		DateTime IConvertible.ToDateTime(IFormatProvider provider)
		{
			return default(DateTime);
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToType(System.Type,System.IFormatProvider)" />.</summary>
		/// <param name="type">The type to which to convert this <see cref="T:System.UInt32" /> value.</param>
		/// <param name="provider">An <see cref="T:System.IFormatProvider" /> implementation that supplies culture-specific information about the format of the returned value.</param>
		/// <returns>The value of the current instance, converted to <paramref name="type" />.</returns>
		// Token: 0x06000D4F RID: 3407 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000D4F")]
		[Address(RVA = "0xFF7C10", Offset = "0xFF7010", VA = "0x10FF7C10", Slot = "22")]
		object IConvertible.ToType(Type type, IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x0400054F RID: 1359
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400054F")]
		private uint m_value;

		/// <summary>Represents the largest possible value of <see cref="T:System.UInt32" />. This field is constant.</summary>
		// Token: 0x04000550 RID: 1360
		[Token(Token = "0x4000550")]
		public const uint MaxValue = 4294967295U;

		/// <summary>Represents the smallest possible value of <see cref="T:System.UInt32" />. This field is constant.</summary>
		// Token: 0x04000551 RID: 1361
		[Token(Token = "0x4000551")]
		public const uint MinValue = 0U;
	}
}
