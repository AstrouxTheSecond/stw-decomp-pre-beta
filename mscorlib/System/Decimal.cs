using System;
using System.Globalization;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents a decimal floating-point number.</summary>
	// Token: 0x020000CF RID: 207
	[Token(Token = "0x20000CF")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public struct Decimal : IFormattable, IComparable, IConvertible, IDeserializationCallback, IComparable<decimal>, IEquatable<decimal>
	{
		/// <summary>Initializes a new instance of <see cref="T:System.Decimal" /> to the value of the specified 32-bit signed integer.</summary>
		/// <param name="value">The value to represent as a <see cref="T:System.Decimal" />.</param>
		// Token: 0x0600070D RID: 1805 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600070D")]
		[Address(RVA = "0xB389C0", Offset = "0xB37DC0", VA = "0x10B389C0")]
		public Decimal(int value)
		{
		}

		/// <summary>Initializes a new instance of <see cref="T:System.Decimal" /> to the value of the specified 32-bit unsigned integer.</summary>
		/// <param name="value">The value to represent as a <see cref="T:System.Decimal" />.</param>
		// Token: 0x0600070E RID: 1806 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600070E")]
		[Address(RVA = "0xB38990", Offset = "0xB37D90", VA = "0x10B38990")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public Decimal(uint value)
		{
		}

		/// <summary>Initializes a new instance of <see cref="T:System.Decimal" /> to the value of the specified 64-bit signed integer.</summary>
		/// <param name="value">The value to represent as a <see cref="T:System.Decimal" />.</param>
		// Token: 0x0600070F RID: 1807 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600070F")]
		[Address(RVA = "0xB38B60", Offset = "0xB37F60", VA = "0x10B38B60")]
		public Decimal(long value)
		{
		}

		/// <summary>Initializes a new instance of <see cref="T:System.Decimal" /> to the value of the specified 64-bit unsigned integer.</summary>
		/// <param name="value">The value to represent as a <see cref="T:System.Decimal" />.</param>
		// Token: 0x06000710 RID: 1808 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000710")]
		[Address(RVA = "0xB38960", Offset = "0xB37D60", VA = "0x10B38960")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public Decimal(ulong value)
		{
		}

		/// <summary>Initializes a new instance of <see cref="T:System.Decimal" /> to the value of the specified single-precision floating-point number.</summary>
		/// <param name="value">The value to represent as a <see cref="T:System.Decimal" />.</param>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.Decimal.MaxValue" /> or less than <see cref="F:System.Decimal.MinValue" />.  
		/// -or-  
		/// <paramref name="value" /> is <see cref="F:System.Single.NaN" />, <see cref="F:System.Single.PositiveInfinity" />, or <see cref="F:System.Single.NegativeInfinity" />.</exception>
		// Token: 0x06000711 RID: 1809 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000711")]
		[Address(RVA = "0xB38B40", Offset = "0xB37F40", VA = "0x10B38B40")]
		public Decimal(float value)
		{
		}

		/// <summary>Initializes a new instance of <see cref="T:System.Decimal" /> to the value of the specified double-precision floating-point number.</summary>
		/// <param name="value">The value to represent as a <see cref="T:System.Decimal" />.</param>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.Decimal.MaxValue" /> or less than <see cref="F:System.Decimal.MinValue" />.  
		/// -or-  
		/// <paramref name="value" /> is <see cref="F:System.Double.NaN" />, <see cref="F:System.Double.PositiveInfinity" />, or <see cref="F:System.Double.NegativeInfinity" />.</exception>
		// Token: 0x06000712 RID: 1810 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000712")]
		[Address(RVA = "0xB389F0", Offset = "0xB37DF0", VA = "0x10B389F0")]
		public Decimal(double value)
		{
		}

		/// <summary>Initializes a new instance of <see cref="T:System.Decimal" /> to a decimal value represented in binary and contained in a specified array.</summary>
		/// <param name="bits">An array of 32-bit signed integers containing a representation of a decimal value.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="bits" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The length of the <paramref name="bits" /> is not 4.  
		///  -or-  
		///  The representation of the decimal value in <paramref name="bits" /> is not valid.</exception>
		// Token: 0x06000713 RID: 1811 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000713")]
		[Address(RVA = "0xB38870", Offset = "0xB37C70", VA = "0x10B38870")]
		public Decimal(int[] bits)
		{
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000714")]
		[Address(RVA = "0xB37140", Offset = "0xB36540", VA = "0x10B37140")]
		private void SetBits(int[] bits)
		{
		}

		/// <summary>Initializes a new instance of <see cref="T:System.Decimal" /> from parameters specifying the instance's constituent parts.</summary>
		/// <param name="lo">The low 32 bits of a 96-bit integer.</param>
		/// <param name="mid">The middle 32 bits of a 96-bit integer.</param>
		/// <param name="hi">The high 32 bits of a 96-bit integer.</param>
		/// <param name="isNegative">
		///   <see langword="true" /> to indicate a negative number; <see langword="false" /> to indicate a positive number.</param>
		/// <param name="scale">A power of 10 ranging from 0 to 28.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="scale" /> is greater than 28.</exception>
		// Token: 0x06000715 RID: 1813 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000715")]
		[Address(RVA = "0xB38A10", Offset = "0xB37E10", VA = "0x10B38A10")]
		public Decimal(int lo, int mid, int hi, bool isNegative, byte scale)
		{
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000716")]
		[Address(RVA = "0xB36A40", Offset = "0xB35E40", VA = "0x10B36A40")]
		[OnSerializing]
		private void OnSerializing(StreamingContext ctx)
		{
		}

		/// <summary>Runs when the deserialization of an object has been completed.</summary>
		/// <param name="sender">The object that initiated the callback. The functionality for this parameter is not currently implemented.</param>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">The <see cref="T:System.Decimal" /> object contains invalid or corrupted data.</exception>
		// Token: 0x06000717 RID: 1815 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000717")]
		[Address(RVA = "0xB378E0", Offset = "0xB36CE0", VA = "0x10B378E0", Slot = "23")]
		void IDeserializationCallback.OnDeserialization(object sender)
		{
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000718")]
		[Address(RVA = "0xB38AB0", Offset = "0xB37EB0", VA = "0x10B38AB0")]
		private Decimal(int lo, int mid, int hi, int flags)
		{
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x00006A68 File Offset: 0x00004C68
		[Token(Token = "0x6000719")]
		[Address(RVA = "0xB363E0", Offset = "0xB357E0", VA = "0x10B363E0")]
		internal static decimal Abs(decimal d)
		{
			return 0m;
		}

		/// <summary>Adds two specified <see cref="T:System.Decimal" /> values.</summary>
		/// <param name="d1">The first value to add.</param>
		/// <param name="d2">The second value to add.</param>
		/// <returns>The sum of <paramref name="d1" /> and <paramref name="d2" />.</returns>
		/// <exception cref="T:System.OverflowException">The sum of <paramref name="d1" /> and <paramref name="d2" /> is less than <see cref="F:System.Decimal.MinValue" /> or greater than <see cref="F:System.Decimal.MaxValue" />.</exception>
		// Token: 0x0600071A RID: 1818 RVA: 0x00006A80 File Offset: 0x00004C80
		[Token(Token = "0x600071A")]
		[Address(RVA = "0xB36410", Offset = "0xB35810", VA = "0x10B36410")]
		public static decimal Add(decimal d1, decimal d2)
		{
			return 0m;
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600071B")]
		[Address(RVA = "0xB36740", Offset = "0xB35B40", VA = "0x10B36740")]
		private static void FCallAddSub(ref decimal d1, ref decimal d2, byte bSign)
		{
		}

		/// <summary>Compares two specified <see cref="T:System.Decimal" /> values.</summary>
		/// <param name="d1">The first value to compare.</param>
		/// <param name="d2">The second value to compare.</param>
		/// <returns>A signed number indicating the relative values of <paramref name="d1" /> and <paramref name="d2" />.  
		///   Return value  
		///
		///   Meaning  
		///
		///   Less than zero  
		///
		///  <paramref name="d1" /> is less than <paramref name="d2" />.  
		///
		///   Zero  
		///
		///  <paramref name="d1" /> and <paramref name="d2" /> are equal.  
		///
		///   Greater than zero  
		///
		///  <paramref name="d1" /> is greater than <paramref name="d2" />.</returns>
		// Token: 0x0600071C RID: 1820 RVA: 0x00006A98 File Offset: 0x00004C98
		[Token(Token = "0x600071C")]
		[Address(RVA = "0xB36590", Offset = "0xB35990", VA = "0x10B36590")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static int Compare(decimal d1, decimal d2)
		{
			return 0;
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x00006AB0 File Offset: 0x00004CB0
		[Token(Token = "0x600071D")]
		[Address(RVA = "0xB36760", Offset = "0xB35B60", VA = "0x10B36760")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		private static int FCallCompare(ref decimal d1, ref decimal d2)
		{
			return 0;
		}

		/// <summary>Compares this instance to a specified object and returns a comparison of their relative values.</summary>
		/// <param name="value">The object to compare with this instance, or <see langword="null" />.</param>
		/// <returns>A signed number indicating the relative values of this instance and <paramref name="value" />.  
		///   Return value  
		///
		///   Meaning  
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
		///   <paramref name="value" /> is not a <see cref="T:System.Decimal" />.</exception>
		// Token: 0x0600071E RID: 1822 RVA: 0x00006AC8 File Offset: 0x00004CC8
		[Token(Token = "0x600071E")]
		[Address(RVA = "0xB36470", Offset = "0xB35870", VA = "0x10B36470", Slot = "5")]
		public int CompareTo(object value)
		{
			return 0;
		}

		/// <summary>Compares this instance to a specified <see cref="T:System.Decimal" /> object and returns a comparison of their relative values.</summary>
		/// <param name="value">The object to compare with this instance.</param>
		/// <returns>A signed number indicating the relative values of this instance and <paramref name="value" />.  
		///   Return value  
		///
		///   Meaning  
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
		// Token: 0x0600071F RID: 1823 RVA: 0x00006AE0 File Offset: 0x00004CE0
		[Token(Token = "0x600071F")]
		[Address(RVA = "0xB36540", Offset = "0xB35940", VA = "0x10B36540", Slot = "24")]
		public int CompareTo(decimal value)
		{
			return 0;
		}

		/// <summary>Divides two specified <see cref="T:System.Decimal" /> values.</summary>
		/// <param name="d1">The dividend.</param>
		/// <param name="d2">The divisor.</param>
		/// <returns>The result of dividing <paramref name="d1" /> by <paramref name="d2" />.</returns>
		/// <exception cref="T:System.DivideByZeroException">
		///   <paramref name="d2" /> is zero.</exception>
		/// <exception cref="T:System.OverflowException">The return value (that is, the quotient) is less than <see cref="F:System.Decimal.MinValue" /> or greater than <see cref="F:System.Decimal.MaxValue" />.</exception>
		// Token: 0x06000720 RID: 1824 RVA: 0x00006AF8 File Offset: 0x00004CF8
		[Token(Token = "0x6000720")]
		[Address(RVA = "0xB365E0", Offset = "0xB359E0", VA = "0x10B365E0")]
		public static decimal Divide(decimal d1, decimal d2)
		{
			return 0m;
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000721")]
		[Address(RVA = "0xB36780", Offset = "0xB35B80", VA = "0x10B36780")]
		private static void FCallDivide(ref decimal d1, ref decimal d2)
		{
		}

		/// <summary>Returns a value indicating whether this instance and a specified <see cref="T:System.Object" /> represent the same type and value.</summary>
		/// <param name="value">The object to compare with this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> is a <see cref="T:System.Decimal" /> and equal to this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000722 RID: 1826 RVA: 0x00006B10 File Offset: 0x00004D10
		[Token(Token = "0x6000722")]
		[Address(RVA = "0xB366A0", Offset = "0xB35AA0", VA = "0x10B366A0", Slot = "0")]
		public override bool Equals(object value)
		{
			return default(bool);
		}

		/// <summary>Returns a value indicating whether this instance and a specified <see cref="T:System.Decimal" /> object represent the same value.</summary>
		/// <param name="value">An object to compare to this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> is equal to this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000723 RID: 1827 RVA: 0x00006B28 File Offset: 0x00004D28
		[Token(Token = "0x6000723")]
		[Address(RVA = "0xB36640", Offset = "0xB35A40", VA = "0x10B36640", Slot = "25")]
		public bool Equals(decimal value)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06000724 RID: 1828 RVA: 0x00006B40 File Offset: 0x00004D40
		[Token(Token = "0x6000724")]
		[Address(RVA = "0xB368C0", Offset = "0xB35CC0", VA = "0x10B368C0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation.</summary>
		/// <returns>A string that represents the value of this instance.</returns>
		// Token: 0x06000725 RID: 1829 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000725")]
		[Address(RVA = "0xB38260", Offset = "0xB37660", VA = "0x10B38260", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation, using the specified format.</summary>
		/// <param name="format">A standard or custom numeric format string.</param>
		/// <returns>The string representation of the value of this instance as specified by <paramref name="format" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="format" /> is invalid.</exception>
		// Token: 0x06000726 RID: 1830 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000726")]
		[Address(RVA = "0xB382A0", Offset = "0xB376A0", VA = "0x10B382A0")]
		public string ToString(string format)
		{
			return null;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation using the specified culture-specific format information.</summary>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>The string representation of the value of this instance as specified by <paramref name="provider" />.</returns>
		// Token: 0x06000727 RID: 1831 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000727")]
		[Address(RVA = "0xB382E0", Offset = "0xB376E0", VA = "0x10B382E0", Slot = "21")]
		public string ToString(IFormatProvider provider)
		{
			return null;
		}

		/// <summary>Converts the numeric value of this instance to its equivalent string representation using the specified format and culture-specific format information.</summary>
		/// <param name="format">A numeric format string.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>The string representation of the value of this instance as specified by <paramref name="format" /> and <paramref name="provider" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="format" /> is invalid.</exception>
		// Token: 0x06000728 RID: 1832 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000728")]
		[Address(RVA = "0xB38320", Offset = "0xB37720", VA = "0x10B38320", Slot = "4")]
		public string ToString(string format, IFormatProvider provider)
		{
			return null;
		}

		/// <summary>Converts the string representation of a number to its <see cref="T:System.Decimal" /> equivalent using the specified culture-specific format information.</summary>
		/// <param name="s">The string representation of the number to convert.</param>
		/// <param name="provider">An <see cref="T:System.IFormatProvider" /> that supplies culture-specific parsing information about <paramref name="s" />.</param>
		/// <returns>The <see cref="T:System.Decimal" /> number equivalent to the number contained in <paramref name="s" /> as specified by <paramref name="provider" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="s" /> is not of the correct format.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="s" /> represents a number less than <see cref="F:System.Decimal.MinValue" /> or greater than <see cref="F:System.Decimal.MaxValue" />.</exception>
		// Token: 0x06000729 RID: 1833 RVA: 0x00006B58 File Offset: 0x00004D58
		[Token(Token = "0x6000729")]
		[Address(RVA = "0xB36B70", Offset = "0xB35F70", VA = "0x10B36B70")]
		public static decimal Parse(string s, IFormatProvider provider)
		{
			return 0m;
		}

		/// <summary>Converts the string representation of a number to its <see cref="T:System.Decimal" /> equivalent using the specified style and culture-specific format.</summary>
		/// <param name="s">The string representation of the number to convert.</param>
		/// <param name="style">A bitwise combination of <see cref="T:System.Globalization.NumberStyles" /> values that indicates the style elements that can be present in <paramref name="s" />. A typical value to specify is <see cref="F:System.Globalization.NumberStyles.Number" />.</param>
		/// <param name="provider">An <see cref="T:System.IFormatProvider" /> object that supplies culture-specific information about the format of <paramref name="s" />.</param>
		/// <returns>The <see cref="T:System.Decimal" /> number equivalent to the number contained in <paramref name="s" /> as specified by <paramref name="style" /> and <paramref name="provider" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="s" /> is not in the correct format.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="s" /> represents a number less than <see cref="F:System.Decimal.MinValue" /> or greater than <see cref="F:System.Decimal.MaxValue" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="style" /> is not a <see cref="T:System.Globalization.NumberStyles" /> value.  
		/// -or-  
		/// <paramref name="style" /> is the <see cref="F:System.Globalization.NumberStyles.AllowHexSpecifier" /> value.</exception>
		// Token: 0x0600072A RID: 1834 RVA: 0x00006B70 File Offset: 0x00004D70
		[Token(Token = "0x600072A")]
		[Address(RVA = "0xB36BB0", Offset = "0xB35FB0", VA = "0x10B36BB0")]
		public static decimal Parse(string s, NumberStyles style, IFormatProvider provider)
		{
			return 0m;
		}

		/// <summary>Converts the string representation of a number to its <see cref="T:System.Decimal" /> equivalent using the specified style and culture-specific format. A return value indicates whether the conversion succeeded or failed.</summary>
		/// <param name="s">The string representation of the number to convert.</param>
		/// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="s" />. A typical value to specify is <see cref="F:System.Globalization.NumberStyles.Number" />.</param>
		/// <param name="provider">An object that supplies culture-specific parsing information about <paramref name="s" />.</param>
		/// <param name="result">When this method returns, contains the <see cref="T:System.Decimal" /> number that is equivalent to the numeric value contained in <paramref name="s" />, if the conversion succeeded, or zero if the conversion failed. The conversion fails if the <paramref name="s" /> parameter is <see langword="null" /> or <see cref="F:System.String.Empty" />, is not a number in a format compliant with <paramref name="style" />, or represents a number less than <see cref="F:System.Decimal.MinValue" /> or greater than <see cref="F:System.Decimal.MaxValue" />. This parameter is passed uininitialized; any value originally supplied in <paramref name="result" /> is overwritten.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="s" /> was converted successfully; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="style" /> is not a <see cref="T:System.Globalization.NumberStyles" /> value.  
		/// -or-  
		/// <paramref name="style" /> is the <see cref="F:System.Globalization.NumberStyles.AllowHexSpecifier" /> value.</exception>
		// Token: 0x0600072B RID: 1835 RVA: 0x00006B88 File Offset: 0x00004D88
		[Token(Token = "0x600072B")]
		[Address(RVA = "0xB38680", Offset = "0xB37A80", VA = "0x10B38680")]
		public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out decimal result)
		{
			return default(bool);
		}

		/// <summary>Converts the value of a specified instance of <see cref="T:System.Decimal" /> to its equivalent binary representation.</summary>
		/// <param name="d">The value to convert.</param>
		/// <returns>A 32-bit signed integer array with four elements that contain the binary representation of <paramref name="d" />.</returns>
		// Token: 0x0600072C RID: 1836 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600072C")]
		[Address(RVA = "0xB36810", Offset = "0xB35C10", VA = "0x10B36810")]
		public static int[] GetBits(decimal d)
		{
			return null;
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x00006BA0 File Offset: 0x00004DA0
		[Token(Token = "0x600072D")]
		[Address(RVA = "0xB37B70", Offset = "0xB36F70", VA = "0x10B37B70")]
		internal static decimal ToDecimal(byte[] buffer)
		{
			return 0m;
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x00006BB8 File Offset: 0x00004DB8
		[Token(Token = "0x600072E")]
		[Address(RVA = "0xB368D0", Offset = "0xB35CD0", VA = "0x10B368D0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		internal static decimal Max(decimal d1, decimal d2)
		{
			return 0m;
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x00006BD0 File Offset: 0x00004DD0
		[Token(Token = "0x600072F")]
		[Address(RVA = "0xB36940", Offset = "0xB35D40", VA = "0x10B36940")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		internal static decimal Min(decimal d1, decimal d2)
		{
			return 0m;
		}

		/// <summary>Computes the remainder after dividing two <see cref="T:System.Decimal" /> values.</summary>
		/// <param name="d1">The dividend.</param>
		/// <param name="d2">The divisor.</param>
		/// <returns>The remainder after dividing <paramref name="d1" /> by <paramref name="d2" />.</returns>
		/// <exception cref="T:System.DivideByZeroException">
		///   <paramref name="d2" /> is zero.</exception>
		/// <exception cref="T:System.OverflowException">The return value is less than <see cref="F:System.Decimal.MinValue" /> or greater than <see cref="F:System.Decimal.MaxValue" />.</exception>
		// Token: 0x06000730 RID: 1840 RVA: 0x00006BE8 File Offset: 0x00004DE8
		[Token(Token = "0x6000730")]
		[Address(RVA = "0xB36BF0", Offset = "0xB35FF0", VA = "0x10B36BF0")]
		public static decimal Remainder(decimal d1, decimal d2)
		{
			return 0m;
		}

		/// <summary>Multiplies two specified <see cref="T:System.Decimal" /> values.</summary>
		/// <param name="d1">The multiplicand.</param>
		/// <param name="d2">The multiplier.</param>
		/// <returns>The result of multiplying <paramref name="d1" /> and <paramref name="d2" />.</returns>
		/// <exception cref="T:System.OverflowException">The return value is less than <see cref="F:System.Decimal.MinValue" /> or greater than <see cref="F:System.Decimal.MaxValue" />.</exception>
		// Token: 0x06000731 RID: 1841 RVA: 0x00006C00 File Offset: 0x00004E00
		[Token(Token = "0x6000731")]
		[Address(RVA = "0xB369B0", Offset = "0xB35DB0", VA = "0x10B369B0")]
		public static decimal Multiply(decimal d1, decimal d2)
		{
			return 0m;
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000732")]
		[Address(RVA = "0xB367A0", Offset = "0xB35BA0", VA = "0x10B367A0")]
		private static void FCallMultiply(ref decimal d1, ref decimal d2)
		{
		}

		/// <summary>Returns the result of multiplying the specified <see cref="T:System.Decimal" /> value by negative one.</summary>
		/// <param name="d">The value to negate.</param>
		/// <returns>A decimal number with the value of <paramref name="d" />, but the opposite sign.  
		///  -or-  
		///  Zero, if <paramref name="d" /> is zero.</returns>
		// Token: 0x06000733 RID: 1843 RVA: 0x00006C18 File Offset: 0x00004E18
		[Token(Token = "0x6000733")]
		[Address(RVA = "0xB36A10", Offset = "0xB35E10", VA = "0x10B36A10")]
		public static decimal Negate(decimal d)
		{
			return 0m;
		}

		/// <summary>Rounds a <see cref="T:System.Decimal" /> value to a specified number of decimal places.</summary>
		/// <param name="d">A decimal number to round.</param>
		/// <param name="decimals">A value from 0 to 28 that specifies the number of decimal places to round to.</param>
		/// <returns>The decimal number equivalent to <paramref name="d" /> rounded to <paramref name="decimals" /> number of decimal places.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="decimals" /> is not a value from 0 to 28.</exception>
		// Token: 0x06000734 RID: 1844 RVA: 0x00006C30 File Offset: 0x00004E30
		[Token(Token = "0x6000734")]
		[Address(RVA = "0xB370E0", Offset = "0xB364E0", VA = "0x10B370E0")]
		public static decimal Round(decimal d, int decimals)
		{
			return 0m;
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000735")]
		[Address(RVA = "0xB367C0", Offset = "0xB35BC0", VA = "0x10B367C0")]
		private static void FCallRound(ref decimal d, int decimals)
		{
		}

		/// <summary>Converts the value of the specified <see cref="T:System.Decimal" /> to the equivalent 8-bit unsigned integer.</summary>
		/// <param name="value">The decimal number to convert.</param>
		/// <returns>An 8-bit unsigned integer equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than <see cref="F:System.Byte.MinValue" /> or greater than <see cref="F:System.Byte.MaxValue" />.</exception>
		// Token: 0x06000736 RID: 1846 RVA: 0x00006C48 File Offset: 0x00004E48
		[Token(Token = "0x6000736")]
		[Address(RVA = "0xB37A10", Offset = "0xB36E10", VA = "0x10B37A10")]
		public static byte ToByte(decimal value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified <see cref="T:System.Decimal" /> to the equivalent 8-bit signed integer.</summary>
		/// <param name="value">The decimal number to convert.</param>
		/// <returns>An 8-bit signed integer equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than <see cref="F:System.SByte.MinValue" /> or greater than <see cref="F:System.SByte.MaxValue" />.</exception>
		// Token: 0x06000737 RID: 1847 RVA: 0x00006C60 File Offset: 0x00004E60
		[Token(Token = "0x6000737")]
		[Address(RVA = "0xB380E0", Offset = "0xB374E0", VA = "0x10B380E0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static sbyte ToSByte(decimal value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified <see cref="T:System.Decimal" /> to the equivalent 16-bit signed integer.</summary>
		/// <param name="value">The decimal number to convert.</param>
		/// <returns>A 16-bit signed integer equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than <see cref="F:System.Int16.MinValue" /> or greater than <see cref="F:System.Int16.MaxValue" />.</exception>
		// Token: 0x06000738 RID: 1848 RVA: 0x00006C78 File Offset: 0x00004E78
		[Token(Token = "0x6000738")]
		[Address(RVA = "0xB37DF0", Offset = "0xB371F0", VA = "0x10B37DF0")]
		public static short ToInt16(decimal value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified <see cref="T:System.Decimal" /> to the equivalent double-precision floating-point number.</summary>
		/// <param name="d">The decimal number to convert.</param>
		/// <returns>A double-precision floating-point number equivalent to <paramref name="d" />.</returns>
		// Token: 0x06000739 RID: 1849 RVA: 0x00006C90 File Offset: 0x00004E90
		[Token(Token = "0x6000739")]
		[Address(RVA = "0xB37DD0", Offset = "0xB371D0", VA = "0x10B37DD0")]
		public static double ToDouble(decimal d)
		{
			return 0.0;
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x00006CA8 File Offset: 0x00004EA8
		[Token(Token = "0x600073A")]
		[Address(RVA = "0xB367E0", Offset = "0xB35BE0", VA = "0x10B367E0")]
		internal static int FCallToInt32(decimal d)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified <see cref="T:System.Decimal" /> to the equivalent 32-bit signed integer.</summary>
		/// <param name="d">The decimal number to convert.</param>
		/// <returns>A 32-bit signed integer equivalent to the value of <paramref name="d" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="d" /> is less than <see cref="F:System.Int32.MinValue" /> or greater than <see cref="F:System.Int32.MaxValue" />.</exception>
		// Token: 0x0600073B RID: 1851 RVA: 0x00006CC0 File Offset: 0x00004EC0
		[Token(Token = "0x600073B")]
		[Address(RVA = "0xB37F60", Offset = "0xB37360", VA = "0x10B37F60")]
		public static int ToInt32(decimal d)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified <see cref="T:System.Decimal" /> to the equivalent 64-bit signed integer.</summary>
		/// <param name="d">The decimal number to convert.</param>
		/// <returns>A 64-bit signed integer equivalent to the value of <paramref name="d" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="d" /> is less than <see cref="F:System.Int64.MinValue" /> or greater than <see cref="F:System.Int64.MaxValue" />.</exception>
		// Token: 0x0600073C RID: 1852 RVA: 0x00006CD8 File Offset: 0x00004ED8
		[Token(Token = "0x600073C")]
		[Address(RVA = "0xB38010", Offset = "0xB37410", VA = "0x10B38010")]
		public static long ToInt64(decimal d)
		{
			return 0L;
		}

		/// <summary>Converts the value of the specified <see cref="T:System.Decimal" /> to the equivalent 16-bit unsigned integer.</summary>
		/// <param name="value">The decimal number to convert.</param>
		/// <returns>A 16-bit unsigned integer equivalent to the value of <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.UInt16.MaxValue" /> or less than <see cref="F:System.UInt16.MinValue" />.</exception>
		// Token: 0x0600073D RID: 1853 RVA: 0x00006CF0 File Offset: 0x00004EF0
		[Token(Token = "0x600073D")]
		[Address(RVA = "0xB38360", Offset = "0xB37760", VA = "0x10B38360")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ushort ToUInt16(decimal value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified <see cref="T:System.Decimal" /> to the equivalent 32-bit unsigned integer.</summary>
		/// <param name="d">The decimal number to convert.</param>
		/// <returns>A 32-bit unsigned integer equivalent to the value of <paramref name="d" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="d" /> is negative or greater than <see cref="F:System.UInt32.MaxValue" />.</exception>
		// Token: 0x0600073E RID: 1854 RVA: 0x00006D08 File Offset: 0x00004F08
		[Token(Token = "0x600073E")]
		[Address(RVA = "0xB384C0", Offset = "0xB378C0", VA = "0x10B384C0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static uint ToUInt32(decimal d)
		{
			return 0U;
		}

		/// <summary>Converts the value of the specified <see cref="T:System.Decimal" /> to the equivalent 64-bit unsigned integer.</summary>
		/// <param name="d">The decimal number to convert.</param>
		/// <returns>A 64-bit unsigned integer equivalent to the value of <paramref name="d" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="d" /> is negative or greater than <see cref="F:System.UInt64.MaxValue" />.</exception>
		// Token: 0x0600073F RID: 1855 RVA: 0x00006D20 File Offset: 0x00004F20
		[Token(Token = "0x600073F")]
		[Address(RVA = "0xB38570", Offset = "0xB37970", VA = "0x10B38570")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ulong ToUInt64(decimal d)
		{
			return 0UL;
		}

		/// <summary>Converts the value of the specified <see cref="T:System.Decimal" /> to the equivalent single-precision floating-point number.</summary>
		/// <param name="d">The decimal number to convert.</param>
		/// <returns>A single-precision floating-point number equivalent to the value of <paramref name="d" />.</returns>
		// Token: 0x06000740 RID: 1856 RVA: 0x00006D38 File Offset: 0x00004F38
		[Token(Token = "0x6000740")]
		[Address(RVA = "0xB38240", Offset = "0xB37640", VA = "0x10B38240")]
		public static float ToSingle(decimal d)
		{
			return 0f;
		}

		/// <summary>Returns the integral digits of the specified <see cref="T:System.Decimal" />; any fractional digits are discarded.</summary>
		/// <param name="d">The decimal number to truncate.</param>
		/// <returns>The result of <paramref name="d" /> rounded toward zero, to the nearest whole number.</returns>
		// Token: 0x06000741 RID: 1857 RVA: 0x00006D50 File Offset: 0x00004F50
		[Token(Token = "0x6000741")]
		[Address(RVA = "0xB38620", Offset = "0xB37A20", VA = "0x10B38620")]
		public static decimal Truncate(decimal d)
		{
			return 0m;
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000742")]
		[Address(RVA = "0xB36800", Offset = "0xB35C00", VA = "0x10B36800")]
		private static void FCallTruncate(ref decimal d)
		{
		}

		/// <summary>Defines an implicit conversion of an 8-bit unsigned integer to a <see cref="T:System.Decimal" />.</summary>
		/// <param name="value">The 8-bit unsigned integer to convert.</param>
		/// <returns>The converted 8-bit unsigned integer.</returns>
		// Token: 0x06000743 RID: 1859 RVA: 0x00006D68 File Offset: 0x00004F68
		[Token(Token = "0x6000743")]
		[Address(RVA = "0xB39170", Offset = "0xB38570", VA = "0x10B39170")]
		public static implicit operator decimal(byte value)
		{
			return 0m;
		}

		/// <summary>Defines an implicit conversion of an 8-bit signed integer to a <see cref="T:System.Decimal" />.  
		///  This API is not CLS-compliant.</summary>
		/// <param name="value">The 8-bit signed integer to convert.</param>
		/// <returns>The converted 8-bit signed integer.</returns>
		// Token: 0x06000744 RID: 1860 RVA: 0x00006D80 File Offset: 0x00004F80
		[Token(Token = "0x6000744")]
		[Address(RVA = "0xB391E0", Offset = "0xB385E0", VA = "0x10B391E0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static implicit operator decimal(sbyte value)
		{
			return 0m;
		}

		/// <summary>Defines an implicit conversion of a 16-bit signed integer to a <see cref="T:System.Decimal" />.</summary>
		/// <param name="value">The 16-bit signed integer to convert.</param>
		/// <returns>The converted 16-bit signed integer.</returns>
		// Token: 0x06000745 RID: 1861 RVA: 0x00006D98 File Offset: 0x00004F98
		[Token(Token = "0x6000745")]
		[Address(RVA = "0xB39220", Offset = "0xB38620", VA = "0x10B39220")]
		public static implicit operator decimal(short value)
		{
			return 0m;
		}

		/// <summary>Defines an implicit conversion of a 16-bit unsigned integer to a <see cref="T:System.Decimal" />.  
		///  This API is not CLS-compliant.</summary>
		/// <param name="value">The 16-bit unsigned integer to convert.</param>
		/// <returns>The converted 16-bit unsigned integer.</returns>
		// Token: 0x06000746 RID: 1862 RVA: 0x00006DB0 File Offset: 0x00004FB0
		[Token(Token = "0x6000746")]
		[Address(RVA = "0xB39260", Offset = "0xB38660", VA = "0x10B39260")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static implicit operator decimal(ushort value)
		{
			return 0m;
		}

		/// <summary>Defines an implicit conversion of a 32-bit signed integer to a <see cref="T:System.Decimal" />.</summary>
		/// <param name="value">The 32-bit signed integer to convert.</param>
		/// <returns>The converted 32-bit signed integer.</returns>
		// Token: 0x06000747 RID: 1863 RVA: 0x00006DC8 File Offset: 0x00004FC8
		[Token(Token = "0x6000747")]
		[Address(RVA = "0xB391A0", Offset = "0xB385A0", VA = "0x10B391A0")]
		public static implicit operator decimal(int value)
		{
			return 0m;
		}

		/// <summary>Defines an implicit conversion of a 32-bit unsigned integer to a <see cref="T:System.Decimal" />.  
		///  This API is not CLS-compliant.</summary>
		/// <param name="value">The 32-bit unsigned integer to convert.</param>
		/// <returns>The converted 32-bit unsigned integer.</returns>
		// Token: 0x06000748 RID: 1864 RVA: 0x00006DE0 File Offset: 0x00004FE0
		[Token(Token = "0x6000748")]
		[Address(RVA = "0xB39110", Offset = "0xB38510", VA = "0x10B39110")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static implicit operator decimal(uint value)
		{
			return 0m;
		}

		/// <summary>Defines an implicit conversion of a 64-bit signed integer to a <see cref="T:System.Decimal" />.</summary>
		/// <param name="value">The 64-bit signed integer to convert.</param>
		/// <returns>The converted 64-bit signed integer.</returns>
		// Token: 0x06000749 RID: 1865 RVA: 0x00006DF8 File Offset: 0x00004FF8
		[Token(Token = "0x6000749")]
		[Address(RVA = "0xB38B60", Offset = "0xB37F60", VA = "0x10B38B60")]
		public static implicit operator decimal(long value)
		{
			return 0m;
		}

		/// <summary>Defines an implicit conversion of a 64-bit unsigned integer to a <see cref="T:System.Decimal" />.  
		///  This API is not CLS-compliant.</summary>
		/// <param name="value">The 64-bit unsigned integer to convert.</param>
		/// <returns>The converted 64-bit unsigned integer.</returns>
		// Token: 0x0600074A RID: 1866 RVA: 0x00006E10 File Offset: 0x00005010
		[Token(Token = "0x600074A")]
		[Address(RVA = "0xB39140", Offset = "0xB38540", VA = "0x10B39140")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static implicit operator decimal(ulong value)
		{
			return 0m;
		}

		/// <summary>Defines an explicit conversion of a single-precision floating-point number to a <see cref="T:System.Decimal" />.</summary>
		/// <param name="value">The single-precision floating-point number to convert.</param>
		/// <returns>The converted single-precision floating point number.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.Decimal.MaxValue" /> or less than <see cref="F:System.Decimal.MinValue" />.  
		/// -or-  
		/// <paramref name="value" /> is <see cref="F:System.Single.NaN" />, <see cref="F:System.Single.PositiveInfinity" />, or <see cref="F:System.Single.NegativeInfinity" />.</exception>
		// Token: 0x0600074B RID: 1867 RVA: 0x00006E28 File Offset: 0x00005028
		[Token(Token = "0x600074B")]
		[Address(RVA = "0xB38CF0", Offset = "0xB380F0", VA = "0x10B38CF0")]
		public static explicit operator decimal(float value)
		{
			return 0m;
		}

		/// <summary>Defines an explicit conversion of a double-precision floating-point number to a <see cref="T:System.Decimal" />.</summary>
		/// <param name="value">The double-precision floating-point number to convert.</param>
		/// <returns>The converted double-precision floating point number.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.Decimal.MaxValue" /> or less than <see cref="F:System.Decimal.MinValue" />.  
		/// -or-  
		/// <paramref name="value" /> is <see cref="F:System.Double.NaN" />, <see cref="F:System.Double.PositiveInfinity" />, or <see cref="F:System.Double.NegativeInfinity" />.</exception>
		// Token: 0x0600074C RID: 1868 RVA: 0x00006E40 File Offset: 0x00005040
		[Token(Token = "0x600074C")]
		[Address(RVA = "0xB38CC0", Offset = "0xB380C0", VA = "0x10B38CC0")]
		public static explicit operator decimal(double value)
		{
			return 0m;
		}

		/// <summary>Defines an explicit conversion of a <see cref="T:System.Decimal" /> to a 32-bit signed integer.</summary>
		/// <param name="value">The value to convert.</param>
		/// <returns>A 32-bit signed integer that represents the converted <see cref="T:System.Decimal" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than <see cref="F:System.Int32.MinValue" /> or greater than <see cref="F:System.Int32.MaxValue" />.</exception>
		// Token: 0x0600074D RID: 1869 RVA: 0x00006E58 File Offset: 0x00005058
		[Token(Token = "0x600074D")]
		[Address(RVA = "0xB38EF0", Offset = "0xB382F0", VA = "0x10B38EF0")]
		public static explicit operator int(decimal value)
		{
			return 0;
		}

		/// <summary>Defines an explicit conversion of a <see cref="T:System.Decimal" /> to a 64-bit signed integer.</summary>
		/// <param name="value">The value to convert.</param>
		/// <returns>A 64-bit signed integer that represents the converted <see cref="T:System.Decimal" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than <see cref="F:System.Int64.MinValue" /> or greater than <see cref="F:System.Int64.MaxValue" />.</exception>
		// Token: 0x0600074E RID: 1870 RVA: 0x00006E70 File Offset: 0x00005070
		[Token(Token = "0x600074E")]
		[Address(RVA = "0xB38DE0", Offset = "0xB381E0", VA = "0x10B38DE0")]
		public static explicit operator long(decimal value)
		{
			return 0L;
		}

		/// <summary>Defines an explicit conversion of a <see cref="T:System.Decimal" /> to a 64-bit unsigned integer.  
		///  This API is not CLS-compliant.</summary>
		/// <param name="value">The value to convert.</param>
		/// <returns>A 64-bit unsigned integer that represents the converted <see cref="T:System.Decimal" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is negative or greater than <see cref="F:System.UInt64.MaxValue" />.</exception>
		// Token: 0x0600074F RID: 1871 RVA: 0x00006E88 File Offset: 0x00005088
		[Token(Token = "0x600074F")]
		[Address(RVA = "0xB38F50", Offset = "0xB38350", VA = "0x10B38F50")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static explicit operator ulong(decimal value)
		{
			return 0UL;
		}

		/// <summary>Defines an explicit conversion of a <see cref="T:System.Decimal" /> to a single-precision floating-point number.</summary>
		/// <param name="value">The value to convert.</param>
		/// <returns>A single-precision floating-point number that represents the converted <see cref="T:System.Decimal" />.</returns>
		// Token: 0x06000750 RID: 1872 RVA: 0x00006EA0 File Offset: 0x000050A0
		[Token(Token = "0x6000750")]
		[Address(RVA = "0xB38D80", Offset = "0xB38180", VA = "0x10B38D80")]
		public static explicit operator float(decimal value)
		{
			return 0f;
		}

		/// <summary>Defines an explicit conversion of a <see cref="T:System.Decimal" /> to a double-precision floating-point number.</summary>
		/// <param name="value">The value to convert.</param>
		/// <returns>A double-precision floating-point number that represents the converted <see cref="T:System.Decimal" />.</returns>
		// Token: 0x06000751 RID: 1873 RVA: 0x00006EB8 File Offset: 0x000050B8
		[Token(Token = "0x6000751")]
		[Address(RVA = "0xB38D20", Offset = "0xB38120", VA = "0x10B38D20")]
		public static explicit operator double(decimal value)
		{
			return 0.0;
		}

		/// <summary>Negates the value of the specified <see cref="T:System.Decimal" /> operand.</summary>
		/// <param name="d">The value to negate.</param>
		/// <returns>The result of <paramref name="d" /> multiplied by negative one (-1).</returns>
		// Token: 0x06000752 RID: 1874 RVA: 0x00006ED0 File Offset: 0x000050D0
		[Token(Token = "0x6000752")]
		[Address(RVA = "0xB395A0", Offset = "0xB389A0", VA = "0x10B395A0")]
		public static decimal operator -(decimal d)
		{
			return 0m;
		}

		/// <summary>Increments the <see cref="T:System.Decimal" /> operand by 1.</summary>
		/// <param name="d">The value to increment.</param>
		/// <returns>The value of <paramref name="d" /> incremented by 1.</returns>
		/// <exception cref="T:System.OverflowException">The return value is less than <see cref="F:System.Decimal.MinValue" /> or greater than <see cref="F:System.Decimal.MaxValue" />.</exception>
		// Token: 0x06000753 RID: 1875 RVA: 0x00006EE8 File Offset: 0x000050E8
		[Token(Token = "0x6000753")]
		[Address(RVA = "0xB39290", Offset = "0xB38690", VA = "0x10B39290")]
		public static decimal operator ++(decimal d)
		{
			return 0m;
		}

		/// <summary>Adds two specified <see cref="T:System.Decimal" /> values.</summary>
		/// <param name="d1">The first value to add.</param>
		/// <param name="d2">The second value to add.</param>
		/// <returns>The result of adding <paramref name="d1" /> and <paramref name="d2" />.</returns>
		/// <exception cref="T:System.OverflowException">The return value is less than <see cref="F:System.Decimal.MinValue" /> or greater than <see cref="F:System.Decimal.MaxValue" />.</exception>
		// Token: 0x06000754 RID: 1876 RVA: 0x00006F00 File Offset: 0x00005100
		[Token(Token = "0x6000754")]
		[Address(RVA = "0xB38BA0", Offset = "0xB37FA0", VA = "0x10B38BA0")]
		public static decimal operator +(decimal d1, decimal d2)
		{
			return 0m;
		}

		/// <summary>Subtracts two specified <see cref="T:System.Decimal" /> values.</summary>
		/// <param name="d1">The minuend.</param>
		/// <param name="d2">The subtrahend.</param>
		/// <returns>The result of subtracting <paramref name="d2" /> from <paramref name="d1" />.</returns>
		/// <exception cref="T:System.OverflowException">The return value is less than <see cref="F:System.Decimal.MinValue" /> or greater than <see cref="F:System.Decimal.MaxValue" />.</exception>
		// Token: 0x06000755 RID: 1877 RVA: 0x00006F18 File Offset: 0x00005118
		[Token(Token = "0x6000755")]
		[Address(RVA = "0xB39540", Offset = "0xB38940", VA = "0x10B39540")]
		public static decimal operator -(decimal d1, decimal d2)
		{
			return 0m;
		}

		/// <summary>Multiplies two specified <see cref="T:System.Decimal" /> values.</summary>
		/// <param name="d1">The first value to multiply.</param>
		/// <param name="d2">The second value to multiply.</param>
		/// <returns>The result of multiplying <paramref name="d1" /> by <paramref name="d2" />.</returns>
		/// <exception cref="T:System.OverflowException">The return value is less than <see cref="F:System.Decimal.MinValue" /> or greater than <see cref="F:System.Decimal.MaxValue" />.</exception>
		// Token: 0x06000756 RID: 1878 RVA: 0x00006F30 File Offset: 0x00005130
		[Token(Token = "0x6000756")]
		[Address(RVA = "0xB394E0", Offset = "0xB388E0", VA = "0x10B394E0")]
		public static decimal operator *(decimal d1, decimal d2)
		{
			return 0m;
		}

		/// <summary>Divides two specified <see cref="T:System.Decimal" /> values.</summary>
		/// <param name="d1">The dividend.</param>
		/// <param name="d2">The divisor.</param>
		/// <returns>The result of dividing <paramref name="d1" /> by <paramref name="d2" />.</returns>
		/// <exception cref="T:System.DivideByZeroException">
		///   <paramref name="d2" /> is zero.</exception>
		/// <exception cref="T:System.OverflowException">The return value is less than <see cref="F:System.Decimal.MinValue" /> or greater than <see cref="F:System.Decimal.MaxValue" />.</exception>
		// Token: 0x06000757 RID: 1879 RVA: 0x00006F48 File Offset: 0x00005148
		[Token(Token = "0x6000757")]
		[Address(RVA = "0xB38C00", Offset = "0xB38000", VA = "0x10B38C00")]
		public static decimal operator /(decimal d1, decimal d2)
		{
			return 0m;
		}

		/// <summary>Returns the remainder resulting from dividing two specified <see cref="T:System.Decimal" /> values.</summary>
		/// <param name="d1">The dividend.</param>
		/// <param name="d2">The divisor.</param>
		/// <returns>The remainder resulting from dividing <paramref name="d1" /> by <paramref name="d2" />.</returns>
		/// <exception cref="T:System.DivideByZeroException">
		///   <paramref name="d2" /> is <see langword="zero" />.</exception>
		/// <exception cref="T:System.OverflowException">The return value is less than <see cref="F:System.Decimal.MinValue" /> or greater than <see cref="F:System.Decimal.MaxValue" />.</exception>
		// Token: 0x06000758 RID: 1880 RVA: 0x00006F60 File Offset: 0x00005160
		[Token(Token = "0x6000758")]
		[Address(RVA = "0xB39470", Offset = "0xB38870", VA = "0x10B39470")]
		public static decimal operator %(decimal d1, decimal d2)
		{
			return 0m;
		}

		/// <summary>Returns a value that indicates whether two <see cref="T:System.Decimal" /> values are equal.</summary>
		/// <param name="d1">The first value to compare.</param>
		/// <param name="d2">The second value to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="d1" /> and <paramref name="d2" /> are equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000759 RID: 1881 RVA: 0x00006F78 File Offset: 0x00005178
		[Token(Token = "0x6000759")]
		[Address(RVA = "0xB38C60", Offset = "0xB38060", VA = "0x10B38C60")]
		public static bool operator ==(decimal d1, decimal d2)
		{
			return default(bool);
		}

		/// <summary>Returns a value that indicates whether two <see cref="T:System.Decimal" /> objects have different values.</summary>
		/// <param name="d1">The first value to compare.</param>
		/// <param name="d2">The second value to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="d1" /> and <paramref name="d2" /> are not equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600075A RID: 1882 RVA: 0x00006F90 File Offset: 0x00005190
		[Token(Token = "0x600075A")]
		[Address(RVA = "0xB39350", Offset = "0xB38750", VA = "0x10B39350")]
		public static bool operator !=(decimal d1, decimal d2)
		{
			return default(bool);
		}

		/// <summary>Returns a value indicating whether a specified <see cref="T:System.Decimal" /> is less than another specified <see cref="T:System.Decimal" />.</summary>
		/// <param name="d1">The first value to compare.</param>
		/// <param name="d2">The second value to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="d1" /> is less than <paramref name="d2" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600075B RID: 1883 RVA: 0x00006FA8 File Offset: 0x000051A8
		[Token(Token = "0x600075B")]
		[Address(RVA = "0xB39410", Offset = "0xB38810", VA = "0x10B39410")]
		public static bool operator <(decimal d1, decimal d2)
		{
			return default(bool);
		}

		/// <summary>Returns a value indicating whether a specified <see cref="T:System.Decimal" /> is less than or equal to another specified <see cref="T:System.Decimal" />.</summary>
		/// <param name="d1">The first value to compare.</param>
		/// <param name="d2">The second value to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="d1" /> is less than or equal to <paramref name="d2" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600075C RID: 1884 RVA: 0x00006FC0 File Offset: 0x000051C0
		[Token(Token = "0x600075C")]
		[Address(RVA = "0xB393B0", Offset = "0xB387B0", VA = "0x10B393B0")]
		public static bool operator <=(decimal d1, decimal d2)
		{
			return default(bool);
		}

		/// <summary>Returns a value indicating whether a specified <see cref="T:System.Decimal" /> is greater than another specified <see cref="T:System.Decimal" />.</summary>
		/// <param name="d1">The first value to compare.</param>
		/// <param name="d2">The second value to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="d1" /> is greater than <paramref name="d2" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600075D RID: 1885 RVA: 0x00006FD8 File Offset: 0x000051D8
		[Token(Token = "0x600075D")]
		[Address(RVA = "0xB390B0", Offset = "0xB384B0", VA = "0x10B390B0")]
		public static bool operator >(decimal d1, decimal d2)
		{
			return default(bool);
		}

		/// <summary>Returns a value indicating whether a specified <see cref="T:System.Decimal" /> is greater than or equal to another specified <see cref="T:System.Decimal" />.</summary>
		/// <param name="d1">The first value to compare.</param>
		/// <param name="d2">The second value to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="d1" /> is greater than or equal to <paramref name="d2" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600075E RID: 1886 RVA: 0x00006FF0 File Offset: 0x000051F0
		[Token(Token = "0x600075E")]
		[Address(RVA = "0xB39050", Offset = "0xB38450", VA = "0x10B39050")]
		public static bool operator >=(decimal d1, decimal d2)
		{
			return default(bool);
		}

		/// <summary>Returns the <see cref="T:System.TypeCode" /> for value type <see cref="T:System.Decimal" />.</summary>
		/// <returns>The enumerated constant <see cref="F:System.TypeCode.Decimal" />.</returns>
		// Token: 0x0600075F RID: 1887 RVA: 0x00007008 File Offset: 0x00005208
		[Token(Token = "0x600075F")]
		[Address(RVA = "0x3E6770", Offset = "0x3E5B70", VA = "0x103E6770", Slot = "6")]
		public TypeCode GetTypeCode()
		{
			return TypeCode.Empty;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToBoolean(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>
		///   <see langword="true" /> if the value of the current instance is not zero; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000760 RID: 1888 RVA: 0x00007020 File Offset: 0x00005220
		[Token(Token = "0x6000760")]
		[Address(RVA = "0xB37230", Offset = "0xB36630", VA = "0x10B37230", Slot = "7")]
		bool IConvertible.ToBoolean(IFormatProvider provider)
		{
			return default(bool);
		}

		/// <summary>This conversion is not supported. Attempting to use this method throws an <see cref="T:System.InvalidCastException" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>None. This conversion is not supported.</returns>
		/// <exception cref="T:System.InvalidCastException">In all cases.</exception>
		// Token: 0x06000761 RID: 1889 RVA: 0x00007038 File Offset: 0x00005238
		[Token(Token = "0x6000761")]
		[Address(RVA = "0xB37310", Offset = "0xB36710", VA = "0x10B37310", Slot = "8")]
		char IConvertible.ToChar(IFormatProvider provider)
		{
			return '\0';
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToSByte(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.SByte" />.</returns>
		/// <exception cref="T:System.OverflowException">The resulting integer value is less than <see cref="F:System.SByte.MinValue" /> or greater than <see cref="F:System.SByte.MaxValue" />.</exception>
		// Token: 0x06000762 RID: 1890 RVA: 0x00007050 File Offset: 0x00005250
		[Token(Token = "0x6000762")]
		[Address(RVA = "0xB37630", Offset = "0xB36A30", VA = "0x10B37630", Slot = "9")]
		sbyte IConvertible.ToSByte(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToByte(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Byte" />.</returns>
		/// <exception cref="T:System.OverflowException">The resulting integer value is less than <see cref="F:System.Byte.MinValue" /> or greater than <see cref="F:System.Byte.MaxValue" />.</exception>
		// Token: 0x06000763 RID: 1891 RVA: 0x00007068 File Offset: 0x00005268
		[Token(Token = "0x6000763")]
		[Address(RVA = "0xB372A0", Offset = "0xB366A0", VA = "0x10B372A0", Slot = "10")]
		byte IConvertible.ToByte(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt16(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Int16" />.</returns>
		/// <exception cref="T:System.OverflowException">The resulting integer value is less than <see cref="F:System.Int16.MinValue" /> or greater than <see cref="F:System.Int16.MaxValue" />.</exception>
		// Token: 0x06000764 RID: 1892 RVA: 0x00007080 File Offset: 0x00005280
		[Token(Token = "0x6000764")]
		[Address(RVA = "0xB374E0", Offset = "0xB368E0", VA = "0x10B374E0", Slot = "11")]
		short IConvertible.ToInt16(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt16(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.UInt16" />.</returns>
		/// <exception cref="T:System.OverflowException">The resulting integer value is less than <see cref="F:System.UInt16.MinValue" /> or greater than <see cref="F:System.UInt16.MaxValue" />.</exception>
		// Token: 0x06000765 RID: 1893 RVA: 0x00007098 File Offset: 0x00005298
		[Token(Token = "0x6000765")]
		[Address(RVA = "0xB37790", Offset = "0xB36B90", VA = "0x10B37790", Slot = "12")]
		ushort IConvertible.ToUInt16(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt32(System.IFormatProvider)" />.</summary>
		/// <param name="provider">The parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Int32" />.</returns>
		/// <exception cref="T:System.OverflowException">The resulting integer value is less than <see cref="F:System.Int32.MinValue" /> or greater than <see cref="F:System.Int32.MaxValue" />.</exception>
		// Token: 0x06000766 RID: 1894 RVA: 0x000070B0 File Offset: 0x000052B0
		[Token(Token = "0x6000766")]
		[Address(RVA = "0xB37550", Offset = "0xB36950", VA = "0x10B37550", Slot = "13")]
		int IConvertible.ToInt32(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt32(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.UInt32" />.</returns>
		/// <exception cref="T:System.OverflowException">The resulting integer value is less than <see cref="F:System.UInt32.MinValue" /> or greater than <see cref="F:System.UInt32.MaxValue" />.</exception>
		// Token: 0x06000767 RID: 1895 RVA: 0x000070C8 File Offset: 0x000052C8
		[Token(Token = "0x6000767")]
		[Address(RVA = "0xB37800", Offset = "0xB36C00", VA = "0x10B37800", Slot = "14")]
		uint IConvertible.ToUInt32(IFormatProvider provider)
		{
			return 0U;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt64(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Int64" />.</returns>
		/// <exception cref="T:System.OverflowException">The resulting integer value is less than <see cref="F:System.Int64.MinValue" /> or greater than <see cref="F:System.Int64.MaxValue" />.</exception>
		// Token: 0x06000768 RID: 1896 RVA: 0x000070E0 File Offset: 0x000052E0
		[Token(Token = "0x6000768")]
		[Address(RVA = "0xB375C0", Offset = "0xB369C0", VA = "0x10B375C0", Slot = "15")]
		long IConvertible.ToInt64(IFormatProvider provider)
		{
			return 0L;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt64(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.UInt64" />.</returns>
		/// <exception cref="T:System.OverflowException">The resulting integer value is less than <see cref="F:System.UInt64.MinValue" /> or greater than <see cref="F:System.UInt64.MaxValue" />.</exception>
		// Token: 0x06000769 RID: 1897 RVA: 0x000070F8 File Offset: 0x000052F8
		[Token(Token = "0x6000769")]
		[Address(RVA = "0xB37870", Offset = "0xB36C70", VA = "0x10B37870", Slot = "16")]
		ulong IConvertible.ToUInt64(IFormatProvider provider)
		{
			return 0UL;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToSingle(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Single" />.</returns>
		// Token: 0x0600076A RID: 1898 RVA: 0x00007110 File Offset: 0x00005310
		[Token(Token = "0x600076A")]
		[Address(RVA = "0xB376A0", Offset = "0xB36AA0", VA = "0x10B376A0", Slot = "17")]
		float IConvertible.ToSingle(IFormatProvider provider)
		{
			return 0f;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToDouble(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, converted to a <see cref="T:System.Double" />.</returns>
		// Token: 0x0600076B RID: 1899 RVA: 0x00007128 File Offset: 0x00005328
		[Token(Token = "0x600076B")]
		[Address(RVA = "0xB37470", Offset = "0xB36870", VA = "0x10B37470", Slot = "18")]
		double IConvertible.ToDouble(IFormatProvider provider)
		{
			return 0.0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToDecimal(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current instance, unchanged.</returns>
		// Token: 0x0600076C RID: 1900 RVA: 0x00007140 File Offset: 0x00005340
		[Token(Token = "0x600076C")]
		[Address(RVA = "0x48FAE0", Offset = "0x48EEE0", VA = "0x1048FAE0", Slot = "19")]
		decimal IConvertible.ToDecimal(IFormatProvider provider)
		{
			return 0m;
		}

		/// <summary>This conversion is not supported. Attempting to use this method throws an <see cref="T:System.InvalidCastException" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>None. This conversion is not supported.</returns>
		/// <exception cref="T:System.InvalidCastException">In all cases.</exception>
		// Token: 0x0600076D RID: 1901 RVA: 0x00007158 File Offset: 0x00005358
		[Token(Token = "0x600076D")]
		[Address(RVA = "0xB373C0", Offset = "0xB367C0", VA = "0x10B373C0", Slot = "20")]
		DateTime IConvertible.ToDateTime(IFormatProvider provider)
		{
			return default(DateTime);
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToType(System.Type,System.IFormatProvider)" />.</summary>
		/// <param name="type">The type to which to convert the value of this <see cref="T:System.Decimal" /> instance.</param>
		/// <param name="provider">An <see cref="T:System.IFormatProvider" /> implementation that supplies culture-specific information about the format of the returned value.</param>
		/// <returns>The value of the current instance, converted to a <paramref name="type" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="type" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The requested type conversion is not supported.</exception>
		// Token: 0x0600076E RID: 1902 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600076E")]
		[Address(RVA = "0xB37710", Offset = "0xB36B10", VA = "0x10B37710", Slot = "22")]
		object IConvertible.ToType(Type type, IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600076F")]
		[Address(RVA = "0xB386B0", Offset = "0xB37AB0", VA = "0x10B386B0")]
		static Decimal()
		{
		}

		// Token: 0x04000313 RID: 787
		[Token(Token = "0x4000313")]
		private const int SignMask = -2147483648;

		// Token: 0x04000314 RID: 788
		[Token(Token = "0x4000314")]
		private const byte DECIMAL_NEG = 128;

		// Token: 0x04000315 RID: 789
		[Token(Token = "0x4000315")]
		private const byte DECIMAL_ADD = 0;

		// Token: 0x04000316 RID: 790
		[Token(Token = "0x4000316")]
		private const int ScaleMask = 16711680;

		// Token: 0x04000317 RID: 791
		[Token(Token = "0x4000317")]
		private const int ScaleShift = 16;

		// Token: 0x04000318 RID: 792
		[Token(Token = "0x4000318")]
		private const int MaxInt32Scale = 9;

		// Token: 0x04000319 RID: 793
		[Token(Token = "0x4000319")]
		private static uint[] Powers10;

		/// <summary>Represents the number zero (0).</summary>
		// Token: 0x0400031A RID: 794
		[Token(Token = "0x400031A")]
		[Attribute(Name = "DecimalConstantAttribute", RVA = "0x419F0", Offset = "0x40DF0")]
		public static readonly decimal Zero;

		/// <summary>Represents the number one (1).</summary>
		// Token: 0x0400031B RID: 795
		[Token(Token = "0x400031B")]
		[Attribute(Name = "DecimalConstantAttribute", RVA = "0x42B70", Offset = "0x41F70")]
		public static readonly decimal One;

		/// <summary>Represents the number negative one (-1).</summary>
		// Token: 0x0400031C RID: 796
		[Token(Token = "0x400031C")]
		[Attribute(Name = "DecimalConstantAttribute", RVA = "0x42C40", Offset = "0x42040")]
		public static readonly decimal MinusOne;

		/// <summary>Represents the largest possible value of <see cref="T:System.Decimal" />. This field is constant and read-only.</summary>
		// Token: 0x0400031D RID: 797
		[Token(Token = "0x400031D")]
		[Attribute(Name = "DecimalConstantAttribute", RVA = "0x42CF0", Offset = "0x420F0")]
		public static readonly decimal MaxValue;

		/// <summary>Represents the smallest possible value of <see cref="T:System.Decimal" />. This field is constant and read-only.</summary>
		// Token: 0x0400031E RID: 798
		[Token(Token = "0x400031E")]
		[Attribute(Name = "DecimalConstantAttribute", RVA = "0x42DC0", Offset = "0x421C0")]
		public static readonly decimal MinValue;

		// Token: 0x0400031F RID: 799
		[Token(Token = "0x400031F")]
		[Attribute(Name = "DecimalConstantAttribute", RVA = "0x42E90", Offset = "0x42290")]
		private static readonly decimal NearNegativeZero;

		// Token: 0x04000320 RID: 800
		[Token(Token = "0x4000320")]
		[Attribute(Name = "DecimalConstantAttribute", RVA = "0x43070", Offset = "0x42470")]
		private static readonly decimal NearPositiveZero;

		// Token: 0x04000321 RID: 801
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000321")]
		private int flags;

		// Token: 0x04000322 RID: 802
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000322")]
		private int hi;

		// Token: 0x04000323 RID: 803
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000323")]
		private int lo;

		// Token: 0x04000324 RID: 804
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000324")]
		private int mid;
	}
}
