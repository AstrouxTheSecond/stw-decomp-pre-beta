using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents a 16-bit unsigned integer.</summary>
	// Token: 0x0200014A RID: 330
	[Token(Token = "0x200014A")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x26A50", Offset = "0x25E50")]
	[Attribute(Name = "CLSCompliantAttribute", RVA = "0x26A50", Offset = "0x25E50")]
	[Serializable]
	public struct UInt16 : IComparable, IFormattable, IConvertible, IComparable<ushort>, IEquatable<ushort>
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
		///   <paramref name="value" /> is not a <see cref="T:System.UInt16" />.</exception>
		// Token: 0x06000D15 RID: 3349 RVA: 0x0000B3D0 File Offset: 0x000095D0
		[Token(Token = "0x6000D15")]
		[Address(RVA = "0xFF6C00", Offset = "0xFF6000", VA = "0x10FF6C00", Slot = "4")]
		public int CompareTo(object value)
		{
			return 0;
		}

		/// <summary>Compares this instance to a specified 16-bit unsigned integer and returns an indication of their relative values.</summary>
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
		// Token: 0x06000D16 RID: 3350 RVA: 0x0000B3E8 File Offset: 0x000095E8
		[Token(Token = "0x6000D16")]
		[Address(RVA = "0x998600", Offset = "0x997A00", VA = "0x10998600", Slot = "23")]
		public int CompareTo(ushort value)
		{
			return 0;
		}

		/// <summary>Returns a value indicating whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An object to compare to this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> is an instance of <see cref="T:System.UInt16" /> and equals the value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000D17 RID: 3351 RVA: 0x0000B400 File Offset: 0x00009600
		[Token(Token = "0x6000D17")]
		[Address(RVA = "0xFF6CB0", Offset = "0xFF60B0", VA = "0x10FF6CB0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns a value indicating whether this instance is equal to a specified <see cref="T:System.UInt16" /> value.</summary>
		/// <param name="obj">A 16-bit unsigned integer to compare to this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> has the same value as this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000D18 RID: 3352 RVA: 0x0000B418 File Offset: 0x00009618
		[Token(Token = "0x6000D18")]
		[Address(RVA = "0x82DD60", Offset = "0x82D160", VA = "0x1082DD60", Slot = "24")]
		public bool Equals(ushort obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06000D19 RID: 3353 RVA: 0x0000B430 File Offset: 0x00009630
		[Token(Token = "0x6000D19")]
		[Address(RVA = "0x4267B0", Offset = "0x425BB0", VA = "0x104267B0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation.</summary>
		/// <returns>The string representation of the value of this instance, which consists of a sequence of digits ranging from 0 to 9, without a sign or leading zeros.</returns>
		// Token: 0x06000D1A RID: 3354 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000D1A")]
		[Address(RVA = "0xFF74A0", Offset = "0xFF68A0", VA = "0x10FF74A0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation using the specified culture-specific format information.</summary>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>The string representation of the value of this instance, which consists of a sequence of digits ranging from 0 to 9, without a sign or leading zeros.</returns>
		// Token: 0x06000D1B RID: 3355 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000D1B")]
		[Address(RVA = "0xFF74D0", Offset = "0xFF68D0", VA = "0x10FF74D0", Slot = "21")]
		public string ToString(IFormatProvider provider)
		{
			return null;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation using the specified format.</summary>
		/// <param name="format">A numeric format string.</param>
		/// <returns>The string representation of the value of this instance as specified by <paramref name="format" />.</returns>
		/// <exception cref="T:System.FormatException">The <paramref name="format" /> parameter is invalid.</exception>
		// Token: 0x06000D1C RID: 3356 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000D1C")]
		[Address(RVA = "0xFF7470", Offset = "0xFF6870", VA = "0x10FF7470")]
		public string ToString(string format)
		{
			return null;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation using the specified format and culture-specific format information.</summary>
		/// <param name="format">A numeric format string.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>The string representation of the value of this instance, as specified by <paramref name="format" /> and <paramref name="provider" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="format" /> is invalid.</exception>
		// Token: 0x06000D1D RID: 3357 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000D1D")]
		[Address(RVA = "0xFF7500", Offset = "0xFF6900", VA = "0x10FF7500", Slot = "5")]
		public string ToString(string format, IFormatProvider provider)
		{
			return null;
		}

		/// <summary>Converts the string representation of a number in a specified culture-specific format to its 16-bit unsigned integer equivalent.</summary>
		/// <param name="s">A string that represents the number to convert.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="s" />.</param>
		/// <returns>A 16-bit unsigned integer equivalent to the number specified in <paramref name="s" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="s" /> is not in the correct format.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="s" /> represents a number less than <see cref="F:System.UInt16.MinValue" /> or greater than <see cref="F:System.UInt16.MaxValue" />.</exception>
		// Token: 0x06000D1E RID: 3358 RVA: 0x0000B448 File Offset: 0x00009648
		[Token(Token = "0x6000D1E")]
		[Address(RVA = "0xFF6E60", Offset = "0xFF6260", VA = "0x10FF6E60")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ushort Parse(string s, IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>Converts the string representation of a number in a specified style and culture-specific format to its 16-bit unsigned integer equivalent.</summary>
		/// <param name="s">A string that represents the number to convert. The string is interpreted by using the style specified by the <paramref name="style" /> parameter.</param>
		/// <param name="style">A bitwise combination of enumeration values that indicate the style elements that can be present in <paramref name="s" />. A typical value to specify is <see cref="F:System.Globalization.NumberStyles.Integer" />.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="s" />.</param>
		/// <returns>A 16-bit unsigned integer equivalent to the number specified in <paramref name="s" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="style" /> is not a <see cref="T:System.Globalization.NumberStyles" /> value.  
		/// -or-  
		/// <paramref name="style" /> is not a combination of <see cref="F:System.Globalization.NumberStyles.AllowHexSpecifier" /> and <see cref="F:System.Globalization.NumberStyles.HexNumber" /> values.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="s" /> is not in a format compliant with <paramref name="style" />.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="s" /> represents a number that is less than <see cref="F:System.UInt16.MinValue" /> or greater than <see cref="F:System.UInt16.MaxValue" />.  
		/// -or-  
		/// <paramref name="s" /> includes non-zero, fractional digits.</exception>
		// Token: 0x06000D1F RID: 3359 RVA: 0x0000B460 File Offset: 0x00009660
		[Token(Token = "0x6000D1F")]
		[Address(RVA = "0xFF6E80", Offset = "0xFF6280", VA = "0x10FF6E80")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ushort Parse(string s, NumberStyles style, IFormatProvider provider)
		{
			return 0;
		}

		// Token: 0x06000D20 RID: 3360 RVA: 0x0000B478 File Offset: 0x00009678
		[Token(Token = "0x6000D20")]
		[Address(RVA = "0xFF6D20", Offset = "0xFF6120", VA = "0x10FF6D20")]
		private static ushort Parse(string s, NumberStyles style, NumberFormatInfo info)
		{
			return 0;
		}

		/// <summary>Tries to convert the string representation of a number in a specified style and culture-specific format to its 16-bit unsigned integer equivalent. A return value indicates whether the conversion succeeded or failed.</summary>
		/// <param name="s">A string that represents the number to convert. The string is interpreted by using the style specified by the <paramref name="style" /> parameter.</param>
		/// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="s" />. A typical value to specify is <see cref="F:System.Globalization.NumberStyles.Integer" />.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="s" />.</param>
		/// <param name="result">When this method returns, contains the 16-bit unsigned integer value equivalent to the number contained in <paramref name="s" />, if the conversion succeeded, or zero if the conversion failed. The conversion fails if the <paramref name="s" /> parameter is <see langword="null" /> or <see cref="F:System.String.Empty" />, is not in a format compliant with <paramref name="style" />, or represents a number less than <see cref="F:System.UInt16.MinValue" /> or greater than <see cref="F:System.UInt16.MaxValue" />. This parameter is passed uninitialized; any value originally supplied in <paramref name="result" /> will be overwritten.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="s" /> was converted successfully; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="style" /> is not a <see cref="T:System.Globalization.NumberStyles" /> value.  
		/// -or-  
		/// <paramref name="style" /> is not a combination of <see cref="F:System.Globalization.NumberStyles.AllowHexSpecifier" /> and <see cref="F:System.Globalization.NumberStyles.HexNumber" /> values.</exception>
		// Token: 0x06000D21 RID: 3361 RVA: 0x0000B490 File Offset: 0x00009690
		[Token(Token = "0x6000D21")]
		[Address(RVA = "0xFF7580", Offset = "0xFF6980", VA = "0x10FF7580")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out ushort result)
		{
			return default(bool);
		}

		// Token: 0x06000D22 RID: 3362 RVA: 0x0000B4A8 File Offset: 0x000096A8
		[Token(Token = "0x6000D22")]
		[Address(RVA = "0xFF7530", Offset = "0xFF6930", VA = "0x10FF7530")]
		private static bool TryParse(string s, NumberStyles style, NumberFormatInfo info, out ushort result)
		{
			return default(bool);
		}

		/// <summary>Returns the <see cref="T:System.TypeCode" /> for value type <see cref="T:System.UInt16" />.</summary>
		/// <returns>The enumerated constant, <see cref="F:System.TypeCode.UInt16" />.</returns>
		// Token: 0x06000D23 RID: 3363 RVA: 0x0000B4C0 File Offset: 0x000096C0
		[Token(Token = "0x6000D23")]
		[Address(RVA = "0x385D80", Offset = "0x385180", VA = "0x10385D80", Slot = "6")]
		public TypeCode GetTypeCode()
		{
			return TypeCode.Empty;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToBoolean(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>
		///   <see langword="true" /> if the value of the current instance is not zero; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000D24 RID: 3364 RVA: 0x0000B4D8 File Offset: 0x000096D8
		[Token(Token = "0x6000D24")]
		[Address(RVA = "0xFF6EB0", Offset = "0xFF62B0", VA = "0x10FF6EB0", Slot = "7")]
		bool IConvertible.ToBoolean(IFormatProvider provider)
		{
			return default(bool);
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToChar(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Char" />.</returns>
		// Token: 0x06000D25 RID: 3365 RVA: 0x0000B4F0 File Offset: 0x000096F0
		[Token(Token = "0x6000D25")]
		[Address(RVA = "0xFF6F70", Offset = "0xFF6370", VA = "0x10FF6F70", Slot = "8")]
		char IConvertible.ToChar(IFormatProvider provider)
		{
			return '\0';
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToSByte(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The current value of this instance, converted to an <see cref="T:System.SByte" />.</returns>
		// Token: 0x06000D26 RID: 3366 RVA: 0x0000B508 File Offset: 0x00009708
		[Token(Token = "0x6000D26")]
		[Address(RVA = "0xFF7270", Offset = "0xFF6670", VA = "0x10FF7270", Slot = "9")]
		sbyte IConvertible.ToSByte(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToByte(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Byte" />.</returns>
		// Token: 0x06000D27 RID: 3367 RVA: 0x0000B520 File Offset: 0x00009720
		[Token(Token = "0x6000D27")]
		[Address(RVA = "0xFF6F10", Offset = "0xFF6310", VA = "0x10FF6F10", Slot = "10")]
		byte IConvertible.ToByte(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt16(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The current value of this instance, converted to an <see cref="T:System.Int16" />.</returns>
		// Token: 0x06000D28 RID: 3368 RVA: 0x0000B538 File Offset: 0x00009738
		[Token(Token = "0x6000D28")]
		[Address(RVA = "0xFF7150", Offset = "0xFF6550", VA = "0x10FF7150", Slot = "11")]
		short IConvertible.ToInt16(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt16(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The current value of this instance, unchanged.</returns>
		// Token: 0x06000D29 RID: 3369 RVA: 0x0000B550 File Offset: 0x00009750
		[Token(Token = "0x6000D29")]
		[Address(RVA = "0x724330", Offset = "0x723730", VA = "0x10724330", Slot = "12")]
		ushort IConvertible.ToUInt16(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt32(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of this instance, converted to an <see cref="T:System.Int32" />.</returns>
		// Token: 0x06000D2A RID: 3370 RVA: 0x0000B568 File Offset: 0x00009768
		[Token(Token = "0x6000D2A")]
		[Address(RVA = "0xFF71B0", Offset = "0xFF65B0", VA = "0x10FF71B0", Slot = "13")]
		int IConvertible.ToInt32(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt32(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The current value of this instance, converted to a <see cref="T:System.UInt32" />.</returns>
		// Token: 0x06000D2B RID: 3371 RVA: 0x0000B580 File Offset: 0x00009780
		[Token(Token = "0x6000D2B")]
		[Address(RVA = "0xFF73B0", Offset = "0xFF67B0", VA = "0x10FF73B0", Slot = "14")]
		uint IConvertible.ToUInt32(IFormatProvider provider)
		{
			return 0U;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt64(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The current value of this instance, converted to an <see cref="T:System.Int64" />.</returns>
		// Token: 0x06000D2C RID: 3372 RVA: 0x0000B598 File Offset: 0x00009798
		[Token(Token = "0x6000D2C")]
		[Address(RVA = "0xFF7210", Offset = "0xFF6610", VA = "0x10FF7210", Slot = "15")]
		long IConvertible.ToInt64(IFormatProvider provider)
		{
			return 0L;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt64(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The current value of this instance, converted to a <see cref="T:System.UInt64" />.</returns>
		// Token: 0x06000D2D RID: 3373 RVA: 0x0000B5B0 File Offset: 0x000097B0
		[Token(Token = "0x6000D2D")]
		[Address(RVA = "0xFF7410", Offset = "0xFF6810", VA = "0x10FF7410", Slot = "16")]
		ulong IConvertible.ToUInt64(IFormatProvider provider)
		{
			return 0UL;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToSingle(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The current value pf this instance, converted to a <see cref="T:System.Single" />.</returns>
		// Token: 0x06000D2E RID: 3374 RVA: 0x0000B5C8 File Offset: 0x000097C8
		[Token(Token = "0x6000D2E")]
		[Address(RVA = "0xFF72D0", Offset = "0xFF66D0", VA = "0x10FF72D0", Slot = "17")]
		float IConvertible.ToSingle(IFormatProvider provider)
		{
			return 0f;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToDouble(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The current value of this instance, converted to a <see cref="T:System.Double" />.</returns>
		// Token: 0x06000D2F RID: 3375 RVA: 0x0000B5E0 File Offset: 0x000097E0
		[Token(Token = "0x6000D2F")]
		[Address(RVA = "0xFF70F0", Offset = "0xFF64F0", VA = "0x10FF70F0", Slot = "18")]
		double IConvertible.ToDouble(IFormatProvider provider)
		{
			return 0.0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToDecimal(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The current value of this instance, converted to a <see cref="T:System.Decimal" />.</returns>
		// Token: 0x06000D30 RID: 3376 RVA: 0x0000B5F8 File Offset: 0x000097F8
		[Token(Token = "0x6000D30")]
		[Address(RVA = "0xFF7080", Offset = "0xFF6480", VA = "0x10FF7080", Slot = "19")]
		decimal IConvertible.ToDecimal(IFormatProvider provider)
		{
			return 0m;
		}

		/// <summary>This conversion is not supported. Attempting to use this method throws an <see cref="T:System.InvalidCastException" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>This conversion is not supported. No value is returned.</returns>
		/// <exception cref="T:System.InvalidCastException">In all cases.</exception>
		// Token: 0x06000D31 RID: 3377 RVA: 0x0000B610 File Offset: 0x00009810
		[Token(Token = "0x6000D31")]
		[Address(RVA = "0xFF6FD0", Offset = "0xFF63D0", VA = "0x10FF6FD0", Slot = "20")]
		DateTime IConvertible.ToDateTime(IFormatProvider provider)
		{
			return default(DateTime);
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToType(System.Type,System.IFormatProvider)" />.</summary>
		/// <param name="type">The type to which to convert this <see cref="T:System.UInt16" /> value.</param>
		/// <param name="provider">An <see cref="T:System.IFormatProvider" /> implementation that supplies information about the format of the returned value.</param>
		/// <returns>The current value of this instance, converted to <paramref name="type" />.</returns>
		// Token: 0x06000D32 RID: 3378 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000D32")]
		[Address(RVA = "0xFF7330", Offset = "0xFF6730", VA = "0x10FF7330", Slot = "22")]
		object IConvertible.ToType(Type type, IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x0400054C RID: 1356
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400054C")]
		private ushort m_value;

		/// <summary>Represents the largest possible value of <see cref="T:System.UInt16" />. This field is constant.</summary>
		// Token: 0x0400054D RID: 1357
		[Token(Token = "0x400054D")]
		public const ushort MaxValue = 65535;

		/// <summary>Represents the smallest possible value of <see cref="T:System.UInt16" />. This field is constant.</summary>
		// Token: 0x0400054E RID: 1358
		[Token(Token = "0x400054E")]
		public const ushort MinValue = 0;
	}
}
