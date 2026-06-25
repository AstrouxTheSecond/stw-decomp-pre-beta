using System;
using System.Text.RegularExpressions;
using Cpp2IlInjected;

namespace System.Xml
{
	/// <summary>Encodes and decodes XML names, and provides methods for converting between common language runtime types and XML Schema definition language (XSD) types. When converting data types, the values returned are locale-independent.</summary>
	// Token: 0x020000DF RID: 223
	[Token(Token = "0x20000DF")]
	public class XmlConvert
	{
		/// <summary>Converts the name to a valid XML name.</summary>
		/// <param name="name">A name to be translated. </param>
		/// <returns>Returns the name with any invalid characters replaced by an escape string.</returns>
		// Token: 0x06000B1C RID: 2844 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B1C")]
		[Address(RVA = "0x387B30", Offset = "0x386F30", VA = "0x10387B30")]
		public static string EncodeName(string name)
		{
			return null;
		}

		/// <summary>Converts the name to a valid XML local name.</summary>
		/// <param name="name">The name to be encoded. </param>
		/// <returns>The encoded name.</returns>
		// Token: 0x06000B1D RID: 2845 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B1D")]
		[Address(RVA = "0x387AD0", Offset = "0x386ED0", VA = "0x10387AD0")]
		public static string EncodeLocalName(string name)
		{
			return null;
		}

