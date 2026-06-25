using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents an 8-bit signed integer.</summary>
	// Token: 0x0200012C RID: 300
	[Token(Token = "0x200012C")]
	[Attribute(Name = "CLSCompliantAttribute", RVA = "0x97E0", Offset = "0x8BE0")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x97E0", Offset = "0x8BE0")]
	[Serializable]
	public struct SByte : IComparable, IFormattable, IConvertible, IComparable<sbyte>, IEquatable<sbyte>
	{
		/// <summary>Compares this instance to a specified object and returns an indication of their relative values.</summary>
		/// <param name="obj">An object to compare, or <see langword="null" />.</param>
		/// <returns>A signed number indicating the relative values of this instance and <paramref name="obj" />.  
		///   Return Value  
		///
		///   Description  
		///
		///   Less than zero  
		///
		///   This instance is less than <paramref name="obj" />.  
		///
		///   Zero  
		///
		///   This instance is equal to <paramref name="obj" />.  
		///
		///   Greater than zero  
		///
		///   This instance is greater than <paramref name="obj" />.  
		///
		///  -or-  
		///
		///  <paramref name="obj" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="obj" /> is not an <see cref="T:System.SByte" />.</exception>
		// Token: 0x06000AB7 RID: 2743 RVA: 0x00009780 File Offset: 0x00007980
		[Token(Token = "0x6000AB7")]
		[Address(RVA = "0x9D1A20", Offset = "0x9D0E20", VA = "0x109D1A20", Slot = "4")]
		public int CompareTo(object obj)
		{
			return 0;
		}

		/// <summary>Compares this instance to a specified 8-bit signed integer and returns an indication of their relative values.</summary>
		/// <param name="value">An 8-bit signed integer to compare.</param>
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
		// Token: 0x06000AB8 RID: 2744 RVA: 0x00009798 File Offset: 0x00007998
		[Token(Token = "0x6000AB8")]
		[Address(RVA = "0x9D1A00", Offset = "0x9D0E00", VA = "0x109D1A00", Slot = "23")]
		public int CompareTo(sbyte value)
		{
			return 0;
		}

		/// <summary>Returns a value indicating whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An object to compare with this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> is an instance of <see cref="T:System.SByte" /> and equals the value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000AB9 RID: 2745 RVA: 0x000097B0 File Offset: 0x000079B0
		[Token(Token = "0x6000AB9")]
		[Address(RVA = "0x9D1AD0", Offset = "0x9D0ED0", VA = "0x109D1AD0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns a value indicating whether this instance is equal to a specified <see cref="T:System.SByte" /> value.</summary>
		/// <param name="obj">An <see cref="T:System.SByte" /> value to compare to this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> has the same value as this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000ABA RID: 2746 RVA: 0x000097C8 File Offset: 0x000079C8
		[Token(Token = "0x6000ABA")]
		[Address(RVA = "0x9959F0", Offset = "0x994DF0", VA = "0x109959F0", Slot = "24")]
		public bool Equals(sbyte obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06000ABB RID: 2747 RVA: 0x000097E0 File Offset: 0x000079E0
		[Token(Token = "0x6000ABB")]
		[Address(RVA = "0x9D1B40", Offset = "0x9D0F40", VA = "0x109D1B40", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation.</summary>
		/// <returns>The string representation of the value of this instance, consisting of a negative sign if the value is negative, and a sequence of digits ranging from 0 to 9 with no leading zeroes.</returns>
		// Token: 0x06000ABC RID: 2748 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000ABC")]
		[Address(RVA = "0x9D2400", Offset = "0x9D1800", VA = "0x109D2400", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation using the specified culture-specific format information.</summary>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>The string representation of the value of this instance, as specified by <paramref name="provider" />.</returns>
		// Token: 0x06000ABD RID: 2749 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000ABD")]
		[Address(RVA = "0x9D2350", Offset = "0x9D1750", VA = "0x109D2350", Slot = "21")]
		public string ToString(IFormatProvider provider)
		{
			return null;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation, using the specified format.</summary>
		/// <param name="format">A standard or custom numeric format string.</param>
		/// <returns>The string representation of the value of this instance as specified by <paramref name="format" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="format" /> is invalid.</exception>
		// Token: 0x06000ABE RID: 2750 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000ABE")]
		[Address(RVA = "0x9D2260", Offset = "0x9D1660", VA = "0x109D2260")]
		public string ToString(string format)
		{
			return null;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation using the specified format and culture-specific format information.</summary>
		/// <param name="format">A standard or custom numeric format string.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>The string representation of the value of this instance as specified by <paramref name="format" /> and <paramref name="provider" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="format" /> is invalid.</exception>
		// Token: 0x06000ABF RID: 2751 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000ABF")]
		[Address(RVA = "0x9D2380", Offset = "0x9D1780", VA = "0x109D2380", Slot = "5")]
		public string ToString(string format, IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000AC0")]
		[Address(RVA = "0x9D22E0", Offset = "0x9D16E0", VA = "0x109D22E0")]
		private string ToString(string format, NumberFormatInfo info)
		{
			return null;
		}

		/// <summary>Converts the string representation of a number in a specified culture-specific format to its 8-bit signed integer equivalent.</summary>
		/// <param name="s">A string that represents a number to convert. The string is interpreted using the <see cref="F:System.Globalization.NumberStyles.Integer" /> style.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="s" />. If <paramref name="provider" /> is <see langword="null" />, the thread current culture is used.</param>
		/// <returns>An 8-bit signed integer that is equivalent to the number specified in <paramref name="s" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="s" /> is not in the correct format.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="s" /> represents a number less than <see cref="F:System.SByte.MinValue" /> or greater than <see cref="F:System.SByte.MaxValue" />.</exception>
		// Token: 0x06000AC1 RID: 2753 RVA: 0x000097F8 File Offset: 0x000079F8
		[Token(Token = "0x6000AC1")]
		[Address(RVA = "0x9D1B90", Offset = "0x9D0F90", VA = "0x109D1B90")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static sbyte Parse(string s, IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>Converts the string representation of a number that is in a specified style and culture-specific format to its 8-bit signed equivalent.</summary>
		/// <param name="s">A string that contains the number to convert. The string is interpreted by using the style specified by <paramref name="style" />.</param>
		/// <param name="style">A bitwise combination of the enumeration values that indicates the style elements that can be present in <paramref name="s" />. A typical value to specify is <see cref="F:System.Globalization.NumberStyles.Integer" />.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="s" />. If <paramref name="provider" /> is <see langword="null" />, the thread current culture is used.</param>
		/// <returns>An 8-bit signed byte value that is equivalent to the number specified in the <paramref name="s" /> parameter.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="style" /> is not a <see cref="T:System.Globalization.NumberStyles" /> value.  
		/// -or-  
		/// <paramref name="style" /> is not a combination of <see cref="F:System.Globalization.NumberStyles.AllowHexSpecifier" /> and <see cref="F:System.Globalization.NumberStyles.HexNumber" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="s" /> is not in a format that is compliant with <paramref name="style" />.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="s" /> represents a number that is less than <see cref="F:System.SByte.MinValue" /> or greater than <see cref="F:System.SByte.MaxValue" />.  
		/// -or-  
		/// <paramref name="s" /> includes non-zero, fractional digits.</exception>
		// Token: 0x06000AC2 RID: 2754 RVA: 0x00009810 File Offset: 0x00007A10
		[Token(Token = "0x6000AC2")]
		[Address(RVA = "0x9D1B60", Offset = "0x9D0F60", VA = "0x109D1B60")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static sbyte Parse(string s, NumberStyles style, IFormatProvider provider)
		{
			return 0;
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x00009828 File Offset: 0x00007A28
		[Token(Token = "0x6000AC3")]
		[Address(RVA = "0x9D1BB0", Offset = "0x9D0FB0", VA = "0x109D1BB0")]
		private static sbyte Parse(string s, NumberStyles style, NumberFormatInfo info)
		{
			return 0;
		}

		/// <summary>Tries to convert the string representation of a number in a specified style and culture-specific format to its <see cref="T:System.SByte" /> equivalent, and returns a value that indicates whether the conversion succeeded.</summary>
		/// <param name="s">A string representing a number to convert.</param>
		/// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="s" />. A typical value to specify is <see cref="F:System.Globalization.NumberStyles.Integer" />.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="s" />.</param>
		/// <param name="result">When this method returns, contains the 8-bit signed integer value equivalent to the number contained in <paramref name="s" />, if the conversion succeeded, or zero if the conversion failed. The conversion fails if the <paramref name="s" /> parameter is <see langword="null" /> or <see cref="F:System.String.Empty" />, is not in a format compliant with <paramref name="style" />, or represents a number less than <see cref="F:System.SByte.MinValue" /> or greater than <see cref="F:System.SByte.MaxValue" />. This parameter is passed uninitialized; any value originally supplied in <paramref name="result" /> will be overwritten.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="s" /> was converted successfully; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="style" /> is not a <see cref="T:System.Globalization.NumberStyles" /> value.  
		/// -or-  
		/// <paramref name="style" /> is not a combination of <see cref="F:System.Globalization.NumberStyles.AllowHexSpecifier" /> and <see cref="F:System.Globalization.NumberStyles.HexNumber" /> values.</exception>
		// Token: 0x06000AC4 RID: 2756 RVA: 0x00009840 File Offset: 0x00007A40
		[Token(Token = "0x6000AC4")]
		[Address(RVA = "0x9D24A0", Offset = "0x9D18A0", VA = "0x109D24A0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out sbyte result)
		{
			return default(bool);
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x00009858 File Offset: 0x00007A58
		[Token(Token = "0x6000AC5")]
		[Address(RVA = "0x9D2430", Offset = "0x9D1830", VA = "0x109D2430")]
		private static bool TryParse(string s, NumberStyles style, NumberFormatInfo info, out sbyte result)
		{
			return default(bool);
		}

		/// <summary>Returns the <see cref="T:System.TypeCode" /> for value type <see cref="T:System.SByte" />.</summary>
		/// <returns>The enumerated constant, <see cref="F:System.TypeCode.SByte" />.</returns>
		// Token: 0x06000AC6 RID: 2758 RVA: 0x00009870 File Offset: 0x00007A70
		[Token(Token = "0x6000AC6")]
		[Address(RVA = "0x451220", Offset = "0x450620", VA = "0x10451220", Slot = "6")]
		public TypeCode GetTypeCode()
		{
			return TypeCode.Empty;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToBoolean(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is unused.</param>
		/// <returns>
		///   <see langword="true" /> if the value of the current instance is not zero; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000AC7 RID: 2759 RVA: 0x00009888 File Offset: 0x00007A88
		[Token(Token = "0x6000AC7")]
		[Address(RVA = "0x9D1D00", Offset = "0x9D1100", VA = "0x109D1D00", Slot = "7")]
		bool IConvertible.ToBoolean(IFormatProvider provider)
		{
			return default(bool);
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToChar(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Char" />.</returns>
		// Token: 0x06000AC8 RID: 2760 RVA: 0x000098A0 File Offset: 0x00007AA0
		[Token(Token = "0x6000AC8")]
		[Address(RVA = "0x9D1DC0", Offset = "0x9D11C0", VA = "0x109D1DC0", Slot = "8")]
		char IConvertible.ToChar(IFormatProvider provider)
		{
			return '\0';
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToSByte(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, unchanged.</returns>
		// Token: 0x06000AC9 RID: 2761 RVA: 0x000098B8 File Offset: 0x00007AB8
		[Token(Token = "0x6000AC9")]
		[Address(RVA = "0x916F40", Offset = "0x916340", VA = "0x10916F40", Slot = "9")]
		sbyte IConvertible.ToSByte(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToByte(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is unused.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Byte" />.</returns>
		// Token: 0x06000ACA RID: 2762 RVA: 0x000098D0 File Offset: 0x00007AD0
		[Token(Token = "0x6000ACA")]
		[Address(RVA = "0x9D1D60", Offset = "0x9D1160", VA = "0x109D1D60", Slot = "10")]
		byte IConvertible.ToByte(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt16(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to an <see cref="T:System.Int16" />.</returns>
		// Token: 0x06000ACB RID: 2763 RVA: 0x000098E8 File Offset: 0x00007AE8
		[Token(Token = "0x6000ACB")]
		[Address(RVA = "0x9D1FA0", Offset = "0x9D13A0", VA = "0x109D1FA0", Slot = "11")]
		short IConvertible.ToInt16(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt16(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.UInt16" />.</returns>
		// Token: 0x06000ACC RID: 2764 RVA: 0x00009900 File Offset: 0x00007B00
		[Token(Token = "0x6000ACC")]
		[Address(RVA = "0x9D2140", Offset = "0x9D1540", VA = "0x109D2140", Slot = "12")]
		ushort IConvertible.ToUInt16(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt32(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to an <see cref="T:System.Int32" />.</returns>
		// Token: 0x06000ACD RID: 2765 RVA: 0x00009918 File Offset: 0x00007B18
		[Token(Token = "0x6000ACD")]
		[Address(RVA = "0x9D2000", Offset = "0x9D1400", VA = "0x109D2000", Slot = "13")]
		int IConvertible.ToInt32(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt32(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.UInt32" />.</returns>
		// Token: 0x06000ACE RID: 2766 RVA: 0x00009930 File Offset: 0x00007B30
		[Token(Token = "0x6000ACE")]
		[Address(RVA = "0x9D21A0", Offset = "0x9D15A0", VA = "0x109D21A0", Slot = "14")]
		uint IConvertible.ToUInt32(IFormatProvider provider)
		{
			return 0U;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt64(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to an <see cref="T:System.Int64" />.</returns>
		// Token: 0x06000ACF RID: 2767 RVA: 0x00009948 File Offset: 0x00007B48
		[Token(Token = "0x6000ACF")]
		[Address(RVA = "0x9D2010", Offset = "0x9D1410", VA = "0x109D2010", Slot = "15")]
		long IConvertible.ToInt64(IFormatProvider provider)
		{
			return 0L;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt64(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.UInt64" />.</returns>
		// Token: 0x06000AD0 RID: 2768 RVA: 0x00009960 File Offset: 0x00007B60
		[Token(Token = "0x6000AD0")]
		[Address(RVA = "0x9D2200", Offset = "0x9D1600", VA = "0x109D2200", Slot = "16")]
		ulong IConvertible.ToUInt64(IFormatProvider provider)
		{
			return 0UL;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToSingle(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Single" />.</returns>
		// Token: 0x06000AD1 RID: 2769 RVA: 0x00009978 File Offset: 0x00007B78
		[Token(Token = "0x6000AD1")]
		[Address(RVA = "0x9D2070", Offset = "0x9D1470", VA = "0x109D2070", Slot = "17")]
		float IConvertible.ToSingle(IFormatProvider provider)
		{
			return 0f;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToDouble(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Double" />.</returns>
		// Token: 0x06000AD2 RID: 2770 RVA: 0x00009990 File Offset: 0x00007B90
		[Token(Token = "0x6000AD2")]
		[Address(RVA = "0x9D1F40", Offset = "0x9D1340", VA = "0x109D1F40", Slot = "18")]
		double IConvertible.ToDouble(IFormatProvider provider)
		{
			return 0.0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToDecimal(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is unused.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Decimal" />.</returns>
		// Token: 0x06000AD3 RID: 2771 RVA: 0x000099A8 File Offset: 0x00007BA8
		[Token(Token = "0x6000AD3")]
		[Address(RVA = "0x9D1ED0", Offset = "0x9D12D0", VA = "0x109D1ED0", Slot = "19")]
		decimal IConvertible.ToDecimal(IFormatProvider provider)
		{
			return 0m;
		}

		/// <summary>This conversion is not supported. Attempting to do so throws an <see cref="T:System.InvalidCastException" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>None. This conversion is not supported.</returns>
		/// <exception cref="T:System.InvalidCastException">In all cases.</exception>
		// Token: 0x06000AD4 RID: 2772 RVA: 0x000099C0 File Offset: 0x00007BC0
		[Token(Token = "0x6000AD4")]
		[Address(RVA = "0x9D1E20", Offset = "0x9D1220", VA = "0x109D1E20", Slot = "20")]
		DateTime IConvertible.ToDateTime(IFormatProvider provider)
		{
			return default(DateTime);
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToType(System.Type,System.IFormatProvider)" />.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> to which to convert this <see cref="T:System.SByte" /> value.</param>
		/// <param name="provider">A <see cref="T:System.IFormatProvider" /> implementation that provides information about the format of the returned value.</param>
		/// <returns>The value of the current instance, converted to an object of type <paramref name="type" />.</returns>
		// Token: 0x06000AD5 RID: 2773 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000AD5")]
		[Address(RVA = "0x9D20D0", Offset = "0x9D14D0", VA = "0x109D20D0", Slot = "22")]
		object IConvertible.ToType(Type type, IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x04000497 RID: 1175
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000497")]
		private sbyte m_value;

		/// <summary>Represents the largest possible value of <see cref="T:System.SByte" />. This field is constant.</summary>
		// Token: 0x04000498 RID: 1176
		[Token(Token = "0x4000498")]
		public const sbyte MaxValue = 127;

		/// <summary>Represents the smallest possible value of <see cref="T:System.SByte" />. This field is constant.</summary>
		// Token: 0x04000499 RID: 1177
		[Token(Token = "0x4000499")]
		public const sbyte MinValue = -128;
	}
}
