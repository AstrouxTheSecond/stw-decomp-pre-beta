using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents a character as a UTF-16 code unit.</summary>
	// Token: 0x020000BC RID: 188
	[Token(Token = "0x20000BC")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public struct Char : IComparable, IConvertible, IComparable<char>, IEquatable<char>
	{
		// Token: 0x0600054D RID: 1357 RVA: 0x00004680 File Offset: 0x00002880
		[Token(Token = "0x600054D")]
		[Address(RVA = "0x998D30", Offset = "0x998130", VA = "0x10998D30")]
		private static bool IsLatin1(char ch)
		{
			return default(bool);
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x00004698 File Offset: 0x00002898
		[Token(Token = "0x600054E")]
		[Address(RVA = "0x998AC0", Offset = "0x997EC0", VA = "0x10998AC0")]
		private static bool IsAscii(char ch)
		{
			return default(bool);
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x000046B0 File Offset: 0x000028B0
		[Token(Token = "0x600054F")]
		[Address(RVA = "0x998870", Offset = "0x997C70", VA = "0x10998870")]
		private static UnicodeCategory GetLatin1UnicodeCategory(char ch)
		{
			return UnicodeCategory.UppercaseLetter;
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06000550 RID: 1360 RVA: 0x000046C8 File Offset: 0x000028C8
		[Token(Token = "0x6000550")]
		[Address(RVA = "0x998850", Offset = "0x997C50", VA = "0x10998850", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Returns a value that indicates whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An object to compare with this instance or <see langword="null" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> is an instance of <see cref="T:System.Char" /> and equals the value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000551 RID: 1361 RVA: 0x000046E0 File Offset: 0x000028E0
		[Token(Token = "0x6000551")]
		[Address(RVA = "0x9987E0", Offset = "0x997BE0", VA = "0x109987E0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns a value that indicates whether this instance is equal to the specified <see cref="T:System.Char" /> object.</summary>
		/// <param name="obj">An object to compare to this instance.</param>
		/// <returns>
		///   <see langword="true" /> if the <paramref name="obj" /> parameter equals the value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000552 RID: 1362 RVA: 0x000046F8 File Offset: 0x000028F8
		[Token(Token = "0x6000552")]
		[Address(RVA = "0x82DD60", Offset = "0x82D160", VA = "0x1082DD60", Slot = "23")]
		public bool Equals(char obj)
		{
			return default(bool);
		}

		/// <summary>Compares this instance to a specified object and indicates whether this instance precedes, follows, or appears in the same position in the sort order as the specified <see cref="T:System.Object" />.</summary>
		/// <param name="value">An object to compare this instance to, or <see langword="null" />.</param>
		/// <returns>A signed number indicating the position of this instance in the sort order in relation to the <paramref name="value" /> parameter.  
		///   Return Value  
		///
		///   Description  
		///
		///   Less than zero  
		///
		///   This instance precedes <paramref name="value" />.  
		///
		///   Zero  
		///
		///   This instance has the same position in the sort order as <paramref name="value" />.  
		///
		///   Greater than zero  
		///
		///   This instance follows <paramref name="value" />.  
		///
		///  -or-  
		///
		///  <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="value" /> is not a <see cref="T:System.Char" /> object.</exception>
		// Token: 0x06000553 RID: 1363 RVA: 0x00004710 File Offset: 0x00002910
		[Token(Token = "0x6000553")]
		[Address(RVA = "0x998620", Offset = "0x997A20", VA = "0x10998620", Slot = "4")]
		public int CompareTo(object value)
		{
			return 0;
		}

		/// <summary>Compares this instance to a specified <see cref="T:System.Char" /> object and indicates whether this instance precedes, follows, or appears in the same position in the sort order as the specified <see cref="T:System.Char" /> object.</summary>
		/// <param name="value">A <see cref="T:System.Char" /> object to compare.</param>
		/// <returns>A signed number indicating the position of this instance in the sort order in relation to the <paramref name="value" /> parameter.  
		///   Return Value  
		///
		///   Description  
		///
		///   Less than zero  
		///
		///   This instance precedes <paramref name="value" />.  
		///
		///   Zero  
		///
		///   This instance has the same position in the sort order as <paramref name="value" />.  
		///
		///   Greater than zero  
		///
		///   This instance follows <paramref name="value" />.</returns>
		// Token: 0x06000554 RID: 1364 RVA: 0x00004728 File Offset: 0x00002928
		[Token(Token = "0x6000554")]
		[Address(RVA = "0x998600", Offset = "0x997A00", VA = "0x10998600", Slot = "22")]
		public int CompareTo(char value)
		{
			return 0;
		}

		/// <summary>Converts the value of this instance to its equivalent string representation.</summary>
		/// <returns>The string representation of the value of this instance.</returns>
		// Token: 0x06000555 RID: 1365 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000555")]
		[Address(RVA = "0x99A4E0", Offset = "0x9998E0", VA = "0x1099A4E0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Converts the value of this instance to its equivalent string representation using the specified culture-specific format information.</summary>
		/// <param name="provider">(Reserved) An object that supplies culture-specific formatting information.</param>
		/// <returns>The string representation of the value of this instance as specified by <paramref name="provider" />.</returns>
		// Token: 0x06000556 RID: 1366 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000556")]
		[Address(RVA = "0x99A540", Offset = "0x999940", VA = "0x1099A540", Slot = "20")]
		public string ToString(IFormatProvider provider)
		{
			return null;
		}

		/// <summary>Converts the specified Unicode character to its equivalent string representation.</summary>
		/// <param name="c">The Unicode character to convert.</param>
		/// <returns>The string representation of the value of <paramref name="c" />.</returns>
		// Token: 0x06000557 RID: 1367 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000557")]
		[Address(RVA = "0x99A4C0", Offset = "0x9998C0", VA = "0x1099A4C0")]
		public static string ToString(char c)
		{
			return null;
		}

		/// <summary>Converts the value of the specified string to its equivalent Unicode character.</summary>
		/// <param name="s">A string that contains a single character, or <see langword="null" />.</param>
		/// <returns>A Unicode character equivalent to the sole character in <paramref name="s" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">The length of <paramref name="s" /> is not 1.</exception>
		// Token: 0x06000558 RID: 1368 RVA: 0x00004740 File Offset: 0x00002940
		[Token(Token = "0x6000558")]
		[Address(RVA = "0x999AB0", Offset = "0x998EB0", VA = "0x10999AB0")]
		public static char Parse(string s)
		{
			return '\0';
		}

		/// <summary>Converts the value of the specified string to its equivalent Unicode character. A return code indicates whether the conversion succeeded or failed.</summary>
		/// <param name="s">A string that contains a single character, or <see langword="null" />.</param>
		/// <param name="result">When this method returns, contains a Unicode character equivalent to the sole character in <paramref name="s" />, if the conversion succeeded, or an undefined value if the conversion failed. The conversion fails if the <paramref name="s" /> parameter is <see langword="null" /> or the length of <paramref name="s" /> is not 1. This parameter is passed uninitialized.</param>
		/// <returns>
		///   <see langword="true" /> if the <paramref name="s" /> parameter was converted successfully; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000559 RID: 1369 RVA: 0x00004758 File Offset: 0x00002958
		[Token(Token = "0x6000559")]
		[Address(RVA = "0x99A810", Offset = "0x999C10", VA = "0x1099A810")]
		public static bool TryParse(string s, out char result)
		{
			return default(bool);
		}

		/// <summary>Indicates whether the specified Unicode character is categorized as a decimal digit.</summary>
		/// <param name="c">The Unicode character to evaluate.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="c" /> is a decimal digit; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600055A RID: 1370 RVA: 0x00004770 File Offset: 0x00002970
		[Token(Token = "0x600055A")]
		[Address(RVA = "0x998B80", Offset = "0x997F80", VA = "0x10998B80")]
		public static bool IsDigit(char c)
		{
			return default(bool);
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x00004788 File Offset: 0x00002988
		[Token(Token = "0x600055B")]
		[Address(RVA = "0x998590", Offset = "0x997990", VA = "0x10998590")]
		internal static bool CheckLetter(UnicodeCategory uc)
		{
			return default(bool);
		}

		/// <summary>Indicates whether the specified Unicode character is categorized as a Unicode letter.</summary>
		/// <param name="c">The Unicode character to evaluate.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="c" /> is a letter; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600055C RID: 1372 RVA: 0x000047A0 File Offset: 0x000029A0
		[Token(Token = "0x600055C")]
		[Address(RVA = "0x998F90", Offset = "0x998390", VA = "0x10998F90")]
		public static bool IsLetter(char c)
		{
			return default(bool);
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x000047B8 File Offset: 0x000029B8
		[Token(Token = "0x600055D")]
		[Address(RVA = "0x999870", Offset = "0x998C70", VA = "0x10999870")]
		private static bool IsWhiteSpaceLatin1(char c)
		{
			return default(bool);
		}

		/// <summary>Indicates whether the specified Unicode character is categorized as white space.</summary>
		/// <param name="c">The Unicode character to evaluate.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="c" /> is white space; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600055E RID: 1374 RVA: 0x000047D0 File Offset: 0x000029D0
		[Token(Token = "0x600055E")]
		[Address(RVA = "0x9998B0", Offset = "0x998CB0", VA = "0x109998B0")]
		public static bool IsWhiteSpace(char c)
		{
			return default(bool);
		}

		/// <summary>Indicates whether the specified Unicode character is categorized as an uppercase letter.</summary>
		/// <param name="c">The Unicode character to evaluate.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="c" /> is an uppercase letter; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600055F RID: 1375 RVA: 0x000047E8 File Offset: 0x000029E8
		[Token(Token = "0x600055F")]
		[Address(RVA = "0x999780", Offset = "0x998B80", VA = "0x10999780")]
		public static bool IsUpper(char c)
		{
			return default(bool);
		}

		/// <summary>Indicates whether the specified Unicode character is categorized as a lowercase letter.</summary>
		/// <param name="c">The Unicode character to evaluate.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="c" /> is a lowercase letter; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000560 RID: 1376 RVA: 0x00004800 File Offset: 0x00002A00
		[Token(Token = "0x6000560")]
		[Address(RVA = "0x9990D0", Offset = "0x9984D0", VA = "0x109990D0")]
		public static bool IsLower(char c)
		{
			return default(bool);
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x00004818 File Offset: 0x00002A18
		[Token(Token = "0x6000561")]
		[Address(RVA = "0x9985C0", Offset = "0x9979C0", VA = "0x109985C0")]
		internal static bool CheckPunctuation(UnicodeCategory uc)
		{
			return default(bool);
		}

		/// <summary>Indicates whether the specified Unicode character is categorized as a punctuation mark.</summary>
		/// <param name="c">The Unicode character to evaluate.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="c" /> is a punctuation mark; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000562 RID: 1378 RVA: 0x00004830 File Offset: 0x00002A30
		[Token(Token = "0x6000562")]
		[Address(RVA = "0x999460", Offset = "0x998860", VA = "0x10999460")]
		public static bool IsPunctuation(char c)
		{
			return default(bool);
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x00004848 File Offset: 0x00002A48
		[Token(Token = "0x6000563")]
		[Address(RVA = "0x998570", Offset = "0x997970", VA = "0x10998570")]
		internal static bool CheckLetterOrDigit(UnicodeCategory uc)
		{
			return default(bool);
		}

		/// <summary>Indicates whether the specified Unicode character is categorized as a letter or a decimal digit.</summary>
		/// <param name="c">The Unicode character to evaluate.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="c" /> is a letter or a decimal digit; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000564 RID: 1380 RVA: 0x00004860 File Offset: 0x00002A60
		[Token(Token = "0x6000564")]
		[Address(RVA = "0x998EB0", Offset = "0x9982B0", VA = "0x10998EB0")]
		public static bool IsLetterOrDigit(char c)
		{
			return default(bool);
		}

		/// <summary>Converts the value of a specified Unicode character to its uppercase equivalent using specified culture-specific formatting information.</summary>
		/// <param name="c">The Unicode character to convert.</param>
		/// <param name="culture">An object that supplies culture-specific casing rules.</param>
		/// <returns>The uppercase equivalent of <paramref name="c" />, modified according to <paramref name="culture" />, or the unchanged value of <paramref name="c" /> if <paramref name="c" /> is already uppercase, has no uppercase equivalent, or is not alphabetic.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="culture" /> is <see langword="null" />.</exception>
		// Token: 0x06000565 RID: 1381 RVA: 0x00004878 File Offset: 0x00002A78
		[Token(Token = "0x6000565")]
		[Address(RVA = "0x99A780", Offset = "0x999B80", VA = "0x1099A780")]
		public static char ToUpper(char c, CultureInfo culture)
		{
			return '\0';
		}

		/// <summary>Converts the value of a Unicode character to its uppercase equivalent.</summary>
		/// <param name="c">The Unicode character to convert.</param>
		/// <returns>The uppercase equivalent of <paramref name="c" />, or the unchanged value of <paramref name="c" /> if <paramref name="c" /> is already uppercase, has no uppercase equivalent, or is not alphabetic.</returns>
		// Token: 0x06000566 RID: 1382 RVA: 0x00004890 File Offset: 0x00002A90
		[Token(Token = "0x6000566")]
		[Address(RVA = "0x99A690", Offset = "0x999A90", VA = "0x1099A690")]
		public static char ToUpper(char c)
		{
			return '\0';
		}

		/// <summary>Converts the value of a Unicode character to its uppercase equivalent using the casing rules of the invariant culture.</summary>
		/// <param name="c">The Unicode character to convert.</param>
		/// <returns>The uppercase equivalent of the <paramref name="c" /> parameter, or the unchanged value of <paramref name="c" />, if <paramref name="c" /> is already uppercase or not alphabetic.</returns>
		// Token: 0x06000567 RID: 1383 RVA: 0x000048A8 File Offset: 0x00002AA8
		[Token(Token = "0x6000567")]
		[Address(RVA = "0x99A5A0", Offset = "0x9999A0", VA = "0x1099A5A0")]
		public static char ToUpperInvariant(char c)
		{
			return '\0';
		}

		/// <summary>Converts the value of a specified Unicode character to its lowercase equivalent using specified culture-specific formatting information.</summary>
		/// <param name="c">The Unicode character to convert.</param>
		/// <param name="culture">An object that supplies culture-specific casing rules.</param>
		/// <returns>The lowercase equivalent of <paramref name="c" />, modified according to <paramref name="culture" />, or the unchanged value of <paramref name="c" />, if <paramref name="c" /> is already lowercase or not alphabetic.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="culture" /> is <see langword="null" />.</exception>
		// Token: 0x06000568 RID: 1384 RVA: 0x000048C0 File Offset: 0x00002AC0
		[Token(Token = "0x6000568")]
		[Address(RVA = "0x99A340", Offset = "0x999740", VA = "0x1099A340")]
		public static char ToLower(char c, CultureInfo culture)
		{
			return '\0';
		}

		/// <summary>Converts the value of a Unicode character to its lowercase equivalent.</summary>
		/// <param name="c">The Unicode character to convert.</param>
		/// <returns>The lowercase equivalent of <paramref name="c" />, or the unchanged value of <paramref name="c" />, if <paramref name="c" /> is already lowercase or not alphabetic.</returns>
		// Token: 0x06000569 RID: 1385 RVA: 0x000048D8 File Offset: 0x00002AD8
		[Token(Token = "0x6000569")]
		[Address(RVA = "0x99A3D0", Offset = "0x9997D0", VA = "0x1099A3D0")]
		public static char ToLower(char c)
		{
			return '\0';
		}

		/// <summary>Converts the value of a Unicode character to its lowercase equivalent using the casing rules of the invariant culture.</summary>
		/// <param name="c">The Unicode character to convert.</param>
		/// <returns>The lowercase equivalent of the <paramref name="c" /> parameter, or the unchanged value of <paramref name="c" />, if <paramref name="c" /> is already lowercase or not alphabetic.</returns>
		// Token: 0x0600056A RID: 1386 RVA: 0x000048F0 File Offset: 0x00002AF0
		[Token(Token = "0x600056A")]
		[Address(RVA = "0x99A250", Offset = "0x999650", VA = "0x1099A250")]
		public static char ToLowerInvariant(char c)
		{
			return '\0';
		}

		/// <summary>Returns the <see cref="T:System.TypeCode" /> for value type <see cref="T:System.Char" />.</summary>
		/// <returns>The enumerated constant, <see cref="F:System.TypeCode.Char" />.</returns>
		// Token: 0x0600056B RID: 1387 RVA: 0x00004908 File Offset: 0x00002B08
		[Token(Token = "0x600056B")]
		[Address(RVA = "0x384DC0", Offset = "0x3841C0", VA = "0x10384DC0", Slot = "5")]
		public TypeCode GetTypeCode()
		{
			return TypeCode.Empty;
		}

		/// <summary>Note This conversion is not supported. Attempting to do so throws an <see cref="T:System.InvalidCastException" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>This conversion is not supported. No value is returned.</returns>
		/// <exception cref="T:System.InvalidCastException">This conversion is not supported.</exception>
		// Token: 0x0600056C RID: 1388 RVA: 0x00004920 File Offset: 0x00002B20
		[Token(Token = "0x600056C")]
		[Address(RVA = "0x999B50", Offset = "0x998F50", VA = "0x10999B50", Slot = "6")]
		bool IConvertible.ToBoolean(IFormatProvider provider)
		{
			return default(bool);
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToChar(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The value of the current <see cref="T:System.Char" /> object unchanged.</returns>
		// Token: 0x0600056D RID: 1389 RVA: 0x00004938 File Offset: 0x00002B38
		[Token(Token = "0x600056D")]
		[Address(RVA = "0x724330", Offset = "0x723730", VA = "0x10724330", Slot = "7")]
		char IConvertible.ToChar(IFormatProvider provider)
		{
			return '\0';
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToSByte(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The converted value of the current <see cref="T:System.Char" /> object.</returns>
		// Token: 0x0600056E RID: 1390 RVA: 0x00004950 File Offset: 0x00002B50
		[Token(Token = "0x600056E")]
		[Address(RVA = "0x999F90", Offset = "0x999390", VA = "0x10999F90", Slot = "8")]
		sbyte IConvertible.ToSByte(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToByte(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The converted value of the current <see cref="T:System.Char" /> object.</returns>
		// Token: 0x0600056F RID: 1391 RVA: 0x00004968 File Offset: 0x00002B68
		[Token(Token = "0x600056F")]
		[Address(RVA = "0x999C00", Offset = "0x999000", VA = "0x10999C00", Slot = "9")]
		byte IConvertible.ToByte(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt16(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The converted value of the current <see cref="T:System.Char" /> object.</returns>
		// Token: 0x06000570 RID: 1392 RVA: 0x00004980 File Offset: 0x00002B80
		[Token(Token = "0x6000570")]
		[Address(RVA = "0x999E70", Offset = "0x999270", VA = "0x10999E70", Slot = "10")]
		short IConvertible.ToInt16(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt16(System.IFormatProvider)" />.</summary>
		/// <param name="provider">An <see cref="T:System.IFormatProvider" /> object. (Specify <see langword="null" /> because the <paramref name="provider" /> parameter is ignored.)</param>
		/// <returns>The converted value of the current <see cref="T:System.Char" /> object.</returns>
		// Token: 0x06000571 RID: 1393 RVA: 0x00004998 File Offset: 0x00002B98
		[Token(Token = "0x6000571")]
		[Address(RVA = "0x99A130", Offset = "0x999530", VA = "0x1099A130", Slot = "11")]
		ushort IConvertible.ToUInt16(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt32(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The converted value of the current <see cref="T:System.Char" /> object.</returns>
		// Token: 0x06000572 RID: 1394 RVA: 0x000049B0 File Offset: 0x00002BB0
		[Token(Token = "0x6000572")]
		[Address(RVA = "0x999ED0", Offset = "0x9992D0", VA = "0x10999ED0", Slot = "12")]
		int IConvertible.ToInt32(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt32(System.IFormatProvider)" />.</summary>
		/// <param name="provider">An <see cref="T:System.IFormatProvider" /> object. (Specify <see langword="null" /> because the <paramref name="provider" /> parameter is ignored.)</param>
		/// <returns>The converted value of the current <see cref="T:System.Char" /> object.</returns>
		// Token: 0x06000573 RID: 1395 RVA: 0x000049C8 File Offset: 0x00002BC8
		[Token(Token = "0x6000573")]
		[Address(RVA = "0x99A190", Offset = "0x999590", VA = "0x1099A190", Slot = "13")]
		uint IConvertible.ToUInt32(IFormatProvider provider)
		{
			return 0U;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt64(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>The converted value of the current <see cref="T:System.Char" /> object.</returns>
		// Token: 0x06000574 RID: 1396 RVA: 0x000049E0 File Offset: 0x00002BE0
		[Token(Token = "0x6000574")]
		[Address(RVA = "0x999F30", Offset = "0x999330", VA = "0x10999F30", Slot = "14")]
		long IConvertible.ToInt64(IFormatProvider provider)
		{
			return 0L;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt64(System.IFormatProvider)" />.</summary>
		/// <param name="provider">An <see cref="T:System.IFormatProvider" /> object. (Specify <see langword="null" /> because the <paramref name="provider" /> parameter is ignored.)</param>
		/// <returns>The converted value of the current <see cref="T:System.Char" /> object.</returns>
		// Token: 0x06000575 RID: 1397 RVA: 0x000049F8 File Offset: 0x00002BF8
		[Token(Token = "0x6000575")]
		[Address(RVA = "0x99A1F0", Offset = "0x9995F0", VA = "0x1099A1F0", Slot = "15")]
		ulong IConvertible.ToUInt64(IFormatProvider provider)
		{
			return 0UL;
		}

		/// <summary>Note This conversion is not supported. Attempting to do so throws an <see cref="T:System.InvalidCastException" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>No value is returned.</returns>
		/// <exception cref="T:System.InvalidCastException">This conversion is not supported.</exception>
		// Token: 0x06000576 RID: 1398 RVA: 0x00004A10 File Offset: 0x00002C10
		[Token(Token = "0x6000576")]
		[Address(RVA = "0x99A000", Offset = "0x999400", VA = "0x1099A000", Slot = "16")]
		float IConvertible.ToSingle(IFormatProvider provider)
		{
			return 0f;
		}

		/// <summary>Note This conversion is not supported. Attempting to do so throws an <see cref="T:System.InvalidCastException" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>No value is returned.</returns>
		/// <exception cref="T:System.InvalidCastException">This conversion is not supported.</exception>
		// Token: 0x06000577 RID: 1399 RVA: 0x00004A28 File Offset: 0x00002C28
		[Token(Token = "0x6000577")]
		[Address(RVA = "0x999DC0", Offset = "0x9991C0", VA = "0x10999DC0", Slot = "17")]
		double IConvertible.ToDouble(IFormatProvider provider)
		{
			return 0.0;
		}

		/// <summary>Note This conversion is not supported. Attempting to do so throws an <see cref="T:System.InvalidCastException" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>No value is returned.</returns>
		/// <exception cref="T:System.InvalidCastException">This conversion is not supported.</exception>
		// Token: 0x06000578 RID: 1400 RVA: 0x00004A40 File Offset: 0x00002C40
		[Token(Token = "0x6000578")]
		[Address(RVA = "0x999D10", Offset = "0x999110", VA = "0x10999D10", Slot = "18")]
		decimal IConvertible.ToDecimal(IFormatProvider provider)
		{
			return 0m;
		}

		/// <summary>Note This conversion is not supported. Attempting to do so throws an <see cref="T:System.InvalidCastException" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>No value is returned.</returns>
		/// <exception cref="T:System.InvalidCastException">This conversion is not supported.</exception>
		// Token: 0x06000579 RID: 1401 RVA: 0x00004A58 File Offset: 0x00002C58
		[Token(Token = "0x6000579")]
		[Address(RVA = "0x999C60", Offset = "0x999060", VA = "0x10999C60", Slot = "19")]
		DateTime IConvertible.ToDateTime(IFormatProvider provider)
		{
			return default(DateTime);
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToType(System.Type,System.IFormatProvider)" />.</summary>
		/// <param name="type">A <see cref="T:System.Type" /> object.</param>
		/// <param name="provider">An <see cref="T:System.IFormatProvider" /> object.</param>
		/// <returns>An object of the specified type.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="type" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The value of the current <see cref="T:System.Char" /> object cannot be converted to the type specified by the <paramref name="type" /> parameter.</exception>
		// Token: 0x0600057A RID: 1402 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600057A")]
		[Address(RVA = "0x99A0B0", Offset = "0x9994B0", VA = "0x1099A0B0", Slot = "21")]
		object IConvertible.ToType(Type type, IFormatProvider provider)
		{
			return null;
		}

		/// <summary>Indicates whether the specified Unicode character is categorized as a control character.</summary>
		/// <param name="c">The Unicode character to evaluate.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="c" /> is a control character; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600057B RID: 1403 RVA: 0x00004A70 File Offset: 0x00002C70
		[Token(Token = "0x600057B")]
		[Address(RVA = "0x998AD0", Offset = "0x997ED0", VA = "0x10998AD0")]
		public static bool IsControl(char c)
		{
			return default(bool);
		}

		/// <summary>Indicates whether the character at the specified position in a specified string is categorized as a letter or a decimal digit.</summary>
		/// <param name="s">A string.</param>
		/// <param name="index">The position of the character to evaluate in <paramref name="s" />.</param>
		/// <returns>
		///   <see langword="true" /> if the character at position <paramref name="index" /> in <paramref name="s" /> is a letter or a decimal digit; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero or greater than the last position in <paramref name="s" />.</exception>
		// Token: 0x0600057C RID: 1404 RVA: 0x00004A88 File Offset: 0x00002C88
		[Token(Token = "0x600057C")]
		[Address(RVA = "0x998D50", Offset = "0x998150", VA = "0x10998D50")]
		public static bool IsLetterOrDigit(string s, int index)
		{
			return default(bool);
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x00004AA0 File Offset: 0x00002CA0
		[Token(Token = "0x600057D")]
		[Address(RVA = "0x9985A0", Offset = "0x9979A0", VA = "0x109985A0")]
		internal static bool CheckNumber(UnicodeCategory uc)
		{
			return default(bool);
		}

		/// <summary>Indicates whether the specified Unicode character is categorized as a number.</summary>
		/// <param name="c">The Unicode character to evaluate.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="c" /> is a number; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600057E RID: 1406 RVA: 0x00004AB8 File Offset: 0x00002CB8
		[Token(Token = "0x600057E")]
		[Address(RVA = "0x9991C0", Offset = "0x9985C0", VA = "0x109991C0")]
		public static bool IsNumber(char c)
		{
			return default(bool);
		}

		/// <summary>Indicates whether the character at the specified position in a specified string is categorized as a number.</summary>
		/// <param name="s">A string.</param>
		/// <param name="index">The position of the character to evaluate in <paramref name="s" />.</param>
		/// <returns>
		///   <see langword="true" /> if the character at position <paramref name="index" /> in <paramref name="s" /> is a number; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero or greater than the last position in <paramref name="s" />.</exception>
		// Token: 0x0600057F RID: 1407 RVA: 0x00004AD0 File Offset: 0x00002CD0
		[Token(Token = "0x600057F")]
		[Address(RVA = "0x9992D0", Offset = "0x9986D0", VA = "0x109992D0")]
		public static bool IsNumber(string s, int index)
		{
			return default(bool);
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x00004AE8 File Offset: 0x00002CE8
		[Token(Token = "0x6000580")]
		[Address(RVA = "0x9985E0", Offset = "0x9979E0", VA = "0x109985E0")]
		internal static bool CheckSeparator(UnicodeCategory uc)
		{
			return default(bool);
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x00004B00 File Offset: 0x00002D00
		[Token(Token = "0x6000581")]
		[Address(RVA = "0x999540", Offset = "0x998940", VA = "0x10999540")]
		private static bool IsSeparatorLatin1(char c)
		{
			return default(bool);
		}

		/// <summary>Indicates whether the specified Unicode character is categorized as a separator character.</summary>
		/// <param name="c">The Unicode character to evaluate.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="c" /> is a separator character; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000582 RID: 1410 RVA: 0x00004B18 File Offset: 0x00002D18
		[Token(Token = "0x6000582")]
		[Address(RVA = "0x999560", Offset = "0x998960", VA = "0x10999560")]
		public static bool IsSeparator(char c)
		{
			return default(bool);
		}

		/// <summary>Indicates whether the specified character has a surrogate code unit.</summary>
		/// <param name="c">The Unicode character to evaluate.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="c" /> is either a high surrogate or a low surrogate; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000583 RID: 1411 RVA: 0x00004B30 File Offset: 0x00002D30
		[Token(Token = "0x6000583")]
		[Address(RVA = "0x999750", Offset = "0x998B50", VA = "0x10999750")]
		public static bool IsSurrogate(char c)
		{
			return default(bool);
		}

		/// <summary>Indicates whether the character at the specified position in a specified string has a surrogate code unit.</summary>
		/// <param name="s">A string.</param>
		/// <param name="index">The position of the character to evaluate in <paramref name="s" />.</param>
		/// <returns>
		///   <see langword="true" /> if the character at position <paramref name="index" /> in <paramref name="s" /> is a either a high surrogate or a low surrogate; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero or greater than the last position in <paramref name="s" />.</exception>
		// Token: 0x06000584 RID: 1412 RVA: 0x00004B48 File Offset: 0x00002D48
		[Token(Token = "0x6000584")]
		[Address(RVA = "0x999680", Offset = "0x998A80", VA = "0x10999680")]
		public static bool IsSurrogate(string s, int index)
		{
			return default(bool);
		}

		/// <summary>Indicates whether the character at the specified position in a specified string is categorized as white space.</summary>
		/// <param name="s">A string.</param>
		/// <param name="index">The position of the character to evaluate in <paramref name="s" />.</param>
		/// <returns>
		///   <see langword="true" /> if the character at position <paramref name="index" /> in <paramref name="s" /> is white space; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero or greater than the last position in <paramref name="s" />.</exception>
		// Token: 0x06000585 RID: 1413 RVA: 0x00004B60 File Offset: 0x00002D60
		[Token(Token = "0x6000585")]
		[Address(RVA = "0x999980", Offset = "0x998D80", VA = "0x10999980")]
		public static bool IsWhiteSpace(string s, int index)
		{
			return default(bool);
		}

		/// <summary>Categorizes a specified Unicode character into a group identified by one of the <see cref="T:System.Globalization.UnicodeCategory" /> values.</summary>
		/// <param name="c">The Unicode character to categorize.</param>
		/// <returns>A <see cref="T:System.Globalization.UnicodeCategory" /> value that identifies the group that contains <paramref name="c" />.</returns>
		// Token: 0x06000586 RID: 1414 RVA: 0x00004B78 File Offset: 0x00002D78
		[Token(Token = "0x6000586")]
		[Address(RVA = "0x9988E0", Offset = "0x997CE0", VA = "0x109988E0")]
		public static UnicodeCategory GetUnicodeCategory(char c)
		{
			return UnicodeCategory.UppercaseLetter;
		}

		/// <summary>Categorizes the character at the specified position in a specified string into a group identified by one of the <see cref="T:System.Globalization.UnicodeCategory" /> values.</summary>
		/// <param name="s">A <see cref="T:System.String" />.</param>
		/// <param name="index">The character position in <paramref name="s" />.</param>
		/// <returns>A <see cref="T:System.Globalization.UnicodeCategory" /> enumerated constant that identifies the group that contains the character at position <paramref name="index" /> in <paramref name="s" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero or greater than the last position in <paramref name="s" />.</exception>
		// Token: 0x06000587 RID: 1415 RVA: 0x00004B90 File Offset: 0x00002D90
		[Token(Token = "0x6000587")]
		[Address(RVA = "0x998990", Offset = "0x997D90", VA = "0x10998990")]
		public static UnicodeCategory GetUnicodeCategory(string s, int index)
		{
			return UnicodeCategory.UppercaseLetter;
		}

		/// <summary>Indicates whether the specified <see cref="T:System.Char" /> object is a high surrogate.</summary>
		/// <param name="c">The Unicode character to evaluate.</param>
		/// <returns>
		///   <see langword="true" /> if the numeric value of the <paramref name="c" /> parameter ranges from U+D800 through U+DBFF; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000588 RID: 1416 RVA: 0x00004BA8 File Offset: 0x00002DA8
		[Token(Token = "0x6000588")]
		[Address(RVA = "0x998C20", Offset = "0x998020", VA = "0x10998C20")]
		public static bool IsHighSurrogate(char c)
		{
			return default(bool);
		}

		/// <summary>Indicates whether the <see cref="T:System.Char" /> object at the specified position in a string is a high surrogate.</summary>
		/// <param name="s">A string.</param>
		/// <param name="index">The position of the character to evaluate in <paramref name="s" />.</param>
		/// <returns>
		///   <see langword="true" /> if the numeric value of the specified character in the <paramref name="s" /> parameter ranges from U+D800 through U+DBFF; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is not a position within <paramref name="s" />.</exception>
		// Token: 0x06000589 RID: 1417 RVA: 0x00004BC0 File Offset: 0x00002DC0
		[Token(Token = "0x6000589")]
		[Address(RVA = "0x998C50", Offset = "0x998050", VA = "0x10998C50")]
		public static bool IsHighSurrogate(string s, int index)
		{
			return default(bool);
		}

		/// <summary>Indicates whether the specified <see cref="T:System.Char" /> object is a low surrogate.</summary>
		/// <param name="c">The character to evaluate.</param>
		/// <returns>
		///   <see langword="true" /> if the numeric value of the <paramref name="c" /> parameter ranges from U+DC00 through U+DFFF; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600058A RID: 1418 RVA: 0x00004BD8 File Offset: 0x00002DD8
		[Token(Token = "0x600058A")]
		[Address(RVA = "0x9990A0", Offset = "0x9984A0", VA = "0x109990A0")]
		public static bool IsLowSurrogate(char c)
		{
			return default(bool);
		}

		/// <summary>Indicates whether the two specified <see cref="T:System.Char" /> objects form a surrogate pair.</summary>
		/// <param name="highSurrogate">The character to evaluate as the high surrogate of a surrogate pair.</param>
		/// <param name="lowSurrogate">The character to evaluate as the low surrogate of a surrogate pair.</param>
		/// <returns>
		///   <see langword="true" /> if the numeric value of the <paramref name="highSurrogate" /> parameter ranges from U+D800 through U+DBFF, and the numeric value of the <paramref name="lowSurrogate" /> parameter ranges from U+DC00 through U+DFFF; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600058B RID: 1419 RVA: 0x00004BF0 File Offset: 0x00002DF0
		[Token(Token = "0x600058B")]
		[Address(RVA = "0x999640", Offset = "0x998A40", VA = "0x10999640")]
		public static bool IsSurrogatePair(char highSurrogate, char lowSurrogate)
		{
			return default(bool);
		}

		/// <summary>Converts the value of a UTF-16 encoded surrogate pair into a Unicode code point.</summary>
		/// <param name="highSurrogate">A high surrogate code unit (that is, a code unit ranging from U+D800 through U+DBFF).</param>
		/// <param name="lowSurrogate">A low surrogate code unit (that is, a code unit ranging from U+DC00 through U+DFFF).</param>
		/// <returns>The 21-bit Unicode code point represented by the <paramref name="highSurrogate" /> and <paramref name="lowSurrogate" /> parameters.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="highSurrogate" /> is not in the range U+D800 through U+DBFF, or <paramref name="lowSurrogate" /> is not in the range U+DC00 through U+DFFF.</exception>
		// Token: 0x0600058C RID: 1420 RVA: 0x00004C08 File Offset: 0x00002E08
		[Token(Token = "0x600058C")]
		[Address(RVA = "0x9986D0", Offset = "0x997AD0", VA = "0x109986D0")]
		public static int ConvertToUtf32(char highSurrogate, char lowSurrogate)
		{
			return 0;
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600058D")]
		[Address(RVA = "0x99A850", Offset = "0x999C50", VA = "0x1099A850")]
		static Char()
		{
		}

		// Token: 0x04000213 RID: 531
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000213")]
		internal char m_value;

		/// <summary>Represents the largest possible value of a <see cref="T:System.Char" />. This field is constant.</summary>
		// Token: 0x04000214 RID: 532
		[Token(Token = "0x4000214")]
		public const char MaxValue = '￿';

		/// <summary>Represents the smallest possible value of a <see cref="T:System.Char" />. This field is constant.</summary>
		// Token: 0x04000215 RID: 533
		[Token(Token = "0x4000215")]
		public const char MinValue = '\0';

		// Token: 0x04000216 RID: 534
		[Token(Token = "0x4000216")]
		private static readonly byte[] categoryForLatin1;

		// Token: 0x04000217 RID: 535
		[Token(Token = "0x4000217")]
		internal const int UNICODE_PLANE00_END = 65535;

		// Token: 0x04000218 RID: 536
		[Token(Token = "0x4000218")]
		internal const int UNICODE_PLANE01_START = 65536;

		// Token: 0x04000219 RID: 537
		[Token(Token = "0x4000219")]
		internal const int UNICODE_PLANE16_END = 1114111;

		// Token: 0x0400021A RID: 538
		[Token(Token = "0x400021A")]
		internal const int HIGH_SURROGATE_START = 55296;

		// Token: 0x0400021B RID: 539
		[Token(Token = "0x400021B")]
		internal const int LOW_SURROGATE_END = 57343;
	}
}