		/// <summary>Decodes a name. This method does the reverse of the <see cref="M:System.Xml.XmlConvert.EncodeName(System.String)" /> and <see cref="M:System.Xml.XmlConvert.EncodeLocalName(System.String)" /> methods.</summary>
		/// <param name="name">The name to be transformed. </param>
		/// <returns>The decoded name.</returns>
		// Token: 0x06000B1E RID: 2846 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B1E")]
		[Address(RVA = "0x387480", Offset = "0x386880", VA = "0x10387480")]
		public static string DecodeName(string name)
		{
			return null;
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B1F")]
		[Address(RVA = "0x387B90", Offset = "0x386F90", VA = "0x10387B90")]
		private static string EncodeName(string name, bool first, bool local)
		{
			return null;
		}

		// Token: 0x06000B20 RID: 2848 RVA: 0x00006288 File Offset: 0x00004488
		[Token(Token = "0x6000B20")]
		[Address(RVA = "0x388410", Offset = "0x387810", VA = "0x10388410")]
		private static int FromHex(char digit)
		{
			return 0;
		}

		// Token: 0x06000B21 RID: 2849 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B21")]
		[Address(RVA = "0x3882F0", Offset = "0x3876F0", VA = "0x103882F0")]
		internal static byte[] FromBinHexString(string s)
		{
			return null;
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B22")]
		[Address(RVA = "0x3883A0", Offset = "0x3877A0", VA = "0x103883A0")]
		internal static byte[] FromBinHexString(string s, bool allowOddCount)
		{
			return null;
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B23")]
		[Address(RVA = "0x388690", Offset = "0x387A90", VA = "0x10388690")]
		internal static string ToBinHexString(byte[] inArray)
		{
			return null;
		}

		/// <summary>Verifies that the name is a valid name according to the W3C Extended Markup Language recommendation.</summary>
		/// <param name="name">The name to verify. </param>
		/// <returns>The name, if it is a valid XML name.</returns>
		/// <exception cref="T:System.Xml.XmlException">
		///         <paramref name="name" /> is not a valid XML name. </exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="name" /> is <see langword="null" /> or String.Empty. </exception>
		// Token: 0x06000B24 RID: 2852 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B24")]
		[Address(RVA = "0x38C060", Offset = "0x38B460", VA = "0x1038C060")]
		public static string VerifyName(string name)
		{
			return null;
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B25")]
		[Address(RVA = "0x38B9B0", Offset = "0x38ADB0", VA = "0x1038B9B0")]
		internal static Exception TryVerifyName(string name)
		{
			return null;
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B26")]
		[Address(RVA = "0x38C170", Offset = "0x38B570", VA = "0x1038C170")]
		internal static string VerifyQName(string name, ExceptionType exceptionType)
		{
			return null;
		}

		/// <summary>Verifies that the name is a valid <see langword="NCName" /> according to the W3C Extended Markup Language recommendation. An <see langword="NCName" /> is a name that cannot contain a colon.</summary>
		/// <param name="name">The name to verify. </param>
		/// <returns>The name, if it is a valid NCName.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="name" /> is <see langword="null" /> or String.Empty. </exception>
		/// <exception cref="T:System.Xml.XmlException">
		///         <paramref name="name" /> is not a valid non-colon name. </exception>
		// Token: 0x06000B27 RID: 2855 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B27")]
		[Address(RVA = "0x38BF10", Offset = "0x38B310", VA = "0x1038BF10")]
		public static string VerifyNCName(string name)
		{
			return null;
		}

		// Token: 0x06000B28 RID: 2856 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B28")]
		[Address(RVA = "0x38BE00", Offset = "0x38B200", VA = "0x1038BE00")]
		internal static string VerifyNCName(string name, ExceptionType exceptionType)
		{
			return null;
		}

		// Token: 0x06000B29 RID: 2857 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B29")]
		[Address(RVA = "0x38B770", Offset = "0x38AB70", VA = "0x1038B770")]
		internal static Exception TryVerifyNCName(string name)
		{
			return null;
		}

		/// <summary>Verifies that the string is a valid token according to the W3C XML Schema Part2: Datatypes recommendation.</summary>
		/// <param name="token">The string value you wish to verify.</param>
		/// <returns>The token, if it is a valid token.</returns>
		/// <exception cref="T:System.Xml.XmlException">The string value is not a valid token.</exception>
		// Token: 0x06000B2A RID: 2858 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B2A")]
		[Address(RVA = "0x38C270", Offset = "0x38B670", VA = "0x1038C270")]
		public static string VerifyTOKEN(string token)
		{
			return null;
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B2B")]
		[Address(RVA = "0x38BB20", Offset = "0x38AF20", VA = "0x1038BB20")]
		internal static Exception TryVerifyTOKEN(string token)
		{
			return null;
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B2C")]
		[Address(RVA = "0x38B850", Offset = "0x38AC50", VA = "0x1038B850")]
		internal static Exception TryVerifyNMTOKEN(string name)
		{
			return null;
		}

		// Token: 0x06000B2D RID: 2861 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B2D")]
		[Address(RVA = "0x38BA80", Offset = "0x38AE80", VA = "0x1038BA80")]
		internal static Exception TryVerifyNormalizedString(string str)
		{
			return null;
		}

		/// <summary>Converts the <see cref="T:System.Boolean" /> to a <see cref="T:System.String" />.</summary>
		/// <param name="value">The value to convert. </param>
		/// <returns>A string representation of the <see langword="Boolean" />, that is, "true" or "false".</returns>
		// Token: 0x06000B2E RID: 2862 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B2E")]
		[Address(RVA = "0x389710", Offset = "0x388B10", VA = "0x10389710")]
		public static string ToString(bool value)
		{
			return null;
		}

		/// <summary>Converts the <see cref="T:System.Char" /> to a <see cref="T:System.String" />.</summary>
		/// <param name="value">The value to convert. </param>
		/// <returns>A string representation of the <see langword="Char" />.</returns>
		// Token: 0x06000B2F RID: 2863 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B2F")]
		[Address(RVA = "0x389240", Offset = "0x388640", VA = "0x10389240")]
		public static string ToString(char value)
		{
			return null;
		}

		/// <summary>Converts the <see cref="T:System.Decimal" /> to a <see cref="T:System.String" />.</summary>
		/// <param name="value">The value to convert. </param>
		/// <returns>A string representation of the <see langword="Decimal" />.</returns>
		// Token: 0x06000B30 RID: 2864 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B30")]
		[Address(RVA = "0x3897D0", Offset = "0x388BD0", VA = "0x103897D0")]
		public static string ToString(decimal value)
		{
			return null;
		}

		/// <summary>Converts the <see cref="T:System.SByte" /> to a <see cref="T:System.String" />.</summary>
		/// <param name="value">The value to convert. </param>
		/// <returns>A string representation of the <see langword="SByte" />.</returns>
		// Token: 0x06000B31 RID: 2865 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B31")]
		[Address(RVA = "0x389850", Offset = "0x388C50", VA = "0x10389850")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static string ToString(sbyte value)
		{
			return null;
		}

		/// <summary>Converts the <see cref="T:System.Int16" /> to a <see cref="T:System.String" />.</summary>
		/// <param name="value">The value to convert. </param>
		/// <returns>A string representation of the <see langword="Int16" />.</returns>
		// Token: 0x06000B32 RID: 2866 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B32")]
		[Address(RVA = "0x3897F0", Offset = "0x388BF0", VA = "0x103897F0")]
		public static string ToString(short value)
		{
			return null;
		}

		/// <summary>Converts the <see cref="T:System.Int32" /> to a <see cref="T:System.String" />.</summary>
		/// <param name="value">The value to convert. </param>
		/// <returns>A string representation of the <see langword="Int32" />.</returns>
		// Token: 0x06000B33 RID: 2867 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B33")]
		[Address(RVA = "0x3895F0", Offset = "0x3889F0", VA = "0x103895F0")]
		public static string ToString(int value)
		{
			return null;
		}

		/// <summary>Converts the <see cref="T:System.Int64" /> to a <see cref="T:System.String" />.</summary>
		/// <param name="value">The value to convert. </param>
		/// <returns>A string representation of the <see langword="Int64" />.</returns>
		// Token: 0x06000B34 RID: 2868 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B34")]
		[Address(RVA = "0x389750", Offset = "0x388B50", VA = "0x10389750")]
		public static string ToString(long value)
		{
			return null;
		}

		/// <summary>Converts the <see cref="T:System.Byte" /> to a <see cref="T:System.String" />.</summary>
		/// <param name="value">The value to convert. </param>
		/// <returns>A string representation of the <see langword="Byte" />.</returns>
		// Token: 0x06000B35 RID: 2869 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B35")]
		[Address(RVA = "0x3895D0", Offset = "0x3889D0", VA = "0x103895D0")]
		public static string ToString(byte value)
		{
			return null;
		}

		/// <summary>Converts the <see cref="T:System.UInt16" /> to a <see cref="T:System.String" />.</summary>
		/// <param name="value">The value to convert. </param>
		/// <returns>A string representation of the <see langword="UInt16" />.</returns>
		// Token: 0x06000B36 RID: 2870 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B36")]
		[Address(RVA = "0x389590", Offset = "0x388990", VA = "0x10389590")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static string ToString(ushort value)
		{
			return null;
		}

		/// <summary>Converts the <see cref="T:System.UInt32" /> to a <see cref="T:System.String" />.</summary>
		/// <param name="value">The value to convert. </param>
		/// <returns>A string representation of the <see langword="UInt32" />.</returns>
		// Token: 0x06000B37 RID: 2871 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B37")]
		[Address(RVA = "0x389610", Offset = "0x388A10", VA = "0x10389610")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static string ToString(uint value)
		{
			return null;
		}

		/// <summary>Converts the <see cref="T:System.UInt64" /> to a <see cref="T:System.String" />.</summary>
		/// <param name="value">The value to convert. </param>
		/// <returns>A string representation of the <see langword="UInt64" />.</returns>
		// Token: 0x06000B38 RID: 2872 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B38")]
		[Address(RVA = "0x389220", Offset = "0x388620", VA = "0x10389220")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static string ToString(ulong value)
		{
			return null;
		}

		/// <summary>Converts the <see cref="T:System.Single" /> to a <see cref="T:System.String" />.</summary>
		/// <param name="value">The value to convert. </param>
		/// <returns>A string representation of the <see langword="Single" />.</returns>
		// Token: 0x06000B39 RID: 2873 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B39")]
		[Address(RVA = "0x389630", Offset = "0x388A30", VA = "0x10389630")]
		public static string ToString(float value)
		{
			return null;
		}

		/// <summary>Converts the <see cref="T:System.Double" /> to a <see cref="T:System.String" />.</summary>
		/// <param name="value">The value to convert. </param>
		/// <returns>A string representation of the <see langword="Double" />.</returns>
		// Token: 0x06000B3A RID: 2874 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B3A")]
		[Address(RVA = "0x3892C0", Offset = "0x3886C0", VA = "0x103892C0")]
		public static string ToString(double value)
		{
			return null;
		}

		/// <summary>Converts the <see cref="T:System.TimeSpan" /> to a <see cref="T:System.String" />.</summary>
		/// <param name="value">The value to convert. </param>
		/// <returns>A string representation of the <see langword="TimeSpan" />.</returns>
		// Token: 0x06000B3B RID: 2875 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B3B")]
		[Address(RVA = "0x389770", Offset = "0x388B70", VA = "0x10389770")]
		public static string ToString(TimeSpan value)
		{
			return null;
		}

		/// <summary>Converts the <see cref="T:System.DateTime" /> to a <see cref="T:System.String" />.</summary>
		/// <param name="value">The value to convert. </param>
		/// <param name="format">The format structure that defines how to display the converted string. Valid formats include "yyyy-MM-ddTHH:mm:sszzzzzz" and its subsets. </param>
		/// <returns>A string representation of the <see langword="DateTime" /> in the specified format.</returns>
		// Token: 0x06000B3C RID: 2876 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B3C")]
		[Address(RVA = "0x389260", Offset = "0x388660", VA = "0x10389260")]
		public static string ToString(DateTime value, string format)
		{
			return null;
		}

		/// <summary>Converts the <see cref="T:System.DateTime" /> to a <see cref="T:System.String" /> using the <see cref="T:System.Xml.XmlDateTimeSerializationMode" /> specified.</summary>
		/// <param name="value">The <see cref="T:System.DateTime" /> value to convert.</param>
		/// <param name="dateTimeOption">One of the <see cref="T:System.Xml.XmlDateTimeSerializationMode" /> values that specify how to treat the <see cref="T:System.DateTime" /> value.</param>
		/// <returns>A <see cref="T:System.String" /> equivalent of the <see cref="T:System.DateTime" />.</returns>
		/// <exception cref="T:System.ArgumentException">The <paramref name="dateTimeOption" /> value is not valid.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="value" /> or <paramref name="dateTimeOption" /> value is <see langword="null" />.</exception>
		// Token: 0x06000B3D RID: 2877 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B3D")]
		[Address(RVA = "0x3893F0", Offset = "0x3887F0", VA = "0x103893F0")]
		public static string ToString(DateTime value, XmlDateTimeSerializationMode dateTimeOption)
		{
			return null;
		}

		/// <summary>Converts the supplied <see cref="T:System.DateTimeOffset" /> to a <see cref="T:System.String" />.</summary>
		/// <param name="value">The <see cref="T:System.DateTimeOffset" /> to be converted.</param>
		/// <returns>A <see cref="T:System.String" /> representation of the supplied <see cref="T:System.DateTimeOffset" />.</returns>
		// Token: 0x06000B3E RID: 2878 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B3E")]
		[Address(RVA = "0x389810", Offset = "0x388C10", VA = "0x10389810")]
		public static string ToString(DateTimeOffset value)
		{
			return null;
		}

		/// <summary>Converts the <see cref="T:System.Guid" /> to a <see cref="T:System.String" />.</summary>
		/// <param name="value">The value to convert. </param>
		/// <returns>A string representation of the <see langword="Guid" />.</returns>
		// Token: 0x06000B3F RID: 2879 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B3F")]
		[Address(RVA = "0x3895B0", Offset = "0x3889B0", VA = "0x103895B0")]
		public static string ToString(Guid value)
		{
			return null;
		}

		/// <summary>Converts the <see cref="T:System.String" /> to a <see cref="T:System.Boolean" /> equivalent.</summary>
		/// <param name="s">The string to convert. </param>
		/// <returns>A <see langword="Boolean" /> value, that is, <see langword="true" /> or <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="s" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.FormatException">
		///         <paramref name="s" /> does not represent a <see langword="Boolean" /> value. </exception>
		// Token: 0x06000B40 RID: 2880 RVA: 0x000062A0 File Offset: 0x000044A0
		[Token(Token = "0x6000B40")]
		[Address(RVA = "0x388700", Offset = "0x387B00", VA = "0x10388700")]
		public static bool ToBoolean(string s)
		{
			return default(bool);
		}

		// Token: 0x06000B41 RID: 2881 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B41")]
		[Address(RVA = "0x38A030", Offset = "0x389430", VA = "0x1038A030")]
		internal static Exception TryToBoolean(string s, out bool result)
		{
			return null;
		}

		/// <summary>Converts the <see cref="T:System.String" /> to a <see cref="T:System.Char" /> equivalent.</summary>
		/// <param name="s">The string containing a single character to convert. </param>
		/// <returns>A <see langword="Char" /> representing the single character.</returns>
		/// <exception cref="T:System.ArgumentNullException">The value of the <paramref name="s" /> parameter is <see langword="null" />. </exception>
		/// <exception cref="T:System.FormatException">The <paramref name="s" /> parameter contains more than one character. </exception>
		// Token: 0x06000B42 RID: 2882 RVA: 0x000062B8 File Offset: 0x000044B8
		[Token(Token = "0x6000B42")]
		[Address(RVA = "0x3888B0", Offset = "0x387CB0", VA = "0x103888B0")]
		public static char ToChar(string s)
		{
			return '\0';
		}

		// Token: 0x06000B43 RID: 2883 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B43")]
		[Address(RVA = "0x38A340", Offset = "0x389740", VA = "0x1038A340")]
		internal static Exception TryToChar(string s, out char result)
		{
			return null;
		}

		/// <summary>Converts the <see cref="T:System.String" /> to a <see cref="T:System.Decimal" /> equivalent.</summary>
		/// <param name="s">The string to convert. </param>
		/// <returns>A <see langword="Decimal" /> equivalent of the string.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="s" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.FormatException">
		///         <paramref name="s" /> is not in the correct format. </exception>
		/// <exception cref="T:System.OverflowException">
		///         <paramref name="s" /> represents a number less than <see cref="F:System.Decimal.MinValue" /> or greater than <see cref="F:System.Decimal.MaxValue" />. </exception>
		// Token: 0x06000B44 RID: 2884 RVA: 0x000062D0 File Offset: 0x000044D0
		[Token(Token = "0x6000B44")]
		[Address(RVA = "0x388DD0", Offset = "0x3881D0", VA = "0x10388DD0")]
		public static decimal ToDecimal(string s)
		{
			return 0m;
		}

		// Token: 0x06000B45 RID: 2885 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B45")]
		[Address(RVA = "0x38A470", Offset = "0x389870", VA = "0x1038A470")]
		internal static Exception TryToDecimal(string s, out decimal result)
		{
			return null;
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x000062E8 File Offset: 0x000044E8
		[Token(Token = "0x6000B46")]
		[Address(RVA = "0x389040", Offset = "0x388440", VA = "0x10389040")]
		internal static decimal ToInteger(string s)
		{
			return 0m;
		}

		// Token: 0x06000B47 RID: 2887 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B47")]
		[Address(RVA = "0x38AD20", Offset = "0x38A120", VA = "0x1038AD20")]
		internal static Exception TryToInteger(string s, out decimal result)
		{
			return null;
		}

		/// <summary>Converts the <see cref="T:System.String" /> to a <see cref="T:System.SByte" /> equivalent.</summary>
		/// <param name="s">The string to convert. </param>
		/// <returns>An <see langword="SByte" /> equivalent of the string.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="s" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.FormatException">
		///         <paramref name="s" /> is not in the correct format. </exception>
		/// <exception cref="T:System.OverflowException">
		///         <paramref name="s" /> represents a number less than <see cref="F:System.SByte.MinValue" /> or greater than <see cref="F:System.SByte.MaxValue" />. </exception>
		// Token: 0x06000B48 RID: 2888 RVA: 0x00006300 File Offset: 0x00004500
		[Token(Token = "0x6000B48")]
		[Address(RVA = "0x3890C0", Offset = "0x3884C0", VA = "0x103890C0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static sbyte ToSByte(string s)
		{
			return 0;
		}

		// Token: 0x06000B49 RID: 2889 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B49")]
		[Address(RVA = "0x38AE60", Offset = "0x38A260", VA = "0x1038AE60")]
		internal static Exception TryToSByte(string s, out sbyte result)
		{
			return null;
		}

		/// <summary>Converts the <see cref="T:System.String" /> to a <see cref="T:System.Int16" /> equivalent.</summary>
		/// <param name="s">The string to convert. </param>
		/// <returns>An <see langword="Int16" /> equivalent of the string.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="s" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.FormatException">
		///         <paramref name="s" /> is not in the correct format. </exception>
		/// <exception cref="T:System.OverflowException">
		///         <paramref name="s" /> represents a number less than <see cref="F:System.Int16.MinValue" /> or greater than <see cref="F:System.Int16.MaxValue" />. </exception>
		// Token: 0x06000B4A RID: 2890 RVA: 0x00006318 File Offset: 0x00004518
		[Token(Token = "0x6000B4A")]
		[Address(RVA = "0x388FE0", Offset = "0x3883E0", VA = "0x10388FE0")]
		public static short ToInt16(string s)
		{
			return 0;
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B4B")]
		[Address(RVA = "0x38A9F0", Offset = "0x389DF0", VA = "0x1038A9F0")]
		internal static Exception TryToInt16(string s, out short result)
		{
			return null;
		}

		/// <summary>Converts the <see cref="T:System.String" /> to a <see cref="T:System.Int32" /> equivalent.</summary>
		/// <param name="s">The string to convert. </param>
		/// <returns>An <see langword="Int32" /> equivalent of the string.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="s" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.FormatException">
		///         <paramref name="s" /> is not in the correct format. </exception>
		/// <exception cref="T:System.OverflowException">
		///         <paramref name="s" /> represents a number less than <see cref="F:System.Int32.MinValue" /> or greater than <see cref="F:System.Int32.MaxValue" />. </exception>
		// Token: 0x06000B4C RID: 2892 RVA: 0x00006330 File Offset: 0x00004530
		[Token(Token = "0x6000B4C")]
		[Address(RVA = "0x389000", Offset = "0x388400", VA = "0x10389000")]
		public static int ToInt32(string s)
		{
			return 0;
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B4D")]
		[Address(RVA = "0x38AB00", Offset = "0x389F00", VA = "0x1038AB00")]
		internal static Exception TryToInt32(string s, out int result)
		{
			return null;
		}

		/// <summary>Converts the <see cref="T:System.String" /> to a <see cref="T:System.Int64" /> equivalent.</summary>
		/// <param name="s">The string to convert. </param>
		/// <returns>An <see langword="Int64" /> equivalent of the string.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="s" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.FormatException">
		///         <paramref name="s" /> is not in the correct format. </exception>
		/// <exception cref="T:System.OverflowException">
		///         <paramref name="s" /> represents a number less than <see cref="F:System.Int64.MinValue" /> or greater than <see cref="F:System.Int64.MaxValue" />. </exception>
		// Token: 0x06000B4E RID: 2894 RVA: 0x00006348 File Offset: 0x00004548
		[Token(Token = "0x6000B4E")]
		[Address(RVA = "0x389020", Offset = "0x388420", VA = "0x10389020")]
		public static long ToInt64(string s)
		{
			return 0L;
		}

		// Token: 0x06000B4F RID: 2895 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B4F")]
		[Address(RVA = "0x38AC10", Offset = "0x38A010", VA = "0x1038AC10")]
		internal static Exception TryToInt64(string s, out long result)
		{
			return null;
		}

		/// <summary>Converts the <see cref="T:System.String" /> to a <see cref="T:System.Byte" /> equivalent.</summary>
		/// <param name="s">The string to convert. </param>
		/// <returns>A <see langword="Byte" /> equivalent of the string.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="s" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.FormatException">
		///         <paramref name="s" /> is not in the correct format. </exception>
		/// <exception cref="T:System.OverflowException">
		///         <paramref name="s" /> represents a number less than <see cref="F:System.Byte.MinValue" /> or greater than <see cref="F:System.Byte.MaxValue" />. </exception>
		// Token: 0x06000B50 RID: 2896 RVA: 0x00006360 File Offset: 0x00004560
		[Token(Token = "0x6000B50")]
		[Address(RVA = "0x388890", Offset = "0x387C90", VA = "0x10388890")]
		public static byte ToByte(string s)
		{
			return 0;
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B51")]
		[Address(RVA = "0x38A230", Offset = "0x389630", VA = "0x1038A230")]
		internal static Exception TryToByte(string s, out byte result)
		{
			return null;
		}

		/// <summary>Converts the <see cref="T:System.String" /> to a <see cref="T:System.UInt16" /> equivalent.</summary>
		/// <param name="s">The string to convert. </param>
		/// <returns>A <see langword="UInt16" /> equivalent of the string.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="s" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.FormatException">
		///         <paramref name="s" /> is not in the correct format. </exception>
		/// <exception cref="T:System.OverflowException">
		///         <paramref name="s" /> represents a number less than <see cref="F:System.UInt16.MinValue" /> or greater than <see cref="F:System.UInt16.MaxValue" />. </exception>
		// Token: 0x06000B52 RID: 2898 RVA: 0x00006378 File Offset: 0x00004578
		[Token(Token = "0x6000B52")]
		[Address(RVA = "0x3899F0", Offset = "0x388DF0", VA = "0x103899F0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ushort ToUInt16(string s)
		{
			return 0;
		}

		// Token: 0x06000B53 RID: 2899 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B53")]
		[Address(RVA = "0x38B230", Offset = "0x38A630", VA = "0x1038B230")]
		internal static Exception TryToUInt16(string s, out ushort result)
		{
			return null;
		}

		/// <summary>Converts the <see cref="T:System.String" /> to a <see cref="T:System.UInt32" /> equivalent.</summary>
		/// <param name="s">The string to convert. </param>
		/// <returns>A <see langword="UInt32" /> equivalent of the string.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="s" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.FormatException">
		///         <paramref name="s" /> is not in the correct format. </exception>
		/// <exception cref="T:System.OverflowException">
		///         <paramref name="s" /> represents a number less than <see cref="F:System.UInt32.MinValue" /> or greater than <see cref="F:System.UInt32.MaxValue" />. </exception>
		// Token: 0x06000B54 RID: 2900 RVA: 0x00006390 File Offset: 0x00004590
		[Token(Token = "0x6000B54")]
		[Address(RVA = "0x389A10", Offset = "0x388E10", VA = "0x10389A10")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static uint ToUInt32(string s)
		{
			return 0U;
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B55")]
		[Address(RVA = "0x38B340", Offset = "0x38A740", VA = "0x1038B340")]
		internal static Exception TryToUInt32(string s, out uint result)
		{
			return null;
		}

		/// <summary>Converts the <see cref="T:System.String" /> to a <see cref="T:System.UInt64" /> equivalent.</summary>
		/// <param name="s">The string to convert. </param>
		/// <returns>A <see langword="UInt64" /> equivalent of the string.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="s" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.FormatException">
		///         <paramref name="s" /> is not in the correct format. </exception>
		/// <exception cref="T:System.OverflowException">
		///         <paramref name="s" /> represents a number less than <see cref="F:System.UInt64.MinValue" /> or greater than <see cref="F:System.UInt64.MaxValue" />. </exception>
		// Token: 0x06000B56 RID: 2902 RVA: 0x000063A8 File Offset: 0x000045A8
		[Token(Token = "0x6000B56")]
		[Address(RVA = "0x389A30", Offset = "0x388E30", VA = "0x10389A30")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ulong ToUInt64(string s)
		{
			return 0UL;
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B57")]
		[Address(RVA = "0x38B450", Offset = "0x38A850", VA = "0x1038B450")]
		internal static Exception TryToUInt64(string s, out ulong result)
		{
			return null;
		}

		/// <summary>Converts the <see cref="T:System.String" /> to a <see cref="T:System.Single" /> equivalent.</summary>
		/// <param name="s">The string to convert. </param>
		/// <returns>A <see langword="Single" /> equivalent of the string.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="s" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.FormatException">
		///         <paramref name="s" /> is not in the correct format. </exception>
		/// <exception cref="T:System.OverflowException">
		///         <paramref name="s" /> represents a number less than <see cref="F:System.Single.MinValue" /> or greater than <see cref="F:System.Single.MaxValue" />. </exception>
		// Token: 0x06000B58 RID: 2904 RVA: 0x000063C0 File Offset: 0x000045C0
		[Token(Token = "0x6000B58")]
		[Address(RVA = "0x3890E0", Offset = "0x3884E0", VA = "0x103890E0")]
		public static float ToSingle(string s)
		{
			return 0f;
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B59")]
		[Address(RVA = "0x38AF70", Offset = "0x38A370", VA = "0x1038AF70")]
		internal static Exception TryToSingle(string s, out float result)
		{
			return null;
		}

		/// <summary>Converts the <see cref="T:System.String" /> to a <see cref="T:System.Double" /> equivalent.</summary>
		/// <param name="s">The string to convert. </param>
		/// <returns>A <see langword="Double" /> equivalent of the string.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="s" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.FormatException">
		///         <paramref name="s" /> is not in the correct format. </exception>
		/// <exception cref="T:System.OverflowException">
		///         <paramref name="s" /> represents a number less than <see cref="F:System.Double.MinValue" /> or greater than <see cref="F:System.Double.MaxValue" />. </exception>
		// Token: 0x06000B5A RID: 2906 RVA: 0x000063D8 File Offset: 0x000045D8
		[Token(Token = "0x6000B5A")]
		[Address(RVA = "0x388E50", Offset = "0x388250", VA = "0x10388E50")]
		public static double ToDouble(string s)
		{
			return 0.0;
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B5B")]
		[Address(RVA = "0x38A5B0", Offset = "0x3899B0", VA = "0x1038A5B0")]
		internal static Exception TryToDouble(string s, out double result)
		{
			return null;
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x000063F0 File Offset: 0x000045F0
		[Token(Token = "0x6000B5C")]
		[Address(RVA = "0x389BF0", Offset = "0x388FF0", VA = "0x10389BF0")]
		internal static double ToXPathDouble(object o)
		{
			return 0.0;
		}

		/// <summary>Converts the <see cref="T:System.String" /> to a <see cref="T:System.TimeSpan" /> equivalent.</summary>
		/// <param name="s">The string to convert. The string format must conform to the W3C XML Schema Part 2: Datatypes recommendation for duration.</param>
		/// <returns>A <see langword="TimeSpan" /> equivalent of the string.</returns>
		/// <exception cref="T:System.FormatException">
		///         <paramref name="s" /> is not in correct format to represent a <see langword="TimeSpan" /> value. </exception>
		// Token: 0x06000B5D RID: 2909 RVA: 0x00006408 File Offset: 0x00004608
		[Token(Token = "0x6000B5D")]
		[Address(RVA = "0x389870", Offset = "0x388C70", VA = "0x10389870")]
		public static TimeSpan ToTimeSpan(string s)
		{
			return default(TimeSpan);
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B5E")]
		[Address(RVA = "0x38B190", Offset = "0x38A590", VA = "0x1038B190")]
		internal static Exception TryToTimeSpan(string s, out TimeSpan result)
		{
			return null;
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000B5F RID: 2911 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000311")]
		private static string[] AllDateTimeFormats
		{
			[Token(Token = "0x6000B5F")]
			[Address(RVA = "0x38C430", Offset = "0x38B830", VA = "0x1038C430")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B60")]
		[Address(RVA = "0x386140", Offset = "0x385540", VA = "0x10386140")]
		private static void CreateAllDateTimeFormats()
		{
		}

		/// <summary>Converts the <see cref="T:System.String" /> to a <see cref="T:System.DateTime" /> equivalent.</summary>
		/// <param name="s">The string to convert. </param>
		/// <returns>A <see langword="DateTime" /> equivalent of the string.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="s" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.FormatException">
		///         <paramref name="s" /> is an empty string or is not in the correct format. </exception>
		// Token: 0x06000B61 RID: 2913 RVA: 0x00006420 File Offset: 0x00004620
		[Token(Token = "0x6000B61")]
		[Address(RVA = "0x388BE0", Offset = "0x387FE0", VA = "0x10388BE0")]
		[Obsolete]
		public static DateTime ToDateTime(string s)
		{
			return default(DateTime);
		}

		/// <summary>Converts the <see cref="T:System.String" /> to a <see cref="T:System.DateTime" /> equivalent.</summary>
		/// <param name="s">The string to convert. </param>
		/// <param name="formats">An array containing the format structures to apply to the converted <see langword="DateTime" />. Valid formats include "yyyy-MM-ddTHH:mm:sszzzzzz" and its subsets. </param>
		/// <returns>A <see langword="DateTime" /> equivalent of the string.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="s" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.FormatException">
		///         <paramref name="s" /> or an element of <paramref name="formats" /> is String.Empty -or- 
		///         <paramref name="s" /> does not contain a date and time that corresponds to any of the elements of <paramref name="formats" />. </exception>
		// Token: 0x06000B62 RID: 2914 RVA: 0x00006438 File Offset: 0x00004638
		[Token(Token = "0x6000B62")]
		[Address(RVA = "0x388D50", Offset = "0x388150", VA = "0x10388D50")]
		public static DateTime ToDateTime(string s, string[] formats)
		{
			return default(DateTime);
		}

		/// <summary>Converts the <see cref="T:System.String" /> to a <see cref="T:System.DateTime" /> using the <see cref="T:System.Xml.XmlDateTimeSerializationMode" /> specified</summary>
		/// <param name="s">The <see cref="T:System.String" /> value to convert.</param>
		/// <param name="dateTimeOption">One of the <see cref="T:System.Xml.XmlDateTimeSerializationMode" /> values that specify whether the date should be converted to local time or preserved as Coordinated Universal Time (UTC), if it is a UTC date.</param>
		/// <returns>A <see cref="T:System.DateTime" /> equivalent of the <see cref="T:System.String" />.</returns>
		/// <exception cref="T:System.NullReferenceException">
		///         <paramref name="s" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="dateTimeOption" /> value is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///         <paramref name="s" /> is an empty string or is not in a valid format.</exception>
		// Token: 0x06000B63 RID: 2915 RVA: 0x00006450 File Offset: 0x00004650
		[Token(Token = "0x6000B63")]
		[Address(RVA = "0x388A10", Offset = "0x387E10", VA = "0x10388A10")]
		public static DateTime ToDateTime(string s, XmlDateTimeSerializationMode dateTimeOption)
		{
			return default(DateTime);
		}

		/// <summary>Converts the supplied <see cref="T:System.String" /> to a <see cref="T:System.DateTimeOffset" /> equivalent.</summary>
		/// <param name="s">The string to convert.
		///       Note   The string must conform to a subset of the W3C Recommendation for the XML dateTime type. For more information see http://www.w3.org/TR/xmlschema-2/#dateTime.</param>
		/// <returns>The <see cref="T:System.DateTimeOffset" /> equivalent of the supplied string.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="s" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The argument passed to this method is outside the range of allowable values. For information about allowable values, see <see cref="T:System.DateTimeOffset" />.</exception>
		/// <exception cref="T:System.FormatException">The argument passed to this method does not conform to a subset of the W3C Recommendations for the XML dateTime type. For more information see http://www.w3.org/TR/xmlschema-2/#dateTime.</exception>
		// Token: 0x06000B64 RID: 2916 RVA: 0x00006468 File Offset: 0x00004668
		[Token(Token = "0x6000B64")]
		[Address(RVA = "0x388950", Offset = "0x387D50", VA = "0x10388950")]
		public static DateTimeOffset ToDateTimeOffset(string s)
		{
			return default(DateTimeOffset);
		}

		/// <summary>Converts the <see cref="T:System.String" /> to a <see cref="T:System.Guid" /> equivalent.</summary>
		/// <param name="s">The string to convert. </param>
		/// <returns>A <see langword="Guid" /> equivalent of the string.</returns>
		// Token: 0x06000B65 RID: 2917 RVA: 0x00006480 File Offset: 0x00004680
		[Token(Token = "0x6000B65")]
		[Address(RVA = "0x388FC0", Offset = "0x3883C0", VA = "0x10388FC0")]
		public static Guid ToGuid(string s)
		{
			return default(Guid);
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B66")]
		[Address(RVA = "0x38A810", Offset = "0x389C10", VA = "0x1038A810")]
		internal static Exception TryToGuid(string s, out Guid result)
		{
			return null;
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x00006498 File Offset: 0x00004698
		[Token(Token = "0x6000B67")]
		[Address(RVA = "0x3885B0", Offset = "0x3879B0", VA = "0x103885B0")]
		private static DateTime SwitchToLocalTime(DateTime value)
		{
			return default(DateTime);
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x000064B0 File Offset: 0x000046B0
		[Token(Token = "0x6000B68")]
		[Address(RVA = "0x388620", Offset = "0x387A20", VA = "0x10388620")]
		private static DateTime SwitchToUtcTime(DateTime value)
		{
			return default(DateTime);
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B69")]
		[Address(RVA = "0x389A50", Offset = "0x388E50", VA = "0x10389A50")]
		internal static Uri ToUri(string s)
		{
			return null;
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B6A")]
		[Address(RVA = "0x38B560", Offset = "0x38A960", VA = "0x1038B560")]
		internal static Exception TryToUri(string s, out Uri result)
		{
			return null;
		}

		// Token: 0x06000B6B RID: 2923 RVA: 0x000064C8 File Offset: 0x000046C8
		[Token(Token = "0x6000B6B")]
		[Address(RVA = "0x388520", Offset = "0x387920", VA = "0x10388520")]
		internal static bool StrEqual(char[] chars, int strPos1, int strLen1, string str2)
		{
			return default(bool);
		}

		// Token: 0x06000B6C RID: 2924 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B6C")]
		[Address(RVA = "0x389FC0", Offset = "0x3893C0", VA = "0x10389FC0")]
		internal static string TrimString(string value)
		{
			return null;
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B6D")]
		[Address(RVA = "0x389F50", Offset = "0x389350", VA = "0x10389F50")]
		internal static string TrimStringStart(string value)
		{
			return null;
		}

		// Token: 0x06000B6E RID: 2926 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B6E")]
		[Address(RVA = "0x389EE0", Offset = "0x3892E0", VA = "0x10389EE0")]
		internal static string TrimStringEnd(string value)
		{
			return null;
		}

		// Token: 0x06000B6F RID: 2927 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B6F")]
		[Address(RVA = "0x3884B0", Offset = "0x3878B0", VA = "0x103884B0")]
		internal static string[] SplitString(string value)
		{
			return null;
		}

		// Token: 0x06000B70 RID: 2928 RVA: 0x000064E0 File Offset: 0x000046E0
		[Token(Token = "0x6000B70")]
		[Address(RVA = "0x388440", Offset = "0x387840", VA = "0x10388440")]
		internal static bool IsNegativeZero(double value)
		{
			return default(bool);
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x000064F8 File Offset: 0x000046F8
		[Token(Token = "0x6000B71")]
		[Address(RVA = "0x387AC0", Offset = "0x386EC0", VA = "0x10387AC0")]
		private static long DoubleToInt64Bits(double value)
		{
			return 0L;
		}

		// Token: 0x06000B72 RID: 2930 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B72")]
		[Address(RVA = "0x38BC00", Offset = "0x38B000", VA = "0x1038BC00")]
		internal static void VerifyCharData(string data, ExceptionType invCharExceptionType, ExceptionType invSurrogateExceptionType)
		{
		}

		// Token: 0x06000B73 RID: 2931 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B73")]
		[Address(RVA = "0x386920", Offset = "0x385D20", VA = "0x10386920")]
		internal static Exception CreateException(string res, ExceptionType exceptionType, int lineNo, int linePos)
		{
			return null;
		}

		// Token: 0x06000B74 RID: 2932 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B74")]
		[Address(RVA = "0x3869B0", Offset = "0x385DB0", VA = "0x103869B0")]
		internal static Exception CreateException(string res, string arg, ExceptionType exceptionType, int lineNo, int linePos)
		{
			return null;
		}

		// Token: 0x06000B75 RID: 2933 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B75")]
		[Address(RVA = "0x386B10", Offset = "0x385F10", VA = "0x10386B10")]
		internal static Exception CreateException(string res, string[] args, ExceptionType exceptionType)
		{
			return null;
		}

		// Token: 0x06000B76 RID: 2934 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B76")]
		[Address(RVA = "0x386A90", Offset = "0x385E90", VA = "0x10386A90")]
		internal static Exception CreateException(string res, string[] args, ExceptionType exceptionType, int lineNo, int linePos)
		{
			return null;
		}

		// Token: 0x06000B77 RID: 2935 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B77")]
		[Address(RVA = "0x387220", Offset = "0x386620", VA = "0x10387220")]
		internal static Exception CreateInvalidSurrogatePairException(char low, char hi)
		{
			return null;
		}

		// Token: 0x06000B78 RID: 2936 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B78")]
		[Address(RVA = "0x3872C0", Offset = "0x3866C0", VA = "0x103872C0")]
		internal static Exception CreateInvalidSurrogatePairException(char low, char hi, ExceptionType exceptionType)
		{
			return null;
		}

		// Token: 0x06000B79 RID: 2937 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B79")]
		[Address(RVA = "0x387320", Offset = "0x386720", VA = "0x10387320")]
		internal static Exception CreateInvalidSurrogatePairException(char low, char hi, ExceptionType exceptionType, int lineNo, int linePos)
		{
			return null;
		}

		// Token: 0x06000B7A RID: 2938 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B7A")]
		[Address(RVA = "0x386F70", Offset = "0x386370", VA = "0x10386F70")]
		internal static Exception CreateInvalidHighSurrogateCharException(char hi)
		{
			return null;
		}

		// Token: 0x06000B7B RID: 2939 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B7B")]
		[Address(RVA = "0x386DD0", Offset = "0x3861D0", VA = "0x10386DD0")]
		internal static Exception CreateInvalidHighSurrogateCharException(char hi, ExceptionType exceptionType)
		{
			return null;
		}

		// Token: 0x06000B7C RID: 2940 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B7C")]
		[Address(RVA = "0x386FC0", Offset = "0x3863C0", VA = "0x10386FC0")]
		internal static Exception CreateInvalidHighSurrogateCharException(char hi, ExceptionType exceptionType, int lineNo, int linePos)
		{
			return null;
		}

		// Token: 0x06000B7D RID: 2941 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B7D")]
		[Address(RVA = "0x386D50", Offset = "0x386150", VA = "0x10386D50")]
		internal static Exception CreateInvalidCharException(string data, int invCharPos, ExceptionType exceptionType)
		{
			return null;
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B7E")]
		[Address(RVA = "0x386B70", Offset = "0x385F70", VA = "0x10386B70")]
		internal static Exception CreateInvalidCharException(char invChar, char nextChar)
		{
			return null;
		}

		// Token: 0x06000B7F RID: 2943 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B7F")]
		[Address(RVA = "0x386C90", Offset = "0x386090", VA = "0x10386C90")]
		internal static Exception CreateInvalidCharException(char invChar, char nextChar, ExceptionType exceptionType)
		{
			return null;
		}

		// Token: 0x06000B80 RID: 2944 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B80")]
		[Address(RVA = "0x3871A0", Offset = "0x3865A0", VA = "0x103871A0")]
		internal static Exception CreateInvalidNameCharException(string name, int index, ExceptionType exceptionType)
		{
			return null;
		}

		// Token: 0x06000B81 RID: 2945 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B81")]
		[Address(RVA = "0x387120", Offset = "0x386520", VA = "0x10387120")]
		internal static ArgumentException CreateInvalidNameArgumentException(string name, string argumentName)
		{
			return null;
		}

		// Token: 0x06000B82 RID: 2946 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000B82")]
		[Address(RVA = "0x38C350", Offset = "0x38B750", VA = "0x1038C350")]
		static XmlConvert()
		{
		}

		// Token: 0x0400060A RID: 1546
		[Token(Token = "0x400060A")]
		private static XmlCharType xmlCharType;

		// Token: 0x0400060B RID: 1547
		[Token(Token = "0x400060B")]
		internal static char[] crt;

		// Token: 0x0400060C RID: 1548
		[Token(Token = "0x400060C")]
		private static readonly int c_EncodedCharLength;

		// Token: 0x0400060D RID: 1549
		[Token(Token = "0x400060D")]
		private static Regex c_EncodeCharPattern;

		// Token: 0x0400060E RID: 1550
		[Token(Token = "0x400060E")]
		private static Regex c_DecodeCharPattern;

		// Token: 0x0400060F RID: 1551
		[Token(Token = "0x400060F")]
		private static string[] s_allDateTimeFormats;

		// Token: 0x04000610 RID: 1552
		[Token(Token = "0x4000610")]
		internal static readonly char[] WhitespaceChars;
	}
}
