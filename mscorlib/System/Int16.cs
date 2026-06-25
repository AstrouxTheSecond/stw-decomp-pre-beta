using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents a 16-bit signed integer.</summary>
	// Token: 0x02000107 RID: 263
	[Token(Token = "0x2000107")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public struct Int16 : IComparable, IFormattable, IConvertible, IComparable<short>, IEquatable<short>
	{
		/// <summary>Compares this instance to a specified object and returns an integer that indicates whether the value of this instance is less than, equal to, or greater than the value of the object.</summary>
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
		///   <paramref name="value" /> is not an <see cref="T:System.Int16" />.</exception>
		// Token: 0x0600090E RID: 2318 RVA: 0x00008340 File Offset: 0x00006540
		[Token(Token = "0x600090E")]
		[Address(RVA = "0x82DCB0", Offset = "0x82D0B0", VA = "0x1082DCB0", Slot = "4")]
		public int CompareTo(object value)
		{
			return 0;
		}

		/// <summary>Compares this instance to a specified 16-bit signed integer and returns an integer that indicates whether the value of this instance is less than, equal to, or greater than the value of the specified 16-bit signed integer.</summary>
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
		// Token: 0x0600090F RID: 2319 RVA: 0x00008358 File Offset: 0x00006558
		[Token(Token = "0x600090F")]
		[Address(RVA = "0x82DC90", Offset = "0x82D090", VA = "0x1082DC90", Slot = "23")]
		public int CompareTo(short value)
		{
			return 0;
		}

		/// <summary>Returns a value indicating whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An object to compare to this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> is an instance of <see cref="T:System.Int16" /> and equals the value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000910 RID: 2320 RVA: 0x00008370 File Offset: 0x00006570
		[Token(Token = "0x6000910")]
		[Address(RVA = "0x82DD80", Offset = "0x82D180", VA = "0x1082DD80", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns a value indicating whether this instance is equal to a specified <see cref="T:System.Int16" /> value.</summary>
		/// <param name="obj">An <see cref="T:System.Int16" /> value to compare to this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> has the same value as this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000911 RID: 2321 RVA: 0x00008388 File Offset: 0x00006588
		[Token(Token = "0x6000911")]
		[Address(RVA = "0x82DD60", Offset = "0x82D160", VA = "0x1082DD60", Slot = "24")]
		public bool Equals(short obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06000912 RID: 2322 RVA: 0x000083A0 File Offset: 0x000065A0
		[Token(Token = "0x6000912")]
		[Address(RVA = "0x82DDF0", Offset = "0x82D1F0", VA = "0x1082DDF0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation.</summary>
		/// <returns>The string representation of the value of this instance, consisting of a minus sign if the value is negative, and a sequence of digits ranging from 0 to 9 with no leading zeroes.</returns>
		// Token: 0x06000913 RID: 2323 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000913")]
		[Address(RVA = "0x82E730", Offset = "0x82DB30", VA = "0x1082E730", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation using the specified culture-specific format information.</summary>
		/// <param name="provider">An <see cref="T:System.IFormatProvider" /> that supplies culture-specific formatting information.</param>
		/// <returns>The string representation of the value of this instance as specified by <paramref name="provider" />.</returns>
		// Token: 0x06000914 RID: 2324 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000914")]
		[Address(RVA = "0x82E570", Offset = "0x82D970", VA = "0x1082E570", Slot = "21")]
		public string ToString(IFormatProvider provider)
		{
			return null;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation, using the specified format.</summary>
		/// <param name="format">A numeric format string.</param>
		/// <returns>The string representation of the value of this instance as specified by <paramref name="format" />.</returns>
		// Token: 0x06000915 RID: 2325 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000915")]
		[Address(RVA = "0x82E760", Offset = "0x82DB60", VA = "0x1082E760")]
		public string ToString(string format)
		{
			return null;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation using the specified format and culture-specific formatting information.</summary>
		/// <param name="format">A numeric format string.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>The string representation of the value of this instance as specified by <paramref name="format" /> and <paramref name="provider" />.</returns>
		// Token: 0x06000916 RID: 2326 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000916")]
		[Address(RVA = "0x82E780", Offset = "0x82DB80", VA = "0x1082E780", Slot = "5")]
		public string ToString(string format, IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000917")]
		[Address(RVA = "0x82E5A0", Offset = "0x82D9A0", VA = "0x1082E5A0")]
		private string ToString(string format, NumberFormatInfo info)
		{
			return null;
		}

		/// <summary>Converts the string representation of a number in a specified culture-specific format to its 16-bit signed integer equivalent.</summary>
		/// <param name="s">A string containing a number to convert.</param>
		/// <param name="provider">An <see cref="T:System.IFormatProvider" /> that supplies culture-specific formatting information about <paramref name="s" />.</param>
		/// <returns>A 16-bit signed integer equivalent to the number specified in <paramref name="s" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="s" /> is not in the correct format.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="s" /> represents a number less than <see cref="F:System.Int16.MinValue" /> or greater than <see cref="F:System.Int16.MaxValue" />.</exception>
		// Token: 0x06000918 RID: 2328 RVA: 0x000083B8 File Offset: 0x000065B8
		[Token(Token = "0x6000918")]
		[Address(RVA = "0x82DE10", Offset = "0x82D210", VA = "0x1082DE10")]
		public static short Parse(string s, IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>Converts the string representation of a number in a specified style and culture-specific format to its 16-bit signed integer equivalent.</summary>
		/// <param name="s">A string containing a number to convert.</param>
		/// <param name="style">A bitwise combination of enumeration values that indicates the style elements that can be present in <paramref name="s" />. A typical value to specify is <see cref="F:System.Globalization.NumberStyles.Integer" />.</param>
		/// <param name="provider">An <see cref="T:System.IFormatProvider" /> that supplies culture-specific formatting information about <paramref name="s" />.</param>
		/// <returns>A 16-bit signed integer equivalent to the number specified in <paramref name="s" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="style" /> is not a <see cref="T:System.Globalization.NumberStyles" /> value.  
		/// -or-  
		/// <paramref name="style" /> is not a combination of <see cref="F:System.Globalization.NumberStyles.AllowHexSpecifier" /> and <see cref="F:System.Globalization.NumberStyles.HexNumber" /> values.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="s" /> is not in a format compliant with <paramref name="style" />.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="s" /> represents a number less than <see cref="F:System.Int16.MinValue" /> or greater than <see cref="F:System.Int16.MaxValue" />.  
		/// -or-  
		/// <paramref name="s" /> includes non-zero fractional digits.</exception>
		// Token: 0x06000919 RID: 2329 RVA: 0x000083D0 File Offset: 0x000065D0
		[Token(Token = "0x6000919")]
		[Address(RVA = "0x82DE30", Offset = "0x82D230", VA = "0x1082DE30")]
		public static short Parse(string s, NumberStyles style, IFormatProvider provider)
		{
			return 0;
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x000083E8 File Offset: 0x000065E8
		[Token(Token = "0x600091A")]
		[Address(RVA = "0x82DE60", Offset = "0x82D260", VA = "0x1082DE60")]
		private static short Parse(string s, NumberStyles style, NumberFormatInfo info)
		{
			return 0;
		}

		/// <summary>Converts the string representation of a number in a specified style and culture-specific format to its 16-bit signed integer equivalent. A return value indicates whether the conversion succeeded or failed.</summary>
		/// <param name="s">A string containing a number to convert. The string is interpreted using the style specified by <paramref name="style" />.</param>
		/// <param name="style">A bitwise combination of enumeration values that indicates the style elements that can be present in <paramref name="s" />. A typical value to specify is <see cref="F:System.Globalization.NumberStyles.Integer" />.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="s" />.</param>
		/// <param name="result">When this method returns, contains the 16-bit signed integer value equivalent to the number contained in <paramref name="s" />, if the conversion succeeded, or zero if the conversion failed. The conversion fails if the <paramref name="s" /> parameter is <see langword="null" /> or <see cref="F:System.String.Empty" />, is not in a format compliant with <paramref name="style" />, or represents a number less than <see cref="F:System.Int16.MinValue" /> or greater than <see cref="F:System.Int16.MaxValue" />. This parameter is passed uninitialized; any value originally supplied in <paramref name="result" /> will be overwritten.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="s" /> was converted successfully; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="style" /> is not a <see cref="T:System.Globalization.NumberStyles" /> value.  
		/// -or-  
		/// <paramref name="style" /> is not a combination of <see cref="F:System.Globalization.NumberStyles.AllowHexSpecifier" /> and <see cref="F:System.Globalization.NumberStyles.HexNumber" /> values.</exception>
		// Token: 0x0600091B RID: 2331 RVA: 0x00008400 File Offset: 0x00006600
		[Token(Token = "0x600091B")]
		[Address(RVA = "0x82E810", Offset = "0x82DC10", VA = "0x1082E810")]
		public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out short result)
		{
			return default(bool);
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x00008418 File Offset: 0x00006618
		[Token(Token = "0x600091C")]
		[Address(RVA = "0x82E7A0", Offset = "0x82DBA0", VA = "0x1082E7A0")]
		private static bool TryParse(string s, NumberStyles style, NumberFormatInfo info, out short result)
		{
			return default(bool);
		}

		/// <summary>Returns the <see cref="T:System.TypeCode" /> for value type <see cref="T:System.Int16" />.</summary>
		/// <returns>The enumerated constant, <see cref="F:System.TypeCode.Int16" />.</returns>
		// Token: 0x0600091D RID: 2333 RVA: 0x00008430 File Offset: 0x00006630
		[Token(Token = "0x600091D")]
		[Address(RVA = "0x1F03C0", Offset = "0x1EF7C0", VA = "0x101F03C0", Slot = "6")]
		public TypeCode GetTypeCode()
		{
			return TypeCode.Empty;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToBoolean(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>
		///   <see langword="true" /> if the value of the current instance is not zero; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600091E RID: 2334 RVA: 0x00008448 File Offset: 0x00006648
		[Token(Token = "0x600091E")]
		[Address(RVA = "0x82DFB0", Offset = "0x82D3B0", VA = "0x1082DFB0", Slot = "7")]
		bool IConvertible.ToBoolean(IFormatProvider provider)
		{
			return default(bool);
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToChar(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Char" />.</returns>
		// Token: 0x0600091F RID: 2335 RVA: 0x00008460 File Offset: 0x00006660
		[Token(Token = "0x600091F")]
		[Address(RVA = "0x82E070", Offset = "0x82D470", VA = "0x1082E070", Slot = "8")]
		char IConvertible.ToChar(IFormatProvider provider)
		{
			return '\0';
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToSByte(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to an <see cref="T:System.SByte" />.</returns>
		// Token: 0x06000920 RID: 2336 RVA: 0x00008478 File Offset: 0x00006678
		[Token(Token = "0x6000920")]
		[Address(RVA = "0x82E310", Offset = "0x82D710", VA = "0x1082E310", Slot = "9")]
		sbyte IConvertible.ToSByte(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToByte(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Byte" />.</returns>
		// Token: 0x06000921 RID: 2337 RVA: 0x00008490 File Offset: 0x00006690
		[Token(Token = "0x6000921")]
		[Address(RVA = "0x82E010", Offset = "0x82D410", VA = "0x1082E010", Slot = "10")]
		byte IConvertible.ToByte(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt16(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, unchanged.</returns>
		// Token: 0x06000922 RID: 2338 RVA: 0x000084A8 File Offset: 0x000066A8
		[Token(Token = "0x6000922")]
		[Address(RVA = "0x724330", Offset = "0x723730", VA = "0x10724330", Slot = "11")]
		short IConvertible.ToInt16(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt16(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, unchanged.</returns>
		// Token: 0x06000923 RID: 2339 RVA: 0x000084C0 File Offset: 0x000066C0
		[Token(Token = "0x6000923")]
		[Address(RVA = "0x82E450", Offset = "0x82D850", VA = "0x1082E450", Slot = "12")]
		ushort IConvertible.ToUInt16(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt32(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to an <see cref="T:System.Int32" />.</returns>
		// Token: 0x06000924 RID: 2340 RVA: 0x000084D8 File Offset: 0x000066D8
		[Token(Token = "0x6000924")]
		[Address(RVA = "0x82E250", Offset = "0x82D650", VA = "0x1082E250", Slot = "13")]
		int IConvertible.ToInt32(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt32(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.UInt32" />.</returns>
		// Token: 0x06000925 RID: 2341 RVA: 0x000084F0 File Offset: 0x000066F0
		[Token(Token = "0x6000925")]
		[Address(RVA = "0x82E4B0", Offset = "0x82D8B0", VA = "0x1082E4B0", Slot = "14")]
		uint IConvertible.ToUInt32(IFormatProvider provider)
		{
			return 0U;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt64(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to an <see cref="T:System.Int64" />.</returns>
		// Token: 0x06000926 RID: 2342 RVA: 0x00008508 File Offset: 0x00006708
		[Token(Token = "0x6000926")]
		[Address(RVA = "0x82E2B0", Offset = "0x82D6B0", VA = "0x1082E2B0", Slot = "15")]
		long IConvertible.ToInt64(IFormatProvider provider)
		{
			return 0L;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt64(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.UInt64" />.</returns>
		// Token: 0x06000927 RID: 2343 RVA: 0x00008520 File Offset: 0x00006720
		[Token(Token = "0x6000927")]
		[Address(RVA = "0x82E510", Offset = "0x82D910", VA = "0x1082E510", Slot = "16")]
		ulong IConvertible.ToUInt64(IFormatProvider provider)
		{
			return 0UL;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToSingle(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Single" />.</returns>
		// Token: 0x06000928 RID: 2344 RVA: 0x00008538 File Offset: 0x00006738
		[Token(Token = "0x6000928")]
		[Address(RVA = "0x82E370", Offset = "0x82D770", VA = "0x1082E370", Slot = "17")]
		float IConvertible.ToSingle(IFormatProvider provider)
		{
			return 0f;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToDouble(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Double" />.</returns>
		// Token: 0x06000929 RID: 2345 RVA: 0x00008550 File Offset: 0x00006750
		[Token(Token = "0x6000929")]
		[Address(RVA = "0x82E1F0", Offset = "0x82D5F0", VA = "0x1082E1F0", Slot = "18")]
		double IConvertible.ToDouble(IFormatProvider provider)
		{
			return 0.0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToDecimal(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Decimal" />.</returns>
		// Token: 0x0600092A RID: 2346 RVA: 0x00008568 File Offset: 0x00006768
		[Token(Token = "0x600092A")]
		[Address(RVA = "0x82E180", Offset = "0x82D580", VA = "0x1082E180", Slot = "19")]
		decimal IConvertible.ToDecimal(IFormatProvider provider)
		{
			return 0m;
		}

		/// <summary>This conversion is not supported. Attempting to use this method throws an <see cref="T:System.InvalidCastException" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>This conversion is not supported. No value is returned.</returns>
		/// <exception cref="T:System.InvalidCastException">In all cases.</exception>
		// Token: 0x0600092B RID: 2347 RVA: 0x00008580 File Offset: 0x00006780
		[Token(Token = "0x600092B")]
		[Address(RVA = "0x82E0D0", Offset = "0x82D4D0", VA = "0x1082E0D0", Slot = "20")]
		DateTime IConvertible.ToDateTime(IFormatProvider provider)
		{
			return default(DateTime);
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToType(System.Type,System.IFormatProvider)" />.</summary>
		/// <param name="type">The type to which to convert this <see cref="T:System.Int16" /> value.</param>
		/// <param name="provider">An <see cref="T:System.IFormatProvider" /> implementation that supplies information about the format of the returned value.</param>
		/// <returns>The value of the current instance, converted to <paramref name="type" />.</returns>
		// Token: 0x0600092C RID: 2348 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600092C")]
		[Address(RVA = "0x82E3D0", Offset = "0x82D7D0", VA = "0x1082E3D0", Slot = "22")]
		object IConvertible.ToType(Type type, IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x04000442 RID: 1090
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000442")]
		internal short m_value;

		/// <summary>Represents the largest possible value of an <see cref="T:System.Int16" />. This field is constant.</summary>
		// Token: 0x04000443 RID: 1091
		[Token(Token = "0x4000443")]
		public const short MaxValue = 32767;

		/// <summary>Represents the smallest possible value of <see cref="T:System.Int16" />. This field is constant.</summary>
		// Token: 0x04000444 RID: 1092
		[Token(Token = "0x4000444")]
		public const short MinValue = -32768;
	}
}
