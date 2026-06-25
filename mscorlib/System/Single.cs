using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents a single-precision floating-point number.</summary>
	// Token: 0x0200012F RID: 303
	[Token(Token = "0x200012F")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public struct Single : IComparable, IFormattable, IConvertible, IComparable<float>, IEquatable<float>
	{
		/// <summary>Returns a value indicating whether the specified number evaluates to negative or positive infinity.</summary>
		/// <param name="f">A single-precision floating-point number.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="f" /> evaluates to <see cref="F:System.Single.PositiveInfinity" /> or <see cref="F:System.Single.NegativeInfinity" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000ADB RID: 2779 RVA: 0x000099D8 File Offset: 0x00007BD8
		[Token(Token = "0x6000ADB")]
		[Address(RVA = "0xABAE60", Offset = "0xABA260", VA = "0x10ABAE60")]
		public static bool IsInfinity(float f)
		{
			return default(bool);
		}

		/// <summary>Returns a value indicating whether the specified number evaluates to positive infinity.</summary>
		/// <param name="f">A single-precision floating-point number.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="f" /> evaluates to <see cref="F:System.Single.PositiveInfinity" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000ADC RID: 2780 RVA: 0x000099F0 File Offset: 0x00007BF0
		[Token(Token = "0x6000ADC")]
		[Address(RVA = "0xABAEB0", Offset = "0xABA2B0", VA = "0x10ABAEB0")]
		public static bool IsPositiveInfinity(float f)
		{
			return default(bool);
		}

		/// <summary>Returns a value indicating whether the specified number evaluates to negative infinity.</summary>
		/// <param name="f">A single-precision floating-point number.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="f" /> evaluates to <see cref="F:System.Single.NegativeInfinity" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000ADD RID: 2781 RVA: 0x00009A08 File Offset: 0x00007C08
		[Token(Token = "0x6000ADD")]
		[Address(RVA = "0xABAEA0", Offset = "0xABA2A0", VA = "0x10ABAEA0")]
		public static bool IsNegativeInfinity(float f)
		{
			return default(bool);
		}

		/// <summary>Returns a value that indicates whether the specified value is not a number (<see cref="F:System.Single.NaN" />).</summary>
		/// <param name="f">A single-precision floating-point number.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="f" /> evaluates to not a number (<see cref="F:System.Single.NaN" />); otherwise, <see langword="false" />.</returns>
		// Token: 0x06000ADE RID: 2782 RVA: 0x00009A20 File Offset: 0x00007C20
		[Token(Token = "0x6000ADE")]
		[Address(RVA = "0xABAE80", Offset = "0xABA280", VA = "0x10ABAE80")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static bool IsNaN(float f)
		{
			return default(bool);
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x00009A38 File Offset: 0x00007C38
		[Token(Token = "0x6000ADF")]
		[Address(RVA = "0xABAE40", Offset = "0xABA240", VA = "0x10ABAE40")]
		public static bool IsFinite(float f)
		{
			return default(bool);
		}

		/// <summary>Compares this instance to a specified object and returns an integer that indicates whether the value of this instance is less than, equal to, or greater than the value of the specified object.</summary>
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
		///  -or-  
		///
		///  This instance is not a number (<see cref="F:System.Single.NaN" />) and <paramref name="value" /> is a number.  
		///
		///   Zero  
		///
		///   This instance is equal to <paramref name="value" />.  
		///
		///  -or-  
		///
		///  This instance and value are both not a number (<see cref="F:System.Single.NaN" />), <see cref="F:System.Single.PositiveInfinity" />, or <see cref="F:System.Single.NegativeInfinity" />.  
		///
		///   Greater than zero  
		///
		///   This instance is greater than <paramref name="value" />.  
		///
		///  -or-  
		///
		///  This instance is a number and <paramref name="value" /> is not a number (<see cref="F:System.Single.NaN" />).  
		///
		///  -or-  
		///
		///  <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="value" /> is not a <see cref="T:System.Single" />.</exception>
		// Token: 0x06000AE0 RID: 2784 RVA: 0x00009A50 File Offset: 0x00007C50
		[Token(Token = "0x6000AE0")]
		[Address(RVA = "0xABABD0", Offset = "0xAB9FD0", VA = "0x10ABABD0", Slot = "4")]
		public int CompareTo(object value)
		{
			return 0;
		}

		/// <summary>Compares this instance to a specified single-precision floating-point number and returns an integer that indicates whether the value of this instance is less than, equal to, or greater than the value of the specified single-precision floating-point number.</summary>
		/// <param name="value">A single-precision floating-point number to compare.</param>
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
		///  This instance is not a number (<see cref="F:System.Single.NaN" />) and <paramref name="value" /> is a number.  
		///
		///   Zero  
		///
		///   This instance is equal to <paramref name="value" />.  
		///
		///  -or-  
		///
		///  Both this instance and <paramref name="value" /> are not a number (<see cref="F:System.Single.NaN" />), <see cref="F:System.Single.PositiveInfinity" />, or <see cref="F:System.Single.NegativeInfinity" />.  
		///
		///   Greater than zero  
		///
		///   This instance is greater than <paramref name="value" />.  
		///
		///  -or-  
		///
		///  This instance is a number and <paramref name="value" /> is not a number (<see cref="F:System.Single.NaN" />).</returns>
		// Token: 0x06000AE1 RID: 2785 RVA: 0x00009A68 File Offset: 0x00007C68
		[Token(Token = "0x6000AE1")]
		[Address(RVA = "0xABACC0", Offset = "0xABA0C0", VA = "0x10ABACC0", Slot = "23")]
		public int CompareTo(float value)
		{
			return 0;
		}

		/// <summary>Returns a value indicating whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An object to compare with this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> is an instance of <see cref="T:System.Single" /> and equals the value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000AE2 RID: 2786 RVA: 0x00009A80 File Offset: 0x00007C80
		[Token(Token = "0x6000AE2")]
		[Address(RVA = "0xABAD70", Offset = "0xABA170", VA = "0x10ABAD70", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns a value indicating whether this instance and a specified <see cref="T:System.Single" /> object represent the same value.</summary>
		/// <param name="obj">An object to compare with this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> is equal to this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000AE3 RID: 2787 RVA: 0x00009A98 File Offset: 0x00007C98
		[Token(Token = "0x6000AE3")]
		[Address(RVA = "0xABAD20", Offset = "0xABA120", VA = "0x10ABAD20", Slot = "24")]
		public bool Equals(float obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06000AE4 RID: 2788 RVA: 0x00009AB0 File Offset: 0x00007CB0
		[Token(Token = "0x6000AE4")]
		[Address(RVA = "0xABAE10", Offset = "0xABA210", VA = "0x10ABAE10", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation.</summary>
		/// <returns>The string representation of the value of this instance.</returns>
		// Token: 0x06000AE5 RID: 2789 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000AE5")]
		[Address(RVA = "0xABB630", Offset = "0xABAA30", VA = "0x10ABB630", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation using the specified culture-specific format information.</summary>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>The string representation of the value of this instance as specified by <paramref name="provider" />.</returns>
		// Token: 0x06000AE6 RID: 2790 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000AE6")]
		[Address(RVA = "0xABB670", Offset = "0xABAA70", VA = "0x10ABB670", Slot = "21")]
		public string ToString(IFormatProvider provider)
		{
			return null;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation, using the specified format.</summary>
		/// <param name="format">A numeric format string.</param>
		/// <returns>The string representation of the value of this instance as specified by <paramref name="format" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="format" /> is invalid.</exception>
		// Token: 0x06000AE7 RID: 2791 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000AE7")]
		[Address(RVA = "0xABB5F0", Offset = "0xABA9F0", VA = "0x10ABB5F0")]
		public string ToString(string format)
		{
			return null;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation using the specified format and culture-specific format information.</summary>
		/// <param name="format">A numeric format string.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>The string representation of the value of this instance as specified by <paramref name="format" /> and <paramref name="provider" />.</returns>
		// Token: 0x06000AE8 RID: 2792 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000AE8")]
		[Address(RVA = "0xABB6B0", Offset = "0xABAAB0", VA = "0x10ABB6B0", Slot = "5")]
		public string ToString(string format, IFormatProvider provider)
		{
			return null;
		}

		/// <summary>Converts the string representation of a number in a specified culture-specific format to its single-precision floating-point number equivalent.</summary>
		/// <param name="s">A string that contains a number to convert.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="s" />.</param>
		/// <returns>A single-precision floating-point number equivalent to the numeric value or symbol specified in <paramref name="s" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="s" /> does not represent a number in a valid format.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="s" /> represents a number less than <see cref="F:System.Single.MinValue" /> or greater than <see cref="F:System.Single.MaxValue" />.</exception>
		// Token: 0x06000AE9 RID: 2793 RVA: 0x00009AC8 File Offset: 0x00007CC8
		[Token(Token = "0x6000AE9")]
		[Address(RVA = "0xABAEC0", Offset = "0xABA2C0", VA = "0x10ABAEC0")]
		public static float Parse(string s, IFormatProvider provider)
		{
			return 0f;
		}

		/// <summary>Converts the string representation of a number in a specified style and culture-specific format to its single-precision floating-point number equivalent.</summary>
		/// <param name="s">A string that contains a number to convert.</param>
		/// <param name="style">A bitwise combination of enumeration values that indicates the style elements that can be present in <paramref name="s" />. A typical value to specify is <see cref="F:System.Globalization.NumberStyles.Float" /> combined with <see cref="F:System.Globalization.NumberStyles.AllowThousands" />.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="s" />.</param>
		/// <returns>A single-precision floating-point number equivalent to the numeric value or symbol specified in <paramref name="s" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="s" /> does not represent a numeric value.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="style" /> is not a <see cref="T:System.Globalization.NumberStyles" /> value.  
		/// -or-  
		/// <paramref name="style" /> is the <see cref="F:System.Globalization.NumberStyles.AllowHexSpecifier" /> value.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="s" /> represents a number that is less than <see cref="F:System.Single.MinValue" /> or greater than <see cref="F:System.Single.MaxValue" />.</exception>
		// Token: 0x06000AEA RID: 2794 RVA: 0x00009AE0 File Offset: 0x00007CE0
		[Token(Token = "0x6000AEA")]
		[Address(RVA = "0xABAEF0", Offset = "0xABA2F0", VA = "0x10ABAEF0")]
		public static float Parse(string s, NumberStyles style, IFormatProvider provider)
		{
			return 0f;
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x00009AF8 File Offset: 0x00007CF8
		[Token(Token = "0x6000AEB")]
		[Address(RVA = "0xABAF20", Offset = "0xABA320", VA = "0x10ABAF20")]
		private static float Parse(string s, NumberStyles style, NumberFormatInfo info)
		{
			return 0f;
		}

		/// <summary>Converts the string representation of a number in a specified style and culture-specific format to its single-precision floating-point number equivalent. A return value indicates whether the conversion succeeded or failed.</summary>
		/// <param name="s">A string representing a number to convert.</param>
		/// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="s" />. A typical value to specify is <see cref="F:System.Globalization.NumberStyles.Float" /> combined with <see cref="F:System.Globalization.NumberStyles.AllowThousands" />.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="s" />.</param>
		/// <param name="result">When this method returns, contains the single-precision floating-point number equivalent to the numeric value or symbol contained in <paramref name="s" />, if the conversion succeeded, or zero if the conversion failed. The conversion fails if the <paramref name="s" /> parameter is <see langword="null" /> or <see cref="F:System.String.Empty" />, is not in a format compliant with <paramref name="style" />, represents a number less than <see cref="F:System.Single.MinValue" /> or greater than <see cref="F:System.Single.MaxValue" />, or if <paramref name="style" /> is not a valid combination of <see cref="T:System.Globalization.NumberStyles" /> enumerated constants. This parameter is passed uninitialized; any value originally supplied in <paramref name="result" /> will be overwritten.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="s" /> was converted successfully; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="style" /> is not a <see cref="T:System.Globalization.NumberStyles" /> value.  
		/// -or-  
		/// <paramref name="style" /> is the <see cref="F:System.Globalization.NumberStyles.AllowHexSpecifier" /> value.</exception>
		// Token: 0x06000AEC RID: 2796 RVA: 0x00009B10 File Offset: 0x00007D10
		[Token(Token = "0x6000AEC")]
		[Address(RVA = "0xABB7B0", Offset = "0xABABB0", VA = "0x10ABB7B0")]
		public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out float result)
		{
			return default(bool);
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x00009B28 File Offset: 0x00007D28
		[Token(Token = "0x6000AED")]
		[Address(RVA = "0xABB6F0", Offset = "0xABAAF0", VA = "0x10ABB6F0")]
		private static bool TryParse(string s, NumberStyles style, NumberFormatInfo info, out float result)
		{
			return default(bool);
		}

		/// <summary>Returns the <see cref="T:System.TypeCode" /> for value type <see cref="T:System.Single" />.</summary>
		/// <returns>The enumerated constant, <see cref="F:System.TypeCode.Single" />.</returns>
		// Token: 0x06000AEE RID: 2798 RVA: 0x00009B40 File Offset: 0x00007D40
		[Token(Token = "0x6000AEE")]
		[Address(RVA = "0x40AF90", Offset = "0x40A390", VA = "0x1040AF90", Slot = "6")]
		public TypeCode GetTypeCode()
		{
			return TypeCode.Empty;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToBoolean(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>
		///   <see langword="true" /> if the value of the current instance is not zero; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000AEF RID: 2799 RVA: 0x00009B58 File Offset: 0x00007D58
		[Token(Token = "0x6000AEF")]
		[Address(RVA = "0xABAF30", Offset = "0xABA330", VA = "0x10ABAF30", Slot = "7")]
		bool IConvertible.ToBoolean(IFormatProvider provider)
		{
			return default(bool);
		}

		/// <summary>This conversion is not supported. Attempting to use this method throws an <see cref="T:System.InvalidCastException" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>This conversion is not supported. No value is returned.</returns>
		/// <exception cref="T:System.InvalidCastException">In all cases.</exception>
		// Token: 0x06000AF0 RID: 2800 RVA: 0x00009B70 File Offset: 0x00007D70
		[Token(Token = "0x6000AF0")]
		[Address(RVA = "0xABB010", Offset = "0xABA410", VA = "0x10ABB010", Slot = "8")]
		char IConvertible.ToChar(IFormatProvider provider)
		{
			return '\0';
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToSByte(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to an <see cref="T:System.SByte" />.</returns>
		// Token: 0x06000AF1 RID: 2801 RVA: 0x00009B88 File Offset: 0x00007D88
		[Token(Token = "0x6000AF1")]
		[Address(RVA = "0xABB3B0", Offset = "0xABA7B0", VA = "0x10ABB3B0", Slot = "9")]
		sbyte IConvertible.ToSByte(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToByte(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Byte" />.</returns>
		// Token: 0x06000AF2 RID: 2802 RVA: 0x00009BA0 File Offset: 0x00007DA0
		[Token(Token = "0x6000AF2")]
		[Address(RVA = "0xABAFA0", Offset = "0xABA3A0", VA = "0x10ABAFA0", Slot = "10")]
		byte IConvertible.ToByte(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt16(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to an <see cref="T:System.Int16" />.</returns>
		// Token: 0x06000AF3 RID: 2803 RVA: 0x00009BB8 File Offset: 0x00007DB8
		[Token(Token = "0x6000AF3")]
		[Address(RVA = "0xABB260", Offset = "0xABA660", VA = "0x10ABB260", Slot = "11")]
		short IConvertible.ToInt16(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt16(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.UInt16" />.</returns>
		// Token: 0x06000AF4 RID: 2804 RVA: 0x00009BD0 File Offset: 0x00007DD0
		[Token(Token = "0x6000AF4")]
		[Address(RVA = "0xABB4A0", Offset = "0xABA8A0", VA = "0x10ABB4A0", Slot = "12")]
		ushort IConvertible.ToUInt16(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt32(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to an <see cref="T:System.Int32" />.</returns>
		// Token: 0x06000AF5 RID: 2805 RVA: 0x00009BE8 File Offset: 0x00007DE8
		[Token(Token = "0x6000AF5")]
		[Address(RVA = "0xABB2D0", Offset = "0xABA6D0", VA = "0x10ABB2D0", Slot = "13")]
		int IConvertible.ToInt32(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt32(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.UInt32" />.</returns>
		// Token: 0x06000AF6 RID: 2806 RVA: 0x00009C00 File Offset: 0x00007E00
		[Token(Token = "0x6000AF6")]
		[Address(RVA = "0xABB510", Offset = "0xABA910", VA = "0x10ABB510", Slot = "14")]
		uint IConvertible.ToUInt32(IFormatProvider provider)
		{
			return 0U;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt64(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to an <see cref="T:System.Int64" />.</returns>
		// Token: 0x06000AF7 RID: 2807 RVA: 0x00009C18 File Offset: 0x00007E18
		[Token(Token = "0x6000AF7")]
		[Address(RVA = "0xABB340", Offset = "0xABA740", VA = "0x10ABB340", Slot = "15")]
		long IConvertible.ToInt64(IFormatProvider provider)
		{
			return 0L;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt64(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.UInt64" />.</returns>
		// Token: 0x06000AF8 RID: 2808 RVA: 0x00009C30 File Offset: 0x00007E30
		[Token(Token = "0x6000AF8")]
		[Address(RVA = "0xABB580", Offset = "0xABA980", VA = "0x10ABB580", Slot = "16")]
		ulong IConvertible.ToUInt64(IFormatProvider provider)
		{
			return 0UL;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToSingle(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, unchanged.</returns>
		// Token: 0x06000AF9 RID: 2809 RVA: 0x00009C48 File Offset: 0x00007E48
		[Token(Token = "0x6000AF9")]
		[Address(RVA = "0x1A63D0", Offset = "0x1A57D0", VA = "0x101A63D0", Slot = "17")]
		float IConvertible.ToSingle(IFormatProvider provider)
		{
			return 0f;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToDouble(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Double" />.</returns>
		// Token: 0x06000AFA RID: 2810 RVA: 0x00009C60 File Offset: 0x00007E60
		[Token(Token = "0x6000AFA")]
		[Address(RVA = "0xABB1F0", Offset = "0xABA5F0", VA = "0x10ABB1F0", Slot = "18")]
		double IConvertible.ToDouble(IFormatProvider provider)
		{
			return 0.0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToDecimal(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Decimal" />.</returns>
		// Token: 0x06000AFB RID: 2811 RVA: 0x00009C78 File Offset: 0x00007E78
		[Token(Token = "0x6000AFB")]
		[Address(RVA = "0xABB170", Offset = "0xABA570", VA = "0x10ABB170", Slot = "19")]
		decimal IConvertible.ToDecimal(IFormatProvider provider)
		{
			return 0m;
		}

		/// <summary>This conversion is not supported. Attempting to use this method throws an <see cref="T:System.InvalidCastException" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>This conversion is not supported. No value is returned.</returns>
		/// <exception cref="T:System.InvalidCastException">In all cases.</exception>
		// Token: 0x06000AFC RID: 2812 RVA: 0x00009C90 File Offset: 0x00007E90
		[Token(Token = "0x6000AFC")]
		[Address(RVA = "0xABB0C0", Offset = "0xABA4C0", VA = "0x10ABB0C0", Slot = "20")]
		DateTime IConvertible.ToDateTime(IFormatProvider provider)
		{
			return default(DateTime);
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToType(System.Type,System.IFormatProvider)" />.</summary>
		/// <param name="type">The type to which to convert this <see cref="T:System.Single" /> value.</param>
		/// <param name="provider">An object that supplies information about the format of the returned value.</param>
		/// <returns>The value of the current instance, converted to <paramref name="type" />.</returns>
		// Token: 0x06000AFD RID: 2813 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000AFD")]
		[Address(RVA = "0xABB420", Offset = "0xABA820", VA = "0x10ABB420", Slot = "22")]
		object IConvertible.ToType(Type type, IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x0400049C RID: 1180
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400049C")]
		internal float m_value;

		/// <summary>Represents the smallest possible value of <see cref="T:System.Single" />. This field is constant.</summary>
		// Token: 0x0400049D RID: 1181
		[Token(Token = "0x400049D")]
		public const float MinValue = -3.4028235E+38f;

		/// <summary>Represents the smallest positive <see cref="T:System.Single" /> value that is greater than zero. This field is constant.</summary>
		// Token: 0x0400049E RID: 1182
		[Token(Token = "0x400049E")]
		public const float Epsilon = 1E-45f;

		/// <summary>Represents the largest possible value of <see cref="T:System.Single" />. This field is constant.</summary>
		// Token: 0x0400049F RID: 1183
		[Token(Token = "0x400049F")]
		public const float MaxValue = 3.4028235E+38f;

		/// <summary>Represents positive infinity. This field is constant.</summary>
		// Token: 0x040004A0 RID: 1184
		[Token(Token = "0x40004A0")]
		public const float PositiveInfinity = float.PositiveInfinity;

		/// <summary>Represents negative infinity. This field is constant.</summary>
		// Token: 0x040004A1 RID: 1185
		[Token(Token = "0x40004A1")]
		public const float NegativeInfinity = float.NegativeInfinity;

		/// <summary>Represents not a number (<see langword="NaN" />). This field is constant.</summary>
		// Token: 0x040004A2 RID: 1186
		[Token(Token = "0x40004A2")]
		public const float NaN = float.NaN;
	}
}
