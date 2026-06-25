using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents a 64-bit signed integer.</summary>
	// Token: 0x02000109 RID: 265
	[Token(Token = "0x2000109")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public struct Int64 : IComparable, IFormattable, IConvertible, IComparable<long>, IEquatable<long>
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
		///   <paramref name="value" /> is not an <see cref="T:System.Int64" />.</exception>
		// Token: 0x0600094C RID: 2380 RVA: 0x00008808 File Offset: 0x00006A08
		[Token(Token = "0x600094C")]
		[Address(RVA = "0x82F180", Offset = "0x82E580", VA = "0x1082F180", Slot = "4")]
		public int CompareTo(object value)
		{
			return 0;
		}

		/// <summary>Compares this instance to a specified 64-bit signed integer and returns an indication of their relative values.</summary>
		/// <param name="value">An integer to compare.</param>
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
		// Token: 0x0600094D RID: 2381 RVA: 0x00008820 File Offset: 0x00006A20
		[Token(Token = "0x600094D")]
		[Address(RVA = "0x82F140", Offset = "0x82E540", VA = "0x1082F140", Slot = "23")]
		public int CompareTo(long value)
		{
			return 0;
		}

		/// <summary>Returns a value indicating whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An object to compare with this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> is an instance of an <see cref="T:System.Int64" /> and equals the value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600094E RID: 2382 RVA: 0x00008838 File Offset: 0x00006A38
		[Token(Token = "0x600094E")]
		[Address(RVA = "0x82F250", Offset = "0x82E650", VA = "0x1082F250", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns a value indicating whether this instance is equal to a specified <see cref="T:System.Int64" /> value.</summary>
		/// <param name="obj">An <see cref="T:System.Int64" /> value to compare to this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> has the same value as this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600094F RID: 2383 RVA: 0x00008850 File Offset: 0x00006A50
		[Token(Token = "0x600094F")]
		[Address(RVA = "0x82F2D0", Offset = "0x82E6D0", VA = "0x1082F2D0", Slot = "24")]
		public bool Equals(long obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06000950 RID: 2384 RVA: 0x00008868 File Offset: 0x00006A68
		[Token(Token = "0x6000950")]
		[Address(RVA = "0x82F2F0", Offset = "0x82E6F0", VA = "0x1082F2F0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation.</summary>
		/// <returns>The string representation of the value of this instance, consisting of a minus sign if the value is negative, and a sequence of digits ranging from 0 to 9 with no leading zeroes.</returns>
		// Token: 0x06000951 RID: 2385 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000951")]
		[Address(RVA = "0x82F990", Offset = "0x82ED90", VA = "0x1082F990", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation using the specified culture-specific format information.</summary>
		/// <param name="provider">An <see cref="T:System.IFormatProvider" /> that supplies culture-specific formatting information.</param>
		/// <returns>The string representation of the value of this instance as specified by <paramref name="provider" />.</returns>
		// Token: 0x06000952 RID: 2386 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000952")]
		[Address(RVA = "0x82F930", Offset = "0x82ED30", VA = "0x1082F930", Slot = "21")]
		public string ToString(IFormatProvider provider)
		{
			return null;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation, using the specified format.</summary>
		/// <param name="format">A numeric format string.</param>
		/// <returns>The string representation of the value of this instance as specified by <paramref name="format" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="format" /> is invalid or not supported.</exception>
		// Token: 0x06000953 RID: 2387 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000953")]
		[Address(RVA = "0x82F960", Offset = "0x82ED60", VA = "0x1082F960")]
		public string ToString(string format)
		{
			return null;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation using the specified format and culture-specific format information.</summary>
		/// <param name="format">A numeric format string.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information about this instance.</param>
		/// <returns>The string representation of the value of this instance as specified by <paramref name="format" /> and <paramref name="provider" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="format" /> is invalid or not supported.</exception>
		// Token: 0x06000954 RID: 2388 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000954")]
		[Address(RVA = "0x82F9C0", Offset = "0x82EDC0", VA = "0x1082F9C0", Slot = "5")]
		public string ToString(string format, IFormatProvider provider)
		{
			return null;
		}

		/// <summary>Converts the string representation of a number to its 64-bit signed integer equivalent.</summary>
		/// <param name="s">A string containing a number to convert.</param>
		/// <returns>A 64-bit signed integer equivalent to the number contained in <paramref name="s" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="s" /> is not in the correct format.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="s" /> represents a number less than <see cref="F:System.Int64.MinValue" /> or greater than <see cref="F:System.Int64.MaxValue" />.</exception>
		// Token: 0x06000955 RID: 2389 RVA: 0x00008880 File Offset: 0x00006A80
		[Token(Token = "0x6000955")]
		[Address(RVA = "0x82F350", Offset = "0x82E750", VA = "0x1082F350")]
		public static long Parse(string s)
		{
			return 0L;
		}

		/// <summary>Converts the string representation of a number in a specified culture-specific format to its 64-bit signed integer equivalent.</summary>
		/// <param name="s">A string containing a number to convert.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="s" />.</param>
		/// <returns>A 64-bit signed integer equivalent to the number specified in <paramref name="s" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="s" /> is not in the correct format.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="s" /> represents a number less than <see cref="F:System.Int64.MinValue" /> or greater than <see cref="F:System.Int64.MaxValue" />.</exception>
		// Token: 0x06000956 RID: 2390 RVA: 0x00008898 File Offset: 0x00006A98
		[Token(Token = "0x6000956")]
		[Address(RVA = "0x82F330", Offset = "0x82E730", VA = "0x1082F330")]
		public static long Parse(string s, IFormatProvider provider)
		{
			return 0L;
		}

		/// <summary>Converts the string representation of a number in a specified style and culture-specific format to its 64-bit signed integer equivalent.</summary>
		/// <param name="s">A string containing a number to convert.</param>
		/// <param name="style">A bitwise combination of enumeration values that indicates the style elements that can be present in <paramref name="s" />. A typical value to specify is <see cref="F:System.Globalization.NumberStyles.Integer" />.</param>
		/// <param name="provider">An <see cref="T:System.IFormatProvider" /> that supplies culture-specific formatting information about <paramref name="s" />.</param>
		/// <returns>A 64-bit signed integer equivalent to the number specified in <paramref name="s" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="style" /> is not a <see cref="T:System.Globalization.NumberStyles" /> value.  
		/// -or-  
		/// <paramref name="style" /> is not a combination of <see cref="F:System.Globalization.NumberStyles.AllowHexSpecifier" /> and <see cref="F:System.Globalization.NumberStyles.HexNumber" /> values.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="s" /> is not in a format compliant with <paramref name="style" />.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="s" /> represents a number less than <see cref="F:System.Int64.MinValue" /> or greater than <see cref="F:System.Int64.MaxValue" />.  
		/// -or-  
		/// <paramref name="style" /> supports fractional digits, but <paramref name="s" /> includes non-zero fractional digits.</exception>
		// Token: 0x06000957 RID: 2391 RVA: 0x000088B0 File Offset: 0x00006AB0
		[Token(Token = "0x6000957")]
		[Address(RVA = "0x82F300", Offset = "0x82E700", VA = "0x1082F300")]
		public static long Parse(string s, NumberStyles style, IFormatProvider provider)
		{
			return 0L;
		}

		/// <summary>Converts the string representation of a number to its 64-bit signed integer equivalent. A return value indicates whether the conversion succeeded or failed.</summary>
		/// <param name="s">A string containing a number to convert.</param>
		/// <param name="result">When this method returns, contains the 64-bit signed integer value equivalent of the number contained in <paramref name="s" />, if the conversion succeeded, or zero if the conversion failed. The conversion fails if the <paramref name="s" /> parameter is <see langword="null" /> or <see cref="F:System.String.Empty" />, is not of the correct format, or represents a number less than <see cref="F:System.Int64.MinValue" /> or greater than <see cref="F:System.Int64.MaxValue" />. This parameter is passed uninitialized; any value originally supplied in <paramref name="result" /> will be overwritten.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="s" /> was converted successfully; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000958 RID: 2392 RVA: 0x000088C8 File Offset: 0x00006AC8
		[Token(Token = "0x6000958")]
		[Address(RVA = "0x82F9F0", Offset = "0x82EDF0", VA = "0x1082F9F0")]
		public static bool TryParse(string s, out long result)
		{
			return default(bool);
		}

		/// <summary>Converts the string representation of a number in a specified style and culture-specific format to its 64-bit signed integer equivalent. A return value indicates whether the conversion succeeded or failed.</summary>
		/// <param name="s">A string containing a number to convert. The string is interpreted using the style specified by <paramref name="style" />.</param>
		/// <param name="style">A bitwise combination of enumeration values that indicates the style elements that can be present in <paramref name="s" />. A typical value to specify is <see cref="F:System.Globalization.NumberStyles.Integer" />.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="s" />.</param>
		/// <param name="result">When this method returns, contains the 64-bit signed integer value equivalent of the number contained in <paramref name="s" />, if the conversion succeeded, or zero if the conversion failed. The conversion fails if the <paramref name="s" /> parameter is <see langword="null" /> or <see cref="F:System.String.Empty" />, is not in a format compliant with <paramref name="style" />, or represents a number less than <see cref="F:System.Int64.MinValue" /> or greater than <see cref="F:System.Int64.MaxValue" />. This parameter is passed uninitialized; any value originally supplied in <paramref name="result" /> will be overwritten.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="s" /> was converted successfully; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="style" /> is not a <see cref="T:System.Globalization.NumberStyles" /> value.  
		/// -or-  
		/// <paramref name="style" /> is not a combination of <see cref="F:System.Globalization.NumberStyles.AllowHexSpecifier" /> and <see cref="F:System.Globalization.NumberStyles.HexNumber" /> values.</exception>
		// Token: 0x06000959 RID: 2393 RVA: 0x000088E0 File Offset: 0x00006AE0
		[Token(Token = "0x6000959")]
		[Address(RVA = "0x82FA10", Offset = "0x82EE10", VA = "0x1082FA10")]
		public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out long result)
		{
			return default(bool);
		}

		/// <summary>Returns the <see cref="T:System.TypeCode" /> for value type <see cref="T:System.Int64" />.</summary>
		/// <returns>The enumerated constant, <see cref="F:System.TypeCode.Int64" />.</returns>
		// Token: 0x0600095A RID: 2394 RVA: 0x000088F8 File Offset: 0x00006AF8
		[Token(Token = "0x600095A")]
		[Address(RVA = "0x5AD470", Offset = "0x5AC870", VA = "0x105AD470", Slot = "6")]
		public TypeCode GetTypeCode()
		{
			return TypeCode.Empty;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToBoolean(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>
		///   <see langword="true" /> if the value of the current instance is not zero; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600095B RID: 2395 RVA: 0x00008910 File Offset: 0x00006B10
		[Token(Token = "0x600095B")]
		[Address(RVA = "0x82F370", Offset = "0x82E770", VA = "0x1082F370", Slot = "7")]
		bool IConvertible.ToBoolean(IFormatProvider provider)
		{
			return default(bool);
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToChar(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Char" />.</returns>
		// Token: 0x0600095C RID: 2396 RVA: 0x00008928 File Offset: 0x00006B28
		[Token(Token = "0x600095C")]
		[Address(RVA = "0x82F430", Offset = "0x82E830", VA = "0x1082F430", Slot = "8")]
		char IConvertible.ToChar(IFormatProvider provider)
		{
			return '\0';
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToSByte(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to an <see cref="T:System.SByte" />.</returns>
		// Token: 0x0600095D RID: 2397 RVA: 0x00008940 File Offset: 0x00006B40
		[Token(Token = "0x600095D")]
		[Address(RVA = "0x82F6D0", Offset = "0x82EAD0", VA = "0x1082F6D0", Slot = "9")]
		sbyte IConvertible.ToSByte(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToByte(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Byte" />.</returns>
		// Token: 0x0600095E RID: 2398 RVA: 0x00008958 File Offset: 0x00006B58
		[Token(Token = "0x600095E")]
		[Address(RVA = "0x82F3D0", Offset = "0x82E7D0", VA = "0x1082F3D0", Slot = "10")]
		byte IConvertible.ToByte(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt16(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to an <see cref="T:System.Int16" />.</returns>
		// Token: 0x0600095F RID: 2399 RVA: 0x00008970 File Offset: 0x00006B70
		[Token(Token = "0x600095F")]
		[Address(RVA = "0x82F610", Offset = "0x82EA10", VA = "0x1082F610", Slot = "11")]
		short IConvertible.ToInt16(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt16(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.UInt16" />.</returns>
		// Token: 0x06000960 RID: 2400 RVA: 0x00008988 File Offset: 0x00006B88
		[Token(Token = "0x6000960")]
		[Address(RVA = "0x82F810", Offset = "0x82EC10", VA = "0x1082F810", Slot = "12")]
		ushort IConvertible.ToUInt16(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt32(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to an <see cref="T:System.Int32" />.</returns>
		// Token: 0x06000961 RID: 2401 RVA: 0x000089A0 File Offset: 0x00006BA0
		[Token(Token = "0x6000961")]
		[Address(RVA = "0x82F670", Offset = "0x82EA70", VA = "0x1082F670", Slot = "13")]
		int IConvertible.ToInt32(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt32(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.UInt32" />.</returns>
		// Token: 0x06000962 RID: 2402 RVA: 0x000089B8 File Offset: 0x00006BB8
		[Token(Token = "0x6000962")]
		[Address(RVA = "0x82F870", Offset = "0x82EC70", VA = "0x1082F870", Slot = "14")]
		uint IConvertible.ToUInt32(IFormatProvider provider)
		{
			return 0U;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt64(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, unchanged.</returns>
		// Token: 0x06000963 RID: 2403 RVA: 0x000089D0 File Offset: 0x00006BD0
		[Token(Token = "0x6000963")]
		[Address(RVA = "0x72FA00", Offset = "0x72EE00", VA = "0x1072FA00", Slot = "15")]
		long IConvertible.ToInt64(IFormatProvider provider)
		{
			return 0L;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt64(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.UInt64" />.</returns>
		// Token: 0x06000964 RID: 2404 RVA: 0x000089E8 File Offset: 0x00006BE8
		[Token(Token = "0x6000964")]
		[Address(RVA = "0x82F8D0", Offset = "0x82ECD0", VA = "0x1082F8D0", Slot = "16")]
		ulong IConvertible.ToUInt64(IFormatProvider provider)
		{
			return 0UL;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToSingle(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Single" />.</returns>
		// Token: 0x06000965 RID: 2405 RVA: 0x00008A00 File Offset: 0x00006C00
		[Token(Token = "0x6000965")]
		[Address(RVA = "0x82F730", Offset = "0x82EB30", VA = "0x1082F730", Slot = "17")]
		float IConvertible.ToSingle(IFormatProvider provider)
		{
			return 0f;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToDouble(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Double" />.</returns>
		// Token: 0x06000966 RID: 2406 RVA: 0x00008A18 File Offset: 0x00006C18
		[Token(Token = "0x6000966")]
		[Address(RVA = "0x82F5B0", Offset = "0x82E9B0", VA = "0x1082F5B0", Slot = "18")]
		double IConvertible.ToDouble(IFormatProvider provider)
		{
			return 0.0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToDecimal(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Decimal" />.</returns>
		// Token: 0x06000967 RID: 2407 RVA: 0x00008A30 File Offset: 0x00006C30
		[Token(Token = "0x6000967")]
		[Address(RVA = "0x82F540", Offset = "0x82E940", VA = "0x1082F540", Slot = "19")]
		decimal IConvertible.ToDecimal(IFormatProvider provider)
		{
			return 0m;
		}

		/// <summary>This conversion is not supported. Attempting to use this method throws an <see cref="T:System.InvalidCastException" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>This conversion is not supported. No value is returned.</returns>
		/// <exception cref="T:System.InvalidCastException">In all cases.</exception>
		// Token: 0x06000968 RID: 2408 RVA: 0x00008A48 File Offset: 0x00006C48
		[Token(Token = "0x6000968")]
		[Address(RVA = "0x82F490", Offset = "0x82E890", VA = "0x1082F490", Slot = "20")]
		DateTime IConvertible.ToDateTime(IFormatProvider provider)
		{
			return default(DateTime);
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToType(System.Type,System.IFormatProvider)" />.</summary>
		/// <param name="type">The type to which to convert this <see cref="T:System.Int64" /> value.</param>
		/// <param name="provider">An <see cref="T:System.IFormatProvider" /> implementation that provides information about the format of the returned value.</param>
		/// <returns>The value of the current instance, converted to <paramref name="type" />.</returns>
		// Token: 0x06000969 RID: 2409 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000969")]
		[Address(RVA = "0x82F790", Offset = "0x82EB90", VA = "0x1082F790", Slot = "22")]
		object IConvertible.ToType(Type type, IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x04000448 RID: 1096
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000448")]
		internal long m_value;

		/// <summary>Represents the largest possible value of an <see langword="Int64" />. This field is constant.</summary>
		// Token: 0x04000449 RID: 1097
		[Token(Token = "0x4000449")]
		public const long MaxValue = 9223372036854775807L;

		/// <summary>Represents the smallest possible value of an <see langword="Int64" />. This field is constant.</summary>
		// Token: 0x0400044A RID: 1098
		[Token(Token = "0x400044A")]
		public const long MinValue = -9223372036854775808L;
	}
}
