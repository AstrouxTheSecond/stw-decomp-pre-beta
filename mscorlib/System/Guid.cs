using System;
using System.Security.Cryptography;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents a globally unique identifier (GUID).</summary>
	// Token: 0x020000F6 RID: 246
	[Token(Token = "0x20000F6")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public struct Guid : IFormattable, IComparable, IComparable<Guid>, IEquatable<Guid>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Guid" /> structure by using the specified array of bytes.</summary>
		/// <param name="b">A 16-element byte array containing values with which to initialize the GUID.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="b" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="b" /> is not 16 bytes long.</exception>
		// Token: 0x060008C2 RID: 2242 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008C2")]
		[Address(RVA = "0x860B70", Offset = "0x85FF70", VA = "0x10860B70")]
		public Guid(byte[] b)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Guid" /> structure by using the specified unsigned integers and bytes.</summary>
		/// <param name="a">The first 4 bytes of the GUID.</param>
		/// <param name="b">The next 2 bytes of the GUID.</param>
		/// <param name="c">The next 2 bytes of the GUID.</param>
		/// <param name="d">The next byte of the GUID.</param>
		/// <param name="e">The next byte of the GUID.</param>
		/// <param name="f">The next byte of the GUID.</param>
		/// <param name="g">The next byte of the GUID.</param>
		/// <param name="h">The next byte of the GUID.</param>
		/// <param name="i">The next byte of the GUID.</param>
		/// <param name="j">The next byte of the GUID.</param>
		/// <param name="k">The next byte of the GUID.</param>
		// Token: 0x060008C3 RID: 2243 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008C3")]
		[Address(RVA = "0x860B20", Offset = "0x85FF20", VA = "0x10860B20")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public Guid(uint a, ushort b, ushort c, byte d, byte e, byte f, byte g, byte h, byte i, byte j, byte k)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Guid" /> structure by using the specified integers and bytes.</summary>
		/// <param name="a">The first 4 bytes of the GUID.</param>
		/// <param name="b">The next 2 bytes of the GUID.</param>
		/// <param name="c">The next 2 bytes of the GUID.</param>
		/// <param name="d">The next byte of the GUID.</param>
		/// <param name="e">The next byte of the GUID.</param>
		/// <param name="f">The next byte of the GUID.</param>
		/// <param name="g">The next byte of the GUID.</param>
		/// <param name="h">The next byte of the GUID.</param>
		/// <param name="i">The next byte of the GUID.</param>
		/// <param name="j">The next byte of the GUID.</param>
		/// <param name="k">The next byte of the GUID.</param>
		// Token: 0x060008C4 RID: 2244 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008C4")]
		[Address(RVA = "0x860B20", Offset = "0x85FF20", VA = "0x10860B20")]
		public Guid(int a, short b, short c, byte d, byte e, byte f, byte g, byte h, byte i, byte j, byte k)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Guid" /> structure by using the value represented by the specified string.</summary>
		/// <param name="g">A string that contains a GUID in one of the following formats ("d" represents a hexadecimal digit whose case is ignored):  
		///  32 contiguous digits:  
		///  dddddddddddddddddddddddddddddddd  
		///  -or-  
		///  Groups of 8, 4, 4, 4, and 12 digits with hyphens between the groups. The entire GUID can optionally be enclosed in matching braces or parentheses:  
		///  dddddddd-dddd-dddd-dddd-dddddddddddd  
		///  -or-  
		///  {dddddddd-dddd-dddd-dddd-dddddddddddd}  
		///  -or-  
		///  (dddddddd-dddd-dddd-dddd-dddddddddddd)  
		///  -or-  
		///  Groups of 8, 4, and 4 digits, and a subset of eight groups of 2 digits, with each group prefixed by "0x" or "0X", and separated by commas. The entire GUID, as well as the subset, is enclosed in matching braces:  
		///  {0xdddddddd, 0xdddd, 0xdddd,{0xdd,0xdd,0xdd,0xdd,0xdd,0xdd,0xdd,0xdd}}  
		///  All braces, commas, and "0x" prefixes are required. All embedded spaces are ignored. All leading zeros in a group are ignored.  
		///  The digits shown in a group are the maximum number of meaningful digits that can appear in that group. You can specify from 1 to the number of digits shown for a group. The specified digits are assumed to be the low-order digits of the group.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="g" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">The format of <paramref name="g" /> is invalid.</exception>
		/// <exception cref="T:System.OverflowException">The format of <paramref name="g" /> is invalid.</exception>
		// Token: 0x060008C5 RID: 2245 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008C5")]
		[Address(RVA = "0x860DA0", Offset = "0x8601A0", VA = "0x10860DA0")]
		public Guid(string g)
		{
		}

		/// <summary>Converts the string representation of a GUID to the equivalent <see cref="T:System.Guid" /> structure.</summary>
		/// <param name="input">The string to convert.</param>
		/// <returns>A structure that contains the value that was parsed.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="input" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="input" /> is not in a recognized format.</exception>
		// Token: 0x060008C6 RID: 2246 RVA: 0x000080D0 File Offset: 0x000062D0
		[Token(Token = "0x60008C6")]
		[Address(RVA = "0x85ED40", Offset = "0x85E140", VA = "0x1085ED40")]
		public static Guid Parse(string input)
		{
			return default(Guid);
		}

		/// <summary>Converts the string representation of a GUID to the equivalent <see cref="T:System.Guid" /> structure.</summary>
		/// <param name="input">The GUID to convert.</param>
		/// <param name="result">The structure that will contain the parsed value. If the method returns <see langword="true" />, <paramref name="result" /> contains a valid <see cref="T:System.Guid" />. If the method returns <see langword="false" />, <paramref name="result" /> equals <see cref="F:System.Guid.Empty" />.</param>
		/// <returns>
		///   <see langword="true" /> if the parse operation was successful; otherwise, <see langword="false" />.</returns>
		// Token: 0x060008C7 RID: 2247 RVA: 0x000080E8 File Offset: 0x000062E8
		[Token(Token = "0x60008C7")]
		[Address(RVA = "0x8609C0", Offset = "0x85FDC0", VA = "0x108609C0")]
		public static bool TryParse(string input, out Guid result)
		{
			return default(bool);
		}

		// Token: 0x060008C8 RID: 2248 RVA: 0x00008100 File Offset: 0x00006300
		[Token(Token = "0x60008C8")]
		[Address(RVA = "0x860770", Offset = "0x85FB70", VA = "0x10860770")]
		private static bool TryParseGuid(string g, Guid.GuidStyles flags, ref Guid.GuidResult result)
		{
			return default(bool);
		}

		// Token: 0x060008C9 RID: 2249 RVA: 0x00008118 File Offset: 0x00006318
		[Token(Token = "0x60008C9")]
		[Address(RVA = "0x85FE90", Offset = "0x85F290", VA = "0x1085FE90")]
		private static bool TryParseGuidWithHexPrefix(string guidString, ref Guid.GuidResult result)
		{
			return default(bool);
		}

		// Token: 0x060008CA RID: 2250 RVA: 0x00008130 File Offset: 0x00006330
		[Token(Token = "0x60008CA")]
		[Address(RVA = "0x860450", Offset = "0x85F850", VA = "0x10860450")]
		private static bool TryParseGuidWithNoStyle(string guidString, ref Guid.GuidResult result)
		{
			return default(bool);
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x00008148 File Offset: 0x00006348
		[Token(Token = "0x60008CB")]
		[Address(RVA = "0x85FB80", Offset = "0x85EF80", VA = "0x1085FB80")]
		private static bool TryParseGuidWithDashes(string guidString, ref Guid.GuidResult result)
		{
			return default(bool);
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x00008160 File Offset: 0x00006360
		[Token(Token = "0x60008CC")]
		[Address(RVA = "0x85F330", Offset = "0x85E730", VA = "0x1085F330")]
		private static bool StringToShort(string str, int requiredLength, int flags, out short result, ref Guid.GuidResult parseResult)
		{
			return default(bool);
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x00008178 File Offset: 0x00006378
		[Token(Token = "0x60008CD")]
		[Address(RVA = "0x85F2B0", Offset = "0x85E6B0", VA = "0x1085F2B0")]
		private unsafe static bool StringToShort(string str, int* parsePos, int requiredLength, int flags, out short result, ref Guid.GuidResult parseResult)
		{
			return default(bool);
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x00008190 File Offset: 0x00006390
		[Token(Token = "0x60008CE")]
		[Address(RVA = "0x85EE60", Offset = "0x85E260", VA = "0x1085EE60")]
		private static bool StringToInt(string str, int requiredLength, int flags, out int result, ref Guid.GuidResult parseResult)
		{
			return default(bool);
		}

		// Token: 0x060008CF RID: 2255 RVA: 0x000081A8 File Offset: 0x000063A8
		[Token(Token = "0x60008CF")]
		[Address(RVA = "0x85F080", Offset = "0x85E480", VA = "0x1085F080")]
		private static bool StringToInt(string str, ref int parsePos, int requiredLength, int flags, out int result, ref Guid.GuidResult parseResult)
		{
			return default(bool);
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x000081C0 File Offset: 0x000063C0
		[Token(Token = "0x60008D0")]
		[Address(RVA = "0x85EEC0", Offset = "0x85E2C0", VA = "0x1085EEC0")]
		private unsafe static bool StringToInt(string str, int* parsePos, int requiredLength, int flags, out int result, ref Guid.GuidResult parseResult)
		{
			return default(bool);
		}

		// Token: 0x060008D1 RID: 2257 RVA: 0x000081D8 File Offset: 0x000063D8
		[Token(Token = "0x60008D1")]
		[Address(RVA = "0x85F0D0", Offset = "0x85E4D0", VA = "0x1085F0D0")]
		private static bool StringToLong(string str, ref int parsePos, int flags, out long result, ref Guid.GuidResult parseResult)
		{
			return default(bool);
		}

		// Token: 0x060008D2 RID: 2258 RVA: 0x000081F0 File Offset: 0x000063F0
		[Token(Token = "0x60008D2")]
		[Address(RVA = "0x85F120", Offset = "0x85E520", VA = "0x1085F120")]
		private unsafe static bool StringToLong(string str, int* parsePos, int flags, out long result, ref Guid.GuidResult parseResult)
		{
			return default(bool);
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60008D3")]
		[Address(RVA = "0x85E5E0", Offset = "0x85D9E0", VA = "0x1085E5E0")]
		private static string EatAllWhitespace(string str)
		{
			return null;
		}

		// Token: 0x060008D4 RID: 2260 RVA: 0x00008208 File Offset: 0x00006408
		[Token(Token = "0x60008D4")]
		[Address(RVA = "0x85EA60", Offset = "0x85DE60", VA = "0x1085EA60")]
		private static bool IsHexPrefix(string str, int i)
		{
			return default(bool);
		}

		/// <summary>Returns a 16-element byte array that contains the value of this instance.</summary>
		/// <returns>A 16-element byte array.</returns>
		// Token: 0x060008D5 RID: 2261 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60008D5")]
		[Address(RVA = "0x85F3F0", Offset = "0x85E7F0", VA = "0x1085F3F0")]
		public byte[] ToByteArray()
		{
			return null;
		}

		/// <summary>Returns a string representation of the value of this instance in registry format.</summary>
		/// <returns>The value of this <see cref="T:System.Guid" />, formatted by using the "D" format specifier as follows:  
		///  xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx  
		///  where the value of the GUID is represented as a series of lowercase hexadecimal digits in groups of 8, 4, 4, 4, and 12 digits and separated by hyphens. An example of a return value is "382c74c3-721d-4f34-80e5-57657b6cbc27". To convert the hexadecimal digits from a through f to uppercase, call the <see cref="M:System.String.ToUpper" /> method on the returned string.</returns>
		// Token: 0x060008D6 RID: 2262 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60008D6")]
		[Address(RVA = "0x85F610", Offset = "0x85EA10", VA = "0x1085F610", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>The hash code for this instance.</returns>
		// Token: 0x060008D7 RID: 2263 RVA: 0x00008220 File Offset: 0x00006420
		[Token(Token = "0x60008D7")]
		[Address(RVA = "0x85E870", Offset = "0x85DC70", VA = "0x1085E870", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Returns a value that indicates whether this instance is equal to a specified object.</summary>
		/// <param name="o">The object to compare with this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="o" /> is a <see cref="T:System.Guid" /> that has the same value as this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x060008D8 RID: 2264 RVA: 0x00008238 File Offset: 0x00006438
		[Token(Token = "0x60008D8")]
		[Address(RVA = "0x85E6B0", Offset = "0x85DAB0", VA = "0x1085E6B0", Slot = "0")]
		public override bool Equals(object o)
		{
			return default(bool);
		}

		/// <summary>Returns a value indicating whether this instance and a specified <see cref="T:System.Guid" /> object represent the same value.</summary>
		/// <param name="g">An object to compare to this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="g" /> is equal to this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x060008D9 RID: 2265 RVA: 0x00008250 File Offset: 0x00006450
		[Token(Token = "0x60008D9")]
		[Address(RVA = "0x85E800", Offset = "0x85DC00", VA = "0x1085E800", Slot = "7")]
		public bool Equals(Guid g)
		{
			return default(bool);
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x00008268 File Offset: 0x00006468
		[Token(Token = "0x60008DA")]
		[Address(RVA = "0x85E8A0", Offset = "0x85DCA0", VA = "0x1085E8A0")]
		private int GetResult(uint me, uint them)
		{
			return 0;
		}

		/// <summary>Compares this instance to a specified object and returns an indication of their relative values.</summary>
		/// <param name="value">An object to compare, or <see langword="null" />.</param>
		/// <returns>A signed number indicating the relative values of this instance and <paramref name="value" />.  
		///   Return value  
		///
		///   Description  
		///
		///   A negative integer  
		///
		///   This instance is less than <paramref name="value" />.  
		///
		///   Zero  
		///
		///   This instance is equal to <paramref name="value" />.  
		///
		///   A positive integer  
		///
		///   This instance is greater than <paramref name="value" />, or <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="value" /> is not a <see cref="T:System.Guid" />.</exception>
		// Token: 0x060008DB RID: 2267 RVA: 0x00008280 File Offset: 0x00006480
		[Token(Token = "0x60008DB")]
		[Address(RVA = "0x85E330", Offset = "0x85D730", VA = "0x1085E330", Slot = "5")]
		public int CompareTo(object value)
		{
			return 0;
		}

		/// <summary>Compares this instance to a specified <see cref="T:System.Guid" /> object and returns an indication of their relative values.</summary>
		/// <param name="value">An object to compare to this instance.</param>
		/// <returns>A signed number indicating the relative values of this instance and <paramref name="value" />.  
		///   Return value  
		///
		///   Description  
		///
		///   A negative integer  
		///
		///   This instance is less than <paramref name="value" />.  
		///
		///   Zero  
		///
		///   This instance is equal to <paramref name="value" />.  
		///
		///   A positive integer  
		///
		///   This instance is greater than <paramref name="value" />.</returns>
		// Token: 0x060008DC RID: 2268 RVA: 0x00008298 File Offset: 0x00006498
		[Token(Token = "0x60008DC")]
		[Address(RVA = "0x85E540", Offset = "0x85D940", VA = "0x1085E540", Slot = "6")]
		public int CompareTo(Guid value)
		{
			return 0;
		}

		/// <summary>Indicates whether the values of two specified <see cref="T:System.Guid" /> objects are equal.</summary>
		/// <param name="a">The first object to compare.</param>
		/// <param name="b">The second object to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="a" /> and <paramref name="b" /> are equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x060008DD RID: 2269 RVA: 0x000082B0 File Offset: 0x000064B0
		[Token(Token = "0x60008DD")]
		[Address(RVA = "0x860ED0", Offset = "0x8602D0", VA = "0x10860ED0")]
		public static bool operator ==(Guid a, Guid b)
		{
			return default(bool);
		}

		/// <summary>Indicates whether the values of two specified <see cref="T:System.Guid" /> objects are not equal.</summary>
		/// <param name="a">The first object to compare.</param>
		/// <param name="b">The second object to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="a" /> and <paramref name="b" /> are not equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x060008DE RID: 2270 RVA: 0x000082C8 File Offset: 0x000064C8
		[Token(Token = "0x60008DE")]
		[Address(RVA = "0x860F60", Offset = "0x860360", VA = "0x10860F60")]
		public static bool operator !=(Guid a, Guid b)
		{
			return default(bool);
		}

		/// <summary>Returns a string representation of the value of this <see cref="T:System.Guid" /> instance, according to the provided format specifier.</summary>
		/// <param name="format">A single format specifier that indicates how to format the value of this <see cref="T:System.Guid" />. The <paramref name="format" /> parameter can be "N", "D", "B", "P", or "X". If <paramref name="format" /> is <see langword="null" /> or an empty string (""), "D" is used.</param>
		/// <returns>The value of this <see cref="T:System.Guid" />, represented as a series of lowercase hexadecimal digits in the specified format.</returns>
		/// <exception cref="T:System.FormatException">The value of <paramref name="format" /> is not <see langword="null" />, an empty string (""), "N", "D", "B", "P", or "X".</exception>
		// Token: 0x060008DF RID: 2271 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60008DF")]
		[Address(RVA = "0x85FB60", Offset = "0x85EF60", VA = "0x1085FB60")]
		public string ToString(string format)
		{
			return null;
		}

		// Token: 0x060008E0 RID: 2272 RVA: 0x000082E0 File Offset: 0x000064E0
		[Token(Token = "0x60008E0")]
		[Address(RVA = "0x85E8C0", Offset = "0x85DCC0", VA = "0x1085E8C0")]
		private static char HexToChar(int a)
		{
			return '\0';
		}

		// Token: 0x060008E1 RID: 2273 RVA: 0x000082F8 File Offset: 0x000064F8
		[Token(Token = "0x60008E1")]
		[Address(RVA = "0x85E8E0", Offset = "0x85DCE0", VA = "0x1085E8E0")]
		private unsafe static int HexsToChars(char* guidChars, int offset, int a, int b)
		{
			return 0;
		}

		// Token: 0x060008E2 RID: 2274 RVA: 0x00008310 File Offset: 0x00006510
		[Token(Token = "0x60008E2")]
		[Address(RVA = "0x85E940", Offset = "0x85DD40", VA = "0x1085E940")]
		private unsafe static int HexsToChars(char* guidChars, int offset, int a, int b, bool hex)
		{
			return 0;
		}

		/// <summary>Returns a string representation of the value of this instance of the <see cref="T:System.Guid" /> class, according to the provided format specifier and culture-specific format information.</summary>
		/// <param name="format">A single format specifier that indicates how to format the value of this <see cref="T:System.Guid" />. The <paramref name="format" /> parameter can be "N", "D", "B", "P", or "X". If <paramref name="format" /> is <see langword="null" /> or an empty string (""), "D" is used.</param>
		/// <param name="provider">(Reserved) An object that supplies culture-specific formatting information.</param>
		/// <returns>The value of this <see cref="T:System.Guid" />, represented as a series of lowercase hexadecimal digits in the specified format.</returns>
		/// <exception cref="T:System.FormatException">The value of <paramref name="format" /> is not <see langword="null" />, an empty string (""), "N", "D", "B", "P", or "X".</exception>
		// Token: 0x060008E3 RID: 2275 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60008E3")]
		[Address(RVA = "0x85F650", Offset = "0x85EA50", VA = "0x1085F650", Slot = "4")]
		public string ToString(string format, IFormatProvider provider)
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Guid" /> structure.</summary>
		/// <returns>A new GUID object.</returns>
		// Token: 0x060008E4 RID: 2276 RVA: 0x00008328 File Offset: 0x00006528
		[Token(Token = "0x60008E4")]
		[Address(RVA = "0x85EB30", Offset = "0x85DF30", VA = "0x1085EB30")]
		public static Guid NewGuid()
		{
			return default(Guid);
		}

		// Token: 0x060008E5 RID: 2277 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60008E5")]
		[Address(RVA = "0x860AC0", Offset = "0x85FEC0", VA = "0x10860AC0")]
		static Guid()
		{
		}

		/// <summary>A read-only instance of the <see cref="T:System.Guid" /> structure whose value is all zeros.</summary>
		// Token: 0x04000411 RID: 1041
		[Token(Token = "0x4000411")]
		public static readonly Guid Empty;

		// Token: 0x04000412 RID: 1042
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000412")]
		private int _a;

		// Token: 0x04000413 RID: 1043
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000413")]
		private short _b;

		// Token: 0x04000414 RID: 1044
		[FieldOffset(Offset = "0x6")]
		[Token(Token = "0x4000414")]
		private short _c;

		// Token: 0x04000415 RID: 1045
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000415")]
		private byte _d;

		// Token: 0x04000416 RID: 1046
		[FieldOffset(Offset = "0x9")]
		[Token(Token = "0x4000416")]
		private byte _e;

		// Token: 0x04000417 RID: 1047
		[FieldOffset(Offset = "0xA")]
		[Token(Token = "0x4000417")]
		private byte _f;

		// Token: 0x04000418 RID: 1048
		[FieldOffset(Offset = "0xB")]
		[Token(Token = "0x4000418")]
		private byte _g;

		// Token: 0x04000419 RID: 1049
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000419")]
		private byte _h;

		// Token: 0x0400041A RID: 1050
		[FieldOffset(Offset = "0xD")]
		[Token(Token = "0x400041A")]
		private byte _i;

		// Token: 0x0400041B RID: 1051
		[FieldOffset(Offset = "0xE")]
		[Token(Token = "0x400041B")]
		private byte _j;

		// Token: 0x0400041C RID: 1052
		[FieldOffset(Offset = "0xF")]
		[Token(Token = "0x400041C")]
		private byte _k;

		// Token: 0x0400041D RID: 1053
		[Token(Token = "0x400041D")]
		private static object _rngAccess;

		// Token: 0x0400041E RID: 1054
		[Token(Token = "0x400041E")]
		private static RandomNumberGenerator _rng;

		// Token: 0x0400041F RID: 1055
		[Token(Token = "0x400041F")]
		private static RandomNumberGenerator _fastRng;

		// Token: 0x020000F7 RID: 247
		[Token(Token = "0x20000F7")]
		[Flags]
		private enum GuidStyles
		{
			// Token: 0x04000421 RID: 1057
			[Token(Token = "0x4000421")]
			None = 0,
			// Token: 0x04000422 RID: 1058
			[Token(Token = "0x4000422")]
			AllowParenthesis = 1,
			// Token: 0x04000423 RID: 1059
			[Token(Token = "0x4000423")]
			AllowBraces = 2,
			// Token: 0x04000424 RID: 1060
			[Token(Token = "0x4000424")]
			AllowDashes = 4,
			// Token: 0x04000425 RID: 1061
			[Token(Token = "0x4000425")]
			AllowHexPrefix = 8,
			// Token: 0x04000426 RID: 1062
			[Token(Token = "0x4000426")]
			RequireParenthesis = 16,
			// Token: 0x04000427 RID: 1063
			[Token(Token = "0x4000427")]
			RequireBraces = 32,
			// Token: 0x04000428 RID: 1064
			[Token(Token = "0x4000428")]
			RequireDashes = 64,
			// Token: 0x04000429 RID: 1065
			[Token(Token = "0x4000429")]
			RequireHexPrefix = 128,
			// Token: 0x0400042A RID: 1066
			[Token(Token = "0x400042A")]
			HexFormat = 160,
			// Token: 0x0400042B RID: 1067
			[Token(Token = "0x400042B")]
			NumberFormat = 0,
			// Token: 0x0400042C RID: 1068
			[Token(Token = "0x400042C")]
			DigitFormat = 64,
			// Token: 0x0400042D RID: 1069
			[Token(Token = "0x400042D")]
			BraceFormat = 96,
			// Token: 0x0400042E RID: 1070
			[Token(Token = "0x400042E")]
			ParenthesisFormat = 80,
			// Token: 0x0400042F RID: 1071
			[Token(Token = "0x400042F")]
			Any = 15
		}

		// Token: 0x020000F8 RID: 248
		[Token(Token = "0x20000F8")]
		private enum GuidParseThrowStyle
		{
			// Token: 0x04000431 RID: 1073
			[Token(Token = "0x4000431")]
			None,
			// Token: 0x04000432 RID: 1074
			[Token(Token = "0x4000432")]
			All,
			// Token: 0x04000433 RID: 1075
			[Token(Token = "0x4000433")]
			AllButOverflow
		}

		// Token: 0x020000F9 RID: 249
		[Token(Token = "0x20000F9")]
		private enum ParseFailureKind
		{
			// Token: 0x04000435 RID: 1077
			[Token(Token = "0x4000435")]
			None,
			// Token: 0x04000436 RID: 1078
			[Token(Token = "0x4000436")]
			ArgumentNull,
			// Token: 0x04000437 RID: 1079
			[Token(Token = "0x4000437")]
			Format,
			// Token: 0x04000438 RID: 1080
			[Token(Token = "0x4000438")]
			FormatWithParameter,
			// Token: 0x04000439 RID: 1081
			[Token(Token = "0x4000439")]
			NativeException,
			// Token: 0x0400043A RID: 1082
			[Token(Token = "0x400043A")]
			FormatWithInnerException
		}

		// Token: 0x020000FA RID: 250
		[Token(Token = "0x20000FA")]
		private struct GuidResult
		{
			// Token: 0x060008E6 RID: 2278 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60008E6")]
			[Address(RVA = "0x85E160", Offset = "0x85D560", VA = "0x1085E160")]
			internal void Init(Guid.GuidParseThrowStyle canThrow)
			{
			}

			// Token: 0x060008E7 RID: 2279 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60008E7")]
			[Address(RVA = "0x85E310", Offset = "0x85D710", VA = "0x1085E310")]
			internal void SetFailure(Exception nativeException)
			{
			}

			// Token: 0x060008E8 RID: 2280 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60008E8")]
			[Address(RVA = "0x85E230", Offset = "0x85D630", VA = "0x1085E230")]
			internal void SetFailure(Guid.ParseFailureKind failure, string failureMessageID)
			{
			}

			// Token: 0x060008E9 RID: 2281 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60008E9")]
			[Address(RVA = "0x85E1C0", Offset = "0x85D5C0", VA = "0x1085E1C0")]
			internal void SetFailure(Guid.ParseFailureKind failure, string failureMessageID, object failureMessageFormatArgument)
			{
			}

			// Token: 0x060008EA RID: 2282 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60008EA")]
			[Address(RVA = "0x85E2A0", Offset = "0x85D6A0", VA = "0x1085E2A0")]
			internal void SetFailure(Guid.ParseFailureKind failure, string failureMessageID, object failureMessageFormatArgument, string failureArgumentName, Exception innerException)
			{
			}

			// Token: 0x060008EB RID: 2283 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x60008EB")]
			[Address(RVA = "0x85DFE0", Offset = "0x85D3E0", VA = "0x1085DFE0")]
			internal Exception GetGuidParseException()
			{
				return null;
			}

			// Token: 0x0400043B RID: 1083
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400043B")]
			internal Guid parsedGuid;

			// Token: 0x0400043C RID: 1084
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400043C")]
			internal Guid.GuidParseThrowStyle throwStyle;

			// Token: 0x0400043D RID: 1085
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x400043D")]
			internal Guid.ParseFailureKind m_failure;

			// Token: 0x0400043E RID: 1086
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x400043E")]
			internal string m_failureMessageID;

			// Token: 0x0400043F RID: 1087
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x400043F")]
			internal object m_failureMessageFormatArgument;

			// Token: 0x04000440 RID: 1088
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000440")]
			internal string m_failureArgumentName;

			// Token: 0x04000441 RID: 1089
			[FieldOffset(Offset = "0x24")]
			[Token(Token = "0x4000441")]
			internal Exception m_innerException;
		}
	}
}
