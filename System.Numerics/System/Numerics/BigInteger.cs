using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System.Numerics
{
	/// <summary>Represents an arbitrarily large signed integer.</summary>
	// Token: 0x02000003 RID: 3
	[Token(Token = "0x2000003")]
	[Serializable]
	public struct BigInteger : IFormattable, IComparable, IComparable<BigInteger>, IEquatable<BigInteger>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Numerics.BigInteger" /> structure using a 32-bit signed integer value.</summary>
		/// <param name="value">A 32-bit signed integer.</param>
		// Token: 0x06000002 RID: 2 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000002")]
		[Address(RVA = "0x101A740", Offset = "0x1019B40", VA = "0x1101A740")]
		public BigInteger(int value)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Numerics.BigInteger" /> structure using an unsigned 32-bit integer value.</summary>
		/// <param name="value">An unsigned 32-bit integer value.</param>
		// Token: 0x06000003 RID: 3 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000003")]
		[Address(RVA = "0x101A7B0", Offset = "0x1019BB0", VA = "0x1101A7B0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public BigInteger(uint value)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Numerics.BigInteger" /> structure using a 64-bit signed integer value.</summary>
		/// <param name="value">A 64-bit signed integer.</param>
		// Token: 0x06000004 RID: 4 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000004")]
		[Address(RVA = "0x101A510", Offset = "0x1019910", VA = "0x1101A510")]
		public BigInteger(long value)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Numerics.BigInteger" /> structure with an unsigned 64-bit integer value.</summary>
		/// <param name="value">An unsigned 64-bit integer.</param>
		// Token: 0x06000005 RID: 5 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000005")]
		[Address(RVA = "0x101A660", Offset = "0x1019A60", VA = "0x1101A660")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public BigInteger(ulong value)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Numerics.BigInteger" /> structure using the values in a byte array.</summary>
		/// <param name="value">An array of byte values in little-endian order.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		// Token: 0x06000006 RID: 6 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000006")]
		[Address(RVA = "0x101A470", Offset = "0x1019870", VA = "0x1101A470")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public BigInteger(byte[] value)
		{
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000007")]
		[Address(RVA = "0x101A9B0", Offset = "0x1019DB0", VA = "0x1101A9B0")]
		public BigInteger(ReadOnlySpan<byte> value)
		{
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000008")]
		[Address(RVA = "0x1D0760", Offset = "0x1CFB60", VA = "0x101D0760")]
		internal BigInteger(int n, uint[] rgu)
		{
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000009")]
		[Address(RVA = "0x101A830", Offset = "0x1019C30", VA = "0x1101A830")]
		internal BigInteger(uint[] value, bool negative)
		{
		}

		/// <summary>Gets a value that represents the number 0 (zero).</summary>
		/// <returns>An integer whose value is 0 (zero).</returns>
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000A RID: 10 RVA: 0x00002058 File Offset: 0x00000258
		[Token(Token = "0x17000001")]
		public static BigInteger Zero
		{
			[Token(Token = "0x600000A")]
			[Address(RVA = "0x101AE00", Offset = "0x101A200", VA = "0x1101AE00")]
			get
			{
				return default(BigInteger);
			}
		}

		/// <summary>Indicates whether the value of the current <see cref="T:System.Numerics.BigInteger" /> object is <see cref="P:System.Numerics.BigInteger.Zero" />.</summary>
		/// <returns>
		///   <see langword="true" /> if the value of the <see cref="T:System.Numerics.BigInteger" /> object is <see cref="P:System.Numerics.BigInteger.Zero" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000B RID: 11 RVA: 0x00002070 File Offset: 0x00000270
		[Token(Token = "0x17000002")]
		public bool IsZero
		{
			[Token(Token = "0x600000B")]
			[Address(RVA = "0x246D30", Offset = "0x246130", VA = "0x10246D30")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Converts the string representation of a number in a specified culture-specific format to its <see cref="T:System.Numerics.BigInteger" /> equivalent.</summary>
		/// <param name="value">A string that contains a number to convert.</param>
		/// <param name="provider">An object that provides culture-specific formatting information about <paramref name="value" />.</param>
		/// <returns>A value that is equivalent to the number specified in the <paramref name="value" /> parameter.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> is not in the correct format.</exception>
		// Token: 0x0600000C RID: 12 RVA: 0x00002088 File Offset: 0x00000288
		[Token(Token = "0x600000C")]
		[Address(RVA = "0x1019AB0", Offset = "0x1018EB0", VA = "0x11019AB0")]
		public static BigInteger Parse(string value, IFormatProvider provider)
		{
			return default(BigInteger);
		}

		/// <summary>Converts the string representation of a number in a specified style and culture-specific format to its <see cref="T:System.Numerics.BigInteger" /> equivalent.</summary>
		/// <param name="value">A string that contains a number to convert.</param>
		/// <param name="style">A bitwise combination of the enumeration values that specify the permitted format of <paramref name="value" />.</param>
		/// <param name="provider">An object that provides culture-specific formatting information about <paramref name="value" />.</param>
		/// <returns>A value that is equivalent to the number specified in the <paramref name="value" /> parameter.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="style" /> is not a <see cref="T:System.Globalization.NumberStyles" /> value.  
		/// -or-  
		/// <paramref name="style" /> includes the <see cref="F:System.Globalization.NumberStyles.AllowHexSpecifier" /> or <see cref="F:System.Globalization.NumberStyles.HexNumber" /> flag along with another value.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> does not comply with the input pattern specified by <paramref name="style" />.</exception>
		// Token: 0x0600000D RID: 13 RVA: 0x000020A0 File Offset: 0x000002A0
		[Token(Token = "0x600000D")]
		[Address(RVA = "0x1019B20", Offset = "0x1018F20", VA = "0x11019B20")]
		public static BigInteger Parse(string value, NumberStyles style, IFormatProvider provider)
		{
			return default(BigInteger);
		}

		/// <summary>Returns the hash code for the current <see cref="T:System.Numerics.BigInteger" /> object.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x0600000E RID: 14 RVA: 0x000020B8 File Offset: 0x000002B8
		[Token(Token = "0x600000E")]
		[Address(RVA = "0x1019A60", Offset = "0x1018E60", VA = "0x11019A60", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Returns a value that indicates whether the current instance and a specified object have the same value.</summary>
		/// <param name="obj">The object to compare.</param>
		/// <returns>
		///   <see langword="true" /> if the <paramref name="obj" /> argument is a <see cref="T:System.Numerics.BigInteger" /> object, and its value is equal to the value of the current <see cref="T:System.Numerics.BigInteger" /> instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600000F RID: 15 RVA: 0x000020D0 File Offset: 0x000002D0
		[Token(Token = "0x600000F")]
		[Address(RVA = "0x10199A0", Offset = "0x1018DA0", VA = "0x110199A0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns a value that indicates whether the current instance and a signed 64-bit integer have the same value.</summary>
		/// <param name="other">The signed 64-bit integer value to compare.</param>
		/// <returns>
		///   <see langword="true" /> if the signed 64-bit integer and the current instance have the same value; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000010 RID: 16 RVA: 0x000020E8 File Offset: 0x000002E8
		[Token(Token = "0x6000010")]
		[Address(RVA = "0x1019900", Offset = "0x1018D00", VA = "0x11019900")]
		public bool Equals(long other)
		{
			return default(bool);
		}

		/// <summary>Returns a value that indicates whether the current instance and a specified <see cref="T:System.Numerics.BigInteger" /> object have the same value.</summary>
		/// <param name="other">The object to compare.</param>
		/// <returns>
		///   <see langword="true" /> if this <see cref="T:System.Numerics.BigInteger" /> object and <paramref name="other" /> have the same value; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000011 RID: 17 RVA: 0x00002100 File Offset: 0x00000300
		[Token(Token = "0x6000011")]
		[Address(RVA = "0x1019840", Offset = "0x1018C40", VA = "0x11019840", Slot = "7")]
		public bool Equals(BigInteger other)
		{
			return default(bool);
		}

		/// <summary>Compares this instance to a signed 64-bit integer and returns an integer that indicates whether the value of this instance is less than, equal to, or greater than the value of the signed 64-bit integer.</summary>
		/// <param name="other">The signed 64-bit integer to compare.</param>
		/// <returns>A signed integer value that indicates the relationship of this instance to <paramref name="other" />, as shown in the following table.  
		///   Return value  
		///
		///   Description  
		///
		///   Less than zero  
		///
		///   The current instance is less than <paramref name="other" />.  
		///
		///   Zero  
		///
		///   The current instance equals <paramref name="other" />.  
		///
		///   Greater than zero  
		///
		///   The current instance is greater than <paramref name="other" />.</returns>
		// Token: 0x06000012 RID: 18 RVA: 0x00002118 File Offset: 0x00000318
		[Token(Token = "0x6000012")]
		[Address(RVA = "0x1019770", Offset = "0x1018B70", VA = "0x11019770")]
		public int CompareTo(long other)
		{
			return 0;
		}

		/// <summary>Compares this instance to a second <see cref="T:System.Numerics.BigInteger" /> and returns an integer that indicates whether the value of this instance is less than, equal to, or greater than the value of the specified object.</summary>
		/// <param name="other">The object to compare.</param>
		/// <returns>A signed integer value that indicates the relationship of this instance to <paramref name="other" />, as shown in the following table.  
		///   Return value  
		///
		///   Description  
		///
		///   Less than zero  
		///
		///   The current instance is less than <paramref name="other" />.  
		///
		///   Zero  
		///
		///   The current instance equals <paramref name="other" />.  
		///
		///   Greater than zero  
		///
		///   The current instance is greater than <paramref name="other" />.</returns>
		// Token: 0x06000013 RID: 19 RVA: 0x00002130 File Offset: 0x00000330
		[Token(Token = "0x6000013")]
		[Address(RVA = "0x1019650", Offset = "0x1018A50", VA = "0x11019650", Slot = "6")]
		public int CompareTo(BigInteger other)
		{
			return 0;
		}

		/// <summary>Compares this instance to a specified object and returns an integer that indicates whether the value of this instance is less than, equal to, or greater than the value of the specified object.</summary>
		/// <param name="obj">The object to compare.</param>
		/// <returns>A signed integer that indicates the relationship of the current instance to the <paramref name="obj" /> parameter, as shown in the following table.  
		///   Return value  
		///
		///   Description  
		///
		///   Less than zero  
		///
		///   The current instance is less than <paramref name="obj" />.  
		///
		///   Zero  
		///
		///   The current instance equals <paramref name="obj" />.  
		///
		///   Greater than zero  
		///
		///   The current instance is greater than <paramref name="obj" />, or the <paramref name="obj" /> parameter is <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="obj" /> is not a <see cref="T:System.Numerics.BigInteger" />.</exception>
		// Token: 0x06000014 RID: 20 RVA: 0x00002148 File Offset: 0x00000348
		[Token(Token = "0x6000014")]
		[Address(RVA = "0x10195B0", Offset = "0x10189B0", VA = "0x110195B0", Slot = "5")]
		public int CompareTo(object obj)
		{
			return 0;
		}

		/// <summary>Converts a <see cref="T:System.Numerics.BigInteger" /> value to a byte array.</summary>
		/// <returns>The value of the current <see cref="T:System.Numerics.BigInteger" /> object converted to an array of bytes.</returns>
		// Token: 0x06000015 RID: 21 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000015")]
		[Address(RVA = "0x1019DB0", Offset = "0x10191B0", VA = "0x11019DB0")]
		public byte[] ToByteArray()
		{
			return null;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000016")]
		[Address(RVA = "0x1019E80", Offset = "0x1019280", VA = "0x11019E80")]
		private byte[] TryGetBytes(BigInteger.GetBytesMode mode, Span<byte> destination, ref int bytesWritten)
		{
			return null;
		}

		/// <summary>Converts the numeric value of the current <see cref="T:System.Numerics.BigInteger" /> object to its equivalent string representation.</summary>
		/// <returns>The string representation of the current <see cref="T:System.Numerics.BigInteger" /> value.</returns>
		// Token: 0x06000017 RID: 23 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000017")]
		[Address(RVA = "0x1019E20", Offset = "0x1019220", VA = "0x11019E20", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Converts the numeric value of the current <see cref="T:System.Numerics.BigInteger" /> object to its equivalent string representation by using the specified culture-specific formatting information.</summary>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>The string representation of the current <see cref="T:System.Numerics.BigInteger" /> value in the format specified by the <paramref name="provider" /> parameter.</returns>
		// Token: 0x06000018 RID: 24 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000018")]
		[Address(RVA = "0x1019DF0", Offset = "0x10191F0", VA = "0x11019DF0")]
		public string ToString(IFormatProvider provider)
		{
			return null;
		}

		/// <summary>Converts the numeric value of the current <see cref="T:System.Numerics.BigInteger" /> object to its equivalent string representation by using the specified format and culture-specific format information.</summary>
		/// <param name="format">A standard or custom numeric format string.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>The string representation of the current <see cref="T:System.Numerics.BigInteger" /> value as specified by the <paramref name="format" /> and <paramref name="provider" /> parameters.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="format" /> is not a valid format string.</exception>
		// Token: 0x06000019 RID: 25 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000019")]
		[Address(RVA = "0x1019E50", Offset = "0x1019250", VA = "0x11019E50", Slot = "4")]
		public string ToString(string format, IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002160 File Offset: 0x00000360
		[Token(Token = "0x600001A")]
		[Address(RVA = "0x1019400", Offset = "0x1018800", VA = "0x11019400")]
		private static BigInteger Add(uint[] leftBits, int leftSign, uint[] rightBits, int rightSign)
		{
			return default(BigInteger);
		}

		/// <summary>Subtracts a <see cref="T:System.Numerics.BigInteger" /> value from another <see cref="T:System.Numerics.BigInteger" /> value.</summary>
		/// <param name="left">The value to subtract from (the minuend).</param>
		/// <param name="right">The value to subtract (the subtrahend).</param>
		/// <returns>The result of subtracting <paramref name="right" /> from <paramref name="left" />.</returns>
		// Token: 0x0600001B RID: 27 RVA: 0x00002178 File Offset: 0x00000378
		[Token(Token = "0x600001B")]
		[Address(RVA = "0x101BCD0", Offset = "0x101B0D0", VA = "0x1101BCD0")]
		public static BigInteger operator -(BigInteger left, BigInteger right)
		{
			return default(BigInteger);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002190 File Offset: 0x00000390
		[Token(Token = "0x600001C")]
		[Address(RVA = "0x1019B40", Offset = "0x1018F40", VA = "0x11019B40")]
		private static BigInteger Subtract(uint[] leftBits, int leftSign, uint[] rightBits, int rightSign)
		{
			return default(BigInteger);
		}

		/// <summary>Defines an implicit conversion of an unsigned byte to a <see cref="T:System.Numerics.BigInteger" /> value.</summary>
		/// <param name="value">The value to convert to a <see cref="T:System.Numerics.BigInteger" />.</param>
		/// <returns>An object that contains the value of the <paramref name="value" /> parameter.</returns>
		// Token: 0x0600001D RID: 29 RVA: 0x000021A8 File Offset: 0x000003A8
		[Token(Token = "0x600001D")]
		[Address(RVA = "0x101B890", Offset = "0x101AC90", VA = "0x1101B890")]
		public static implicit operator BigInteger(byte value)
		{
			return default(BigInteger);
		}

		/// <summary>Defines an implicit conversion of an 8-bit signed integer to a <see cref="T:System.Numerics.BigInteger" /> value.  
		///  This API is not CLS-compliant. The compliant alternative is <see cref="M:System.Numerics.BigInteger.#ctor(System.Int32)" />.</summary>
		/// <param name="value">The value to convert to a <see cref="T:System.Numerics.BigInteger" />.</param>
		/// <returns>An object that contains the value of the <paramref name="value" /> parameter.</returns>
		// Token: 0x0600001E RID: 30 RVA: 0x000021C0 File Offset: 0x000003C0
		[Token(Token = "0x600001E")]
		[Address(RVA = "0x101B7A0", Offset = "0x101ABA0", VA = "0x1101B7A0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static implicit operator BigInteger(sbyte value)
		{
			return default(BigInteger);
		}

		/// <summary>Defines an implicit conversion of a signed 16-bit integer to a <see cref="T:System.Numerics.BigInteger" /> value.</summary>
		/// <param name="value">The value to convert to a <see cref="T:System.Numerics.BigInteger" />.</param>
		/// <returns>An object that contains the value of the <paramref name="value" /> parameter.</returns>
		// Token: 0x0600001F RID: 31 RVA: 0x000021D8 File Offset: 0x000003D8
		[Token(Token = "0x600001F")]
		[Address(RVA = "0x101B800", Offset = "0x101AC00", VA = "0x1101B800")]
		public static implicit operator BigInteger(short value)
		{
			return default(BigInteger);
		}

		/// <summary>Defines an implicit conversion of a 16-bit unsigned integer to a <see cref="T:System.Numerics.BigInteger" /> value.  
		///  This API is not CLS-compliant. The compliant alternative is <see cref="M:System.Numerics.BigInteger.op_Implicit(System.Int32)~System.Numerics.BigInteger" />.</summary>
		/// <param name="value">The value to convert to a <see cref="T:System.Numerics.BigInteger" />.</param>
		/// <returns>An object that contains the value of the <paramref name="value" /> parameter.</returns>
		// Token: 0x06000020 RID: 32 RVA: 0x000021F0 File Offset: 0x000003F0
		[Token(Token = "0x6000020")]
		[Address(RVA = "0x101B830", Offset = "0x101AC30", VA = "0x1101B830")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static implicit operator BigInteger(ushort value)
		{
			return default(BigInteger);
		}

		/// <summary>Defines an implicit conversion of a signed 32-bit integer to a <see cref="T:System.Numerics.BigInteger" /> value.</summary>
		/// <param name="value">The value to convert to a <see cref="T:System.Numerics.BigInteger" />.</param>
		/// <returns>An object that contains the value of the <paramref name="value" /> parameter.</returns>
		// Token: 0x06000021 RID: 33 RVA: 0x00002208 File Offset: 0x00000408
		[Token(Token = "0x6000021")]
		[Address(RVA = "0x101B8C0", Offset = "0x101ACC0", VA = "0x1101B8C0")]
		public static implicit operator BigInteger(int value)
		{
			return default(BigInteger);
		}

		/// <summary>Defines an implicit conversion of a 32-bit unsigned integer to a <see cref="T:System.Numerics.BigInteger" /> value.  
		///  This API is not CLS-compliant. The compliant alternative is <see cref="M:System.Numerics.BigInteger.op_Implicit(System.Int64)~System.Numerics.BigInteger" />.</summary>
		/// <param name="value">The value to convert to a <see cref="T:System.Numerics.BigInteger" />.</param>
		/// <returns>An object that contains the value of the <paramref name="value" /> parameter.</returns>
		// Token: 0x06000022 RID: 34 RVA: 0x00002220 File Offset: 0x00000420
		[Token(Token = "0x6000022")]
		[Address(RVA = "0x101B770", Offset = "0x101AB70", VA = "0x1101B770")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static implicit operator BigInteger(uint value)
		{
			return default(BigInteger);
		}

		/// <summary>Defines an implicit conversion of a signed 64-bit integer to a <see cref="T:System.Numerics.BigInteger" /> value.</summary>
		/// <param name="value">The value to convert to a <see cref="T:System.Numerics.BigInteger" />.</param>
		/// <returns>An object that contains the value of the <paramref name="value" /> parameter.</returns>
		// Token: 0x06000023 RID: 35 RVA: 0x00002238 File Offset: 0x00000438
		[Token(Token = "0x6000023")]
		[Address(RVA = "0x101B7D0", Offset = "0x101ABD0", VA = "0x1101B7D0")]
		public static implicit operator BigInteger(long value)
		{
			return default(BigInteger);
		}

		/// <summary>Defines an implicit conversion of a 64-bit unsigned integer to a <see cref="T:System.Numerics.BigInteger" /> value.  
		///  This API is not CLS-compliant. The compliant alternative is <see cref="T:System.Double" />.</summary>
		/// <param name="value">The value to convert to a <see cref="T:System.Numerics.BigInteger" />.</param>
		/// <returns>An object that contains the value of the <paramref name="value" /> parameter.</returns>
		// Token: 0x06000024 RID: 36 RVA: 0x00002250 File Offset: 0x00000450
		[Token(Token = "0x6000024")]
		[Address(RVA = "0x101B860", Offset = "0x101AC60", VA = "0x1101B860")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static implicit operator BigInteger(ulong value)
		{
			return default(BigInteger);
		}

		/// <summary>Defines an explicit conversion of a <see cref="T:System.Numerics.BigInteger" /> object to an unsigned byte value.</summary>
		/// <param name="value">The value to convert to a <see cref="T:System.Byte" />.</param>
		/// <returns>An object that contains the value of the <paramref name="value" /> parameter.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than <see cref="F:System.Byte.MinValue" /> or greater than <see cref="F:System.Byte.MaxValue" />.</exception>
		// Token: 0x06000025 RID: 37 RVA: 0x00002268 File Offset: 0x00000468
		[Token(Token = "0x6000025")]
		[Address(RVA = "0x101B4D0", Offset = "0x101A8D0", VA = "0x1101B4D0")]
		public static explicit operator byte(BigInteger value)
		{
			return 0;
		}

		/// <summary>Defines an explicit conversion of a <see cref="T:System.Numerics.BigInteger" /> object to a signed 8-bit value.  
		///  This API is not CLS-compliant. The compliant alternative is <see cref="T:System.Int16" />.</summary>
		/// <param name="value">The value to convert to a signed 8-bit value.</param>
		/// <returns>An object that contains the value of the <paramref name="value" /> parameter.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than <see cref="F:System.SByte.MinValue" /> or is greater than <see cref="F:System.SByte.MaxValue" />.</exception>
		// Token: 0x06000026 RID: 38 RVA: 0x00002280 File Offset: 0x00000480
		[Token(Token = "0x6000026")]
		[Address(RVA = "0x101B1E0", Offset = "0x101A5E0", VA = "0x1101B1E0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static explicit operator sbyte(BigInteger value)
		{
			return 0;
		}

		/// <summary>Defines an explicit conversion of a <see cref="T:System.Numerics.BigInteger" /> object to a 16-bit signed integer value.</summary>
		/// <param name="value">The value to convert to a 16-bit signed integer.</param>
		/// <returns>An object that contains the value of the <paramref name="value" /> parameter.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than <see cref="F:System.Int16.MinValue" /> or is greater than <see cref="F:System.Int16.MaxValue" />.</exception>
		// Token: 0x06000027 RID: 39 RVA: 0x00002298 File Offset: 0x00000498
		[Token(Token = "0x6000027")]
		[Address(RVA = "0x101B2B0", Offset = "0x101A6B0", VA = "0x1101B2B0")]
		public static explicit operator short(BigInteger value)
		{
			return 0;
		}

		/// <summary>Defines an explicit conversion of a <see cref="T:System.Numerics.BigInteger" /> object to an unsigned 16-bit integer value.  
		///  This API is not CLS-compliant. The compliant alternative is <see cref="T:System.Int32" />.</summary>
		/// <param name="value">The value to convert to an unsigned 16-bit integer.</param>
		/// <returns>An object that contains the value of the <paramref name="value" /> parameter.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than <see cref="F:System.UInt16.MinValue" /> or is greater than <see cref="F:System.UInt16.MaxValue" />.</exception>
		// Token: 0x06000028 RID: 40 RVA: 0x000022B0 File Offset: 0x000004B0
		[Token(Token = "0x6000028")]
		[Address(RVA = "0x101B170", Offset = "0x101A570", VA = "0x1101B170")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static explicit operator ushort(BigInteger value)
		{
			return 0;
		}

		/// <summary>Defines an explicit conversion of a <see cref="T:System.Numerics.BigInteger" /> object to a 32-bit signed integer value.</summary>
		/// <param name="value">The value to convert to a 32-bit signed integer.</param>
		/// <returns>An object that contains the value of the <paramref name="value" /> parameter.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than <see cref="F:System.Int32.MinValue" /> or is greater than <see cref="F:System.Int32.MaxValue" />.</exception>
		// Token: 0x06000029 RID: 41 RVA: 0x000022C8 File Offset: 0x000004C8
		[Token(Token = "0x6000029")]
		[Address(RVA = "0x101B0B0", Offset = "0x101A4B0", VA = "0x1101B0B0")]
		public static explicit operator int(BigInteger value)
		{
			return 0;
		}

		/// <summary>Defines an explicit conversion of a <see cref="T:System.Numerics.BigInteger" /> object to an unsigned 32-bit integer value.  
		///  This API is not CLS-compliant. The compliant alternative is <see cref="T:System.Int64" />.</summary>
		/// <param name="value">The value to convert to an unsigned 32-bit integer.</param>
		/// <returns>An object that contains the value of the <paramref name="value" /> parameter.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than <see cref="F:System.UInt32.MinValue" /> or is greater than <see cref="F:System.UInt32.MaxValue" />.</exception>
		// Token: 0x0600002A RID: 42 RVA: 0x000022E0 File Offset: 0x000004E0
		[Token(Token = "0x600002A")]
		[Address(RVA = "0x101B320", Offset = "0x101A720", VA = "0x1101B320")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static explicit operator uint(BigInteger value)
		{
			return 0U;
		}

		/// <summary>Defines an explicit conversion of a <see cref="T:System.Numerics.BigInteger" /> object to a 64-bit signed integer value.</summary>
		/// <param name="value">The value to convert to a 64-bit signed integer.</param>
		/// <returns>An object that contains the value of the <paramref name="value" /> parameter.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than <see cref="F:System.Int64.MinValue" /> or is greater than <see cref="F:System.Int64.MaxValue" />.</exception>
		// Token: 0x0600002B RID: 43 RVA: 0x000022F8 File Offset: 0x000004F8
		[Token(Token = "0x600002B")]
		[Address(RVA = "0x101AF10", Offset = "0x101A310", VA = "0x1101AF10")]
		public static explicit operator long(BigInteger value)
		{
			return 0L;
		}

		/// <summary>Defines an explicit conversion of a <see cref="T:System.Numerics.BigInteger" /> object to an unsigned 64-bit integer value.  
		///  This API is not CLS-compliant. The compliant alternative is <see cref="T:System.Double" />.</summary>
		/// <param name="value">The value to convert to an unsigned 64-bit integer.</param>
		/// <returns>An object that contains the value of the <paramref name="value" /> parameter.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than <see cref="F:System.UInt64.MinValue" /> or is greater than <see cref="F:System.UInt64.MaxValue" />.</exception>
		// Token: 0x0600002C RID: 44 RVA: 0x00002310 File Offset: 0x00000510
		[Token(Token = "0x600002C")]
		[Address(RVA = "0x101B000", Offset = "0x101A400", VA = "0x1101B000")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static explicit operator ulong(BigInteger value)
		{
			return 0UL;
		}

		/// <summary>Defines an explicit conversion of a <see cref="T:System.Numerics.BigInteger" /> object to a single-precision floating-point value.</summary>
		/// <param name="value">The value to convert to a single-precision floating-point value.</param>
		/// <returns>An object that contains the closest possible representation of the <paramref name="value" /> parameter.</returns>
		// Token: 0x0600002D RID: 45 RVA: 0x00002328 File Offset: 0x00000528
		[Token(Token = "0x600002D")]
		[Address(RVA = "0x101B250", Offset = "0x101A650", VA = "0x1101B250")]
		public static explicit operator float(BigInteger value)
		{
			return 0f;
		}

		/// <summary>Defines an explicit conversion of a <see cref="T:System.Numerics.BigInteger" /> object to a <see cref="T:System.Double" /> value.</summary>
		/// <param name="value">The value to convert to a <see cref="T:System.Double" />.</param>
		/// <returns>An object that contains the value of the <paramref name="value" /> parameter.</returns>
		// Token: 0x0600002E RID: 46 RVA: 0x00002340 File Offset: 0x00000540
		[Token(Token = "0x600002E")]
		[Address(RVA = "0x101B540", Offset = "0x101A940", VA = "0x1101B540")]
		public static explicit operator double(BigInteger value)
		{
			return 0.0;
		}

		/// <summary>Defines an explicit conversion of a <see cref="T:System.Numerics.BigInteger" /> object to a <see cref="T:System.Decimal" /> value.</summary>
		/// <param name="value">The value to convert to a <see cref="T:System.Decimal" />.</param>
		/// <returns>An object that contains the value of the <paramref name="value" /> parameter.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than <see cref="F:System.Decimal.MinValue" /> or greater than <see cref="F:System.Decimal.MaxValue" />.</exception>
		// Token: 0x0600002F RID: 47 RVA: 0x00002358 File Offset: 0x00000558
		[Token(Token = "0x600002F")]
		[Address(RVA = "0x101B3A0", Offset = "0x101A7A0", VA = "0x1101B3A0")]
		public static explicit operator decimal(BigInteger value)
		{
			return 0m;
		}

		/// <summary>Negates a specified BigInteger value.</summary>
		/// <param name="value">The value to negate.</param>
		/// <returns>The result of the <paramref name="value" /> parameter multiplied by negative one (-1).</returns>
		// Token: 0x06000030 RID: 48 RVA: 0x00002370 File Offset: 0x00000570
		[Token(Token = "0x6000030")]
		[Address(RVA = "0x101BD70", Offset = "0x101B170", VA = "0x1101BD70")]
		public static BigInteger operator -(BigInteger value)
		{
			return default(BigInteger);
		}

		/// <summary>Adds the values of two specified <see cref="T:System.Numerics.BigInteger" /> objects.</summary>
		/// <param name="left">The first value to add.</param>
		/// <param name="right">The second value to add.</param>
		/// <returns>The sum of <paramref name="left" /> and <paramref name="right" />.</returns>
		// Token: 0x06000031 RID: 49 RVA: 0x00002388 File Offset: 0x00000588
		[Token(Token = "0x6000031")]
		[Address(RVA = "0x101AE50", Offset = "0x101A250", VA = "0x1101AE50")]
		public static BigInteger operator +(BigInteger left, BigInteger right)
		{
			return default(BigInteger);
		}

		/// <summary>Multiplies two specified <see cref="T:System.Numerics.BigInteger" /> values.</summary>
		/// <param name="left">The first value to multiply.</param>
		/// <param name="right">The second value to multiply.</param>
		/// <returns>The product of <paramref name="left" /> and <paramref name="right" />.</returns>
		// Token: 0x06000032 RID: 50 RVA: 0x000023A0 File Offset: 0x000005A0
		[Token(Token = "0x6000032")]
		[Address(RVA = "0x101B9D0", Offset = "0x101ADD0", VA = "0x1101B9D0")]
		public static BigInteger operator *(BigInteger left, BigInteger right)
		{
			return default(BigInteger);
		}

		/// <summary>Returns a value that indicates whether a <see cref="T:System.Numerics.BigInteger" /> value is less than or equal to another <see cref="T:System.Numerics.BigInteger" /> value.</summary>
		/// <param name="left">The first value to compare.</param>
		/// <param name="right">The second value to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="left" /> is less than or equal to <paramref name="right" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000033 RID: 51 RVA: 0x000023B8 File Offset: 0x000005B8
		[Token(Token = "0x6000033")]
		[Address(RVA = "0x101B930", Offset = "0x101AD30", VA = "0x1101B930")]
		public static bool operator <=(BigInteger left, BigInteger right)
		{
			return default(bool);
		}

		/// <summary>Returns a value that indicates whether two <see cref="T:System.Numerics.BigInteger" /> objects have different values.</summary>
		/// <param name="left">The first value to compare.</param>
		/// <param name="right">The second value to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="left" /> and <paramref name="right" /> are not equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000034 RID: 52 RVA: 0x000023D0 File Offset: 0x000005D0
		[Token(Token = "0x6000034")]
		[Address(RVA = "0x101B910", Offset = "0x101AD10", VA = "0x1101B910")]
		public static bool operator !=(BigInteger left, BigInteger right)
		{
			return default(bool);
		}

		/// <summary>Returns a value that indicates whether a <see cref="T:System.Numerics.BigInteger" /> value is less than a 64-bit signed integer.</summary>
		/// <param name="left">The first value to compare.</param>
		/// <param name="right">The second value to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="left" /> is less than <paramref name="right" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000035 RID: 53 RVA: 0x000023E8 File Offset: 0x000005E8
		[Token(Token = "0x6000035")]
		[Address(RVA = "0x101B990", Offset = "0x101AD90", VA = "0x1101B990")]
		public static bool operator <(BigInteger left, long right)
		{
			return default(bool);
		}

		/// <summary>Returns a value that indicates whether a <see cref="T:System.Numerics.BigInteger" /> value is less than or equal to a 64-bit signed integer.</summary>
		/// <param name="left">The first value to compare.</param>
		/// <param name="right">The second value to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="left" /> is less than or equal to <paramref name="right" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000036 RID: 54 RVA: 0x00002400 File Offset: 0x00000600
		[Token(Token = "0x6000036")]
		[Address(RVA = "0x101B950", Offset = "0x101AD50", VA = "0x1101B950")]
		public static bool operator <=(BigInteger left, long right)
		{
			return default(bool);
		}

		/// <summary>Returns a value that indicates whether a <see cref="T:System.Numerics.BigInteger" /> value and a signed long integer value are equal.</summary>
		/// <param name="left">The first value to compare.</param>
		/// <param name="right">The second value to compare.</param>
		/// <returns>
		///   <see langword="true" /> if the <paramref name="left" /> and <paramref name="right" /> parameters have the same value; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000037 RID: 55 RVA: 0x00002418 File Offset: 0x00000618
		[Token(Token = "0x6000037")]
		[Address(RVA = "0x101AEF0", Offset = "0x101A2F0", VA = "0x1101AEF0")]
		public static bool operator ==(BigInteger left, long right)
		{
			return default(bool);
		}

		/// <summary>Returns a value that indicates whether a <see cref="T:System.Numerics.BigInteger" /> value and a 64-bit signed integer are not equal.</summary>
		/// <param name="left">The first value to compare.</param>
		/// <param name="right">The second value to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="left" /> and <paramref name="right" /> are not equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000038 RID: 56 RVA: 0x00002430 File Offset: 0x00000630
		[Token(Token = "0x6000038")]
		[Address(RVA = "0x101B8F0", Offset = "0x101ACF0", VA = "0x1101B8F0")]
		public static bool operator !=(BigInteger left, long right)
		{
			return default(bool);
		}

		/// <summary>Returns a value that indicates whether a 64-bit signed integer is less than a <see cref="T:System.Numerics.BigInteger" /> value.</summary>
		/// <param name="left">The first value to compare.</param>
		/// <param name="right">The second value to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="left" /> is less than <paramref name="right" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000039 RID: 57 RVA: 0x00002448 File Offset: 0x00000648
		[Token(Token = "0x6000039")]
		[Address(RVA = "0x101B9B0", Offset = "0x101ADB0", VA = "0x1101B9B0")]
		public static bool operator <(long left, BigInteger right)
		{
			return default(bool);
		}

		/// <summary>Returns a value that indicates whether a 64-bit signed integer is less than or equal to a <see cref="T:System.Numerics.BigInteger" /> value.</summary>
		/// <param name="left">The first value to compare.</param>
		/// <param name="right">The second value to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="left" /> is less than or equal to <paramref name="right" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600003A RID: 58 RVA: 0x00002460 File Offset: 0x00000660
		[Token(Token = "0x600003A")]
		[Address(RVA = "0x101B970", Offset = "0x101AD70", VA = "0x1101B970")]
		public static bool operator <=(long left, BigInteger right)
		{
			return default(bool);
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002478 File Offset: 0x00000678
		[Token(Token = "0x600003B")]
		[Address(RVA = "0x1019A10", Offset = "0x1018E10", VA = "0x11019A10")]
		internal static int GetDiffLength(uint[] rgu1, uint[] rgu2, int cu)
		{
			return 0;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600003C")]
		[Address(RVA = "0x101A2D0", Offset = "0x10196D0", VA = "0x1101A2D0")]
		static BigInteger()
		{
		}

		// Token: 0x04000001 RID: 1
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000001")]
		internal readonly int _sign;

		// Token: 0x04000002 RID: 2
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000002")]
		internal readonly uint[] _bits;

		// Token: 0x04000003 RID: 3
		[Token(Token = "0x4000003")]
		private static readonly BigInteger s_bnMinInt;

		// Token: 0x04000004 RID: 4
		[Token(Token = "0x4000004")]
		private static readonly BigInteger s_bnOneInt;

		// Token: 0x04000005 RID: 5
		[Token(Token = "0x4000005")]
		private static readonly BigInteger s_bnZeroInt;

		// Token: 0x04000006 RID: 6
		[Token(Token = "0x4000006")]
		private static readonly BigInteger s_bnMinusOneInt;

		// Token: 0x04000007 RID: 7
		[Token(Token = "0x4000007")]
		private static readonly byte[] s_success;

		// Token: 0x02000004 RID: 4
		[Token(Token = "0x2000004")]
		private enum GetBytesMode
		{
			// Token: 0x04000009 RID: 9
			[Token(Token = "0x4000009")]
			AllocateArray,
			// Token: 0x0400000A RID: 10
			[Token(Token = "0x400000A")]
			Count,
			// Token: 0x0400000B RID: 11
			[Token(Token = "0x400000B")]
			Span
		}
	}
}
