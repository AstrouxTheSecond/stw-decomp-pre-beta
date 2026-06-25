using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents a 64-bit unsigned integer.</summary>
	// Token: 0x0200014C RID: 332
	[Token(Token = "0x200014C")]
	[Attribute(Name = "CLSCompliantAttribute", RVA = "0x97E0", Offset = "0x8BE0")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x97E0", Offset = "0x8BE0")]
	[Serializable]
	public struct UInt64 : IComparable, IFormattable, IConvertible, IComparable<ulong>, IEquatable<ulong>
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
		///   <paramref name="value" /> is not a <see cref="T:System.UInt64" />.</exception>
		// Token: 0x06000D50 RID: 3408 RVA: 0x0000B868 File Offset: 0x00009A68
		[Token(Token = "0x6000D50")]
		[Address(RVA = "0xFF7E70", Offset = "0xFF7270", VA = "0x10FF7E70", Slot = "4")]
		public int CompareTo(object value)
		{
			return 0;
		}

		/// <summary>Compares this instance to a specified 64-bit unsigned integer and returns an indication of their relative values.</summary>
		/// <param name="value">An unsigned integer to compare.</param>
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
		///   This instance is greater than <paramref name="value" />.</returns>
		// Token: 0x06000D51 RID: 3409 RVA: 0x0000B880 File Offset: 0x00009A80
		[Token(Token = "0x6000D51")]
		[Address(RVA = "0xFF7E30", Offset = "0xFF7230", VA = "0x10FF7E30", Slot = "23")]
		public int CompareTo(ulong value)
		{
			return 0;
		}

		/// <summary>Returns a value indicating whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An object to compare to this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> is an instance of <see cref="T:System.UInt64" /> and equals the value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000D52 RID: 3410 RVA: 0x0000B898 File Offset: 0x00009A98
		[Token(Token = "0x6000D52")]
		[Address(RVA = "0xFF7F40", Offset = "0xFF7340", VA = "0x10FF7F40", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns a value indicating whether this instance is equal to a specified <see cref="T:System.UInt64" /> value.</summary>
		/// <param name="obj">A <see cref="T:System.UInt64" /> value to compare to this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> has the same value as this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000D53 RID: 3411 RVA: 0x0000B8B0 File Offset: 0x00009AB0
		[Token(Token = "0x6000D53")]
		[Address(RVA = "0x82F2D0", Offset = "0x82E6D0", VA = "0x1082F2D0", Slot = "24")]
		public bool Equals(ulong obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06000D54 RID: 3412 RVA: 0x0000B8C8 File Offset: 0x00009AC8
		[Token(Token = "0x6000D54")]
		[Address(RVA = "0x82F2F0", Offset = "0x82E6F0", VA = "0x1082F2F0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation.</summary>
		/// <returns>The string representation of the value of this instance, consisting of a sequence of digits ranging from 0 to 9, without a sign or leading zeroes.</returns>
		// Token: 0x06000D55 RID: 3413 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000D55")]
		[Address(RVA = "0xFF8630", Offset = "0xFF7A30", VA = "0x10FF8630", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation using the specified culture-specific format information.</summary>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>The string representation of the value of this instance, consisting of a sequence of digits ranging from 0 to 9, without a sign or leading zeros.</returns>
		// Token: 0x06000D56 RID: 3414 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000D56")]
		[Address(RVA = "0xFF8600", Offset = "0xFF7A00", VA = "0x10FF8600", Slot = "21")]
		public string ToString(IFormatProvider provider)
		{
			return null;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation using the specified format.</summary>
		/// <param name="format">A numeric format string.</param>
		/// <returns>The string representation of the value of this instance as specified by <paramref name="format" />.</returns>
		/// <exception cref="T:System.FormatException">The <paramref name="format" /> parameter is invalid.</exception>
		// Token: 0x06000D57 RID: 3415 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000D57")]
		[Address(RVA = "0xFF85D0", Offset = "0xFF79D0", VA = "0x10FF85D0")]
		public string ToString(string format)
		{
			return null;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation using the specified format and culture-specific format information.</summary>
		/// <param name="format">A numeric format string.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information about this instance.</param>
		/// <returns>The string representation of the value of this instance as specified by <paramref name="format" /> and <paramref name="provider" />.</returns>
		/// <exception cref="T:System.FormatException">The <paramref name="format" /> parameter is invalid.</exception>
		// Token: 0x06000D58 RID: 3416 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000D58")]
		[Address(RVA = "0xFF8660", Offset = "0xFF7A60", VA = "0x10FF8660", Slot = "5")]
		public string ToString(string format, IFormatProvider provider)
		{
			return null;
		}

		/// <summary>Converts the string representation of a number in a specified culture-specific format to its 64-bit unsigned integer equivalent.</summary>
		/// <param name="s">A string that represents the number to convert.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="s" />.</param>
		/// <returns>A 64-bit unsigned integer equivalent to the number specified in <paramref name="s" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="s" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">The <paramref name="s" /> parameter is not in the correct style.</exception>
		/// <exception cref="T:System.OverflowException">The <paramref name="s" /> parameter represents a number less than <see cref="F:System.UInt64.MinValue" /> or greater than <see cref="F:System.UInt64.MaxValue" />.</exception>
		// Token: 0x06000D59 RID: 3417 RVA: 0x0000B8E0 File Offset: 0x00009AE0
		[Token(Token = "0x6000D59")]
		[Address(RVA = "0xFF7FC0", Offset = "0xFF73C0", VA = "0x10FF7FC0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ulong Parse(string s, IFormatProvider provider)
		{
			return 0UL;
		}

		/// <summary>Converts the string representation of a number in a specified style and culture-specific format to its 64-bit unsigned integer equivalent.</summary>
		/// <param name="s">A string that represents the number to convert. The string is interpreted by using the style specified by the <paramref name="style" /> parameter.</param>
		/// <param name="style">A bitwise combination of enumeration values that indicates the style elements that can be present in <paramref name="s" />. A typical value to specify is <see cref="F:System.Globalization.NumberStyles.Integer" />.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="s" />.</param>
		/// <returns>A 64-bit unsigned integer equivalent to the number specified in <paramref name="s" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="s" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="style" /> is not a <see cref="T:System.Globalization.NumberStyles" /> value.  
		/// -or-  
		/// <paramref name="style" /> is not a combination of <see cref="F:System.Globalization.NumberStyles.AllowHexSpecifier" /> and <see cref="F:System.Globalization.NumberStyles.HexNumber" /> values.</exception>
		/// <exception cref="T:System.FormatException">The <paramref name="s" /> parameter is not in a format compliant with <paramref name="style" />.</exception>
		/// <exception cref="T:System.OverflowException">The <paramref name="s" /> parameter represents a number less than <see cref="F:System.UInt64.MinValue" /> or greater than <see cref="F:System.UInt64.MaxValue" />.  
		///  -or-  
		///  <paramref name="s" /> includes non-zero, fractional digits.</exception>
		// Token: 0x06000D5A RID: 3418 RVA: 0x0000B8F8 File Offset: 0x00009AF8
		[Token(Token = "0x6000D5A")]
		[Address(RVA = "0xFF7FE0", Offset = "0xFF73E0", VA = "0x10FF7FE0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ulong Parse(string s, NumberStyles style, IFormatProvider provider)
		{
			return 0UL;
		}

		/// <summary>Tries to convert the string representation of a number in a specified style and culture-specific format to its 64-bit unsigned integer equivalent. A return value indicates whether the conversion succeeded or failed.</summary>
		/// <param name="s">A string that represents the number to convert. The string is interpreted by using the style specified by the <paramref name="style" /> parameter.</param>
		/// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="s" />. A typical value to specify is <see cref="F:System.Globalization.NumberStyles.Integer" />.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="s" />.</param>
		/// <param name="result">When this method returns, contains the 64-bit unsigned integer value equivalent to the number contained in <paramref name="s" />, if the conversion succeeded, or zero if the conversion failed. The conversion fails if the <paramref name="s" /> parameter is <see langword="null" /> or <see cref="F:System.String.Empty" />, is not in a format compliant with <paramref name="style" />, or represents a number less than <see cref="F:System.UInt64.MinValue" /> or greater than <see cref="F:System.UInt64.MaxValue" />. This parameter is passed uninitialized; any value originally supplied in <paramref name="result" /> will be overwritten.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="s" /> was converted successfully; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="style" /> is not a <see cref="T:System.Globalization.NumberStyles" /> value.  
		/// -or-  
		/// <paramref name="style" /> is not a combination of <see cref="F:System.Globalization.NumberStyles.AllowHexSpecifier" /> and <see cref="F:System.Globalization.NumberStyles.HexNumber" /> values.</exception>
		// Token: 0x06000D5B RID: 3419 RVA: 0x0000B910 File Offset: 0x00009B10
		[Token(Token = "0x6000D5B")]
		[Address(RVA = "0xFF8690", Offset = "0xFF7A90", VA = "0x10FF8690")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out ulong result)
		{
			return default(bool);
		}

		/// <summary>Returns the <see cref="T:System.TypeCode" /> for value type <see cref="T:System.UInt64" />.</summary>
		/// <returns>The enumerated constant, <see cref="F:System.TypeCode.UInt64" />.</returns>
		// Token: 0x06000D5C RID: 3420 RVA: 0x0000B928 File Offset: 0x00009B28
		[Token(Token = "0x6000D5C")]
		[Address(RVA = "0x1EFD10", Offset = "0x1EF110", VA = "0x101EFD10", Slot = "6")]
		public TypeCode GetTypeCode()
		{
			return TypeCode.Empty;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToBoolean(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>
		///   <see langword="true" /> if the value of the current instance is not zero; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000D5D RID: 3421 RVA: 0x0000B940 File Offset: 0x00009B40
		[Token(Token = "0x6000D5D")]
		[Address(RVA = "0xFF8010", Offset = "0xFF7410", VA = "0x10FF8010", Slot = "7")]
		bool IConvertible.ToBoolean(IFormatProvider provider)
		{
			return default(bool);
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToChar(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Char" />.</returns>
		// Token: 0x06000D5E RID: 3422 RVA: 0x0000B958 File Offset: 0x00009B58
		[Token(Token = "0x6000D5E")]
		[Address(RVA = "0xFF80D0", Offset = "0xFF74D0", VA = "0x10FF80D0", Slot = "8")]
		char IConvertible.ToChar(IFormatProvider provider)
		{
			return '\0';
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToSByte(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to an <see cref="T:System.SByte" />.</returns>
		// Token: 0x06000D5F RID: 3423 RVA: 0x0000B970 File Offset: 0x00009B70
		[Token(Token = "0x6000D5F")]
		[Address(RVA = "0xFF83D0", Offset = "0xFF77D0", VA = "0x10FF83D0", Slot = "9")]
		sbyte IConvertible.ToSByte(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToByte(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Byte" />.</returns>
		// Token: 0x06000D60 RID: 3424 RVA: 0x0000B988 File Offset: 0x00009B88
		[Token(Token = "0x6000D60")]
		[Address(RVA = "0xFF8070", Offset = "0xFF7470", VA = "0x10FF8070", Slot = "10")]
		byte IConvertible.ToByte(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt16(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to an <see cref="T:System.Int16" />.</returns>
		// Token: 0x06000D61 RID: 3425 RVA: 0x0000B9A0 File Offset: 0x00009BA0
		[Token(Token = "0x6000D61")]
		[Address(RVA = "0xFF82B0", Offset = "0xFF76B0", VA = "0x10FF82B0", Slot = "11")]
		short IConvertible.ToInt16(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt16(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.UInt16" />.</returns>
		// Token: 0x06000D62 RID: 3426 RVA: 0x0000B9B8 File Offset: 0x00009BB8
		[Token(Token = "0x6000D62")]
		[Address(RVA = "0xFF8510", Offset = "0xFF7910", VA = "0x10FF8510", Slot = "12")]
		ushort IConvertible.ToUInt16(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt32(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to an <see cref="T:System.Int32" />.</returns>
		// Token: 0x06000D63 RID: 3427 RVA: 0x0000B9D0 File Offset: 0x00009BD0
		[Token(Token = "0x6000D63")]
		[Address(RVA = "0xFF8310", Offset = "0xFF7710", VA = "0x10FF8310", Slot = "13")]
		int IConvertible.ToInt32(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt32(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.UInt32" />.</returns>
		// Token: 0x06000D64 RID: 3428 RVA: 0x0000B9E8 File Offset: 0x00009BE8
		[Token(Token = "0x6000D64")]
		[Address(RVA = "0xFF8570", Offset = "0xFF7970", VA = "0x10FF8570", Slot = "14")]
		uint IConvertible.ToUInt32(IFormatProvider provider)
		{
			return 0U;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt64(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to an <see cref="T:System.Int64" />.</returns>
		// Token: 0x06000D65 RID: 3429 RVA: 0x0000BA00 File Offset: 0x00009C00
		[Token(Token = "0x6000D65")]
		[Address(RVA = "0xFF8370", Offset = "0xFF7770", VA = "0x10FF8370", Slot = "15")]
		long IConvertible.ToInt64(IFormatProvider provider)
		{
			return 0L;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt64(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, unchanged.</returns>
		// Token: 0x06000D66 RID: 3430 RVA: 0x0000BA18 File Offset: 0x00009C18
		[Token(Token = "0x6000D66")]
		[Address(RVA = "0x72FA00", Offset = "0x72EE00", VA = "0x1072FA00", Slot = "16")]
		ulong IConvertible.ToUInt64(IFormatProvider provider)
		{
			return 0UL;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToSingle(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Single" />.</returns>
		// Token: 0x06000D67 RID: 3431 RVA: 0x0000BA30 File Offset: 0x00009C30
		[Token(Token = "0x6000D67")]
		[Address(RVA = "0xFF8430", Offset = "0xFF7830", VA = "0x10FF8430", Slot = "17")]
		float IConvertible.ToSingle(IFormatProvider provider)
		{
			return 0f;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToDouble(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Double" />.</returns>
		// Token: 0x06000D68 RID: 3432 RVA: 0x0000BA48 File Offset: 0x00009C48
		[Token(Token = "0x6000D68")]
		[Address(RVA = "0xFF8250", Offset = "0xFF7650", VA = "0x10FF8250", Slot = "18")]
		double IConvertible.ToDouble(IFormatProvider provider)
		{
			return 0.0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToDecimal(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Decimal" />.</returns>
		// Token: 0x06000D69 RID: 3433 RVA: 0x0000BA60 File Offset: 0x00009C60
		[Token(Token = "0x6000D69")]
		[Address(RVA = "0xFF81E0", Offset = "0xFF75E0", VA = "0x10FF81E0", Slot = "19")]
		decimal IConvertible.ToDecimal(IFormatProvider provider)
		{
			return 0m;
		}

		/// <summary>This conversion is not supported. Attempting to use this method throws an <see cref="T:System.InvalidCastException" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>This conversion is not supported. No value is returned.</returns>
		/// <exception cref="T:System.InvalidCastException">In all cases.</exception>
		// Token: 0x06000D6A RID: 3434 RVA: 0x0000BA78 File Offset: 0x00009C78
		[Token(Token = "0x6000D6A")]
		[Address(RVA = "0xFF8130", Offset = "0xFF7530", VA = "0x10FF8130", Slot = "20")]
		DateTime IConvertible.ToDateTime(IFormatProvider provider)
		{
			return default(DateTime);
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToType(System.Type,System.IFormatProvider)" />.</summary>
		/// <param name="type">The type to which to convert this <see cref="T:System.UInt64" /> value.</param>
		/// <param name="provider">An <see cref="T:System.IFormatProvider" /> implementation that supplies information about the format of the returned value.</param>
		/// <returns>The value of the current instance, converted to <paramref name="type" />.</returns>
		// Token: 0x06000D6B RID: 3435 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000D6B")]
		[Address(RVA = "0xFF8490", Offset = "0xFF7890", VA = "0x10FF8490", Slot = "22")]
		object IConvertible.ToType(Type type, IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x04000552 RID: 1362
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000552")]
		private ulong m_value;

		/// <summary>Represents the largest possible value of <see cref="T:System.UInt64" />. This field is constant.</summary>
		// Token: 0x04000553 RID: 1363
		[Token(Token = "0x4000553")]
		public const ulong MaxValue = 18446744073709551615UL;

		/// <summary>Represents the smallest possible value of <see cref="T:System.UInt64" />. This field is constant.</summary>
		// Token: 0x04000554 RID: 1364
		[Token(Token = "0x4000554")]
		public const ulong MinValue = 0UL;
	}
}
