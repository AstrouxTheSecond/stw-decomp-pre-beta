using System;
using System.IO;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000075 RID: 117
	[Token(Token = "0x2000075")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x28C20", Offset = "0x28020")]
	[Attribute(Name = "NullableAttribute", RVA = "0x28C20", Offset = "0x28020")]
	internal static class StringUtils
	{
		// Token: 0x0600025A RID: 602 RVA: 0x00002AA8 File Offset: 0x00000CA8
		[Token(Token = "0x600025A")]
		[Address(RVA = "0x1004040", Offset = "0x1003440", VA = "0x11004040")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		public static bool IsNullOrEmpty([Attribute(Name = "NotNullWhenAttribute", RVA = "0x2A10", Offset = "0x1E10")] string value)
		{
			return default(bool);
		}

		// Token: 0x0600025B RID: 603 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600025B")]
		[Address(RVA = "0x1003B50", Offset = "0x1002F50", VA = "0x11003B50")]
		public static string FormatWith(this string format, IFormatProvider provider, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] object arg0)
		{
			return null;
		}

		// Token: 0x0600025C RID: 604 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600025C")]
		[Address(RVA = "0x1003CE0", Offset = "0x10030E0", VA = "0x11003CE0")]
		public static string FormatWith(this string format, IFormatProvider provider, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] object arg0, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] object arg1)
		{
			return null;
		}

		// Token: 0x0600025D RID: 605 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600025D")]
		[Address(RVA = "0x10039C0", Offset = "0x1002DC0", VA = "0x110039C0")]
		public static string FormatWith(this string format, IFormatProvider provider, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] object arg0, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] object arg1, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] object arg2)
		{
			return null;
		}

		// Token: 0x0600025E RID: 606 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600025E")]
		[Address(RVA = "0x1003E40", Offset = "0x1003240", VA = "0x11003E40")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x113E0", Offset = "0x107E0")]
		public static string FormatWith([Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")] this string format, [Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")] IFormatProvider provider, object arg0, object arg1, object arg2, object arg3)
		{
			return null;
		}

		// Token: 0x0600025F RID: 607 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600025F")]
		[Address(RVA = "0x1003C50", Offset = "0x1003050", VA = "0x11003C50")]
		private static string FormatWith(this string format, IFormatProvider provider, [Attribute(Name = "NullableAttribute", RVA = "0x291D0", Offset = "0x285D0")] params object[] args)
		{
			return null;
		}

		// Token: 0x06000260 RID: 608 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000260")]
		[Address(RVA = "0x1003900", Offset = "0x1002D00", VA = "0x11003900")]
		public static StringWriter CreateStringWriter(int capacity)
		{
			return null;
		}

		// Token: 0x06000261 RID: 609 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000261")]
		[Address(RVA = "0x1004230", Offset = "0x1003630", VA = "0x11004230")]
		public static void ToCharAsUnicode(char c, char[] buffer)
		{
		}

		// Token: 0x06000262 RID: 610 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000262")]
		[Address(RVA = "0x1004050", Offset = "0x1003450", VA = "0x11004050")]
		public static string ToCamelCase(string s)
		{
			return null;
		}

		// Token: 0x06000263 RID: 611 RVA: 0x00002AC0 File Offset: 0x00000CC0
		[Token(Token = "0x6000263")]
		[Address(RVA = "0x1004340", Offset = "0x1003740", VA = "0x11004340")]
		private static char ToLower(char c)
		{
			return '\0';
		}

		// Token: 0x06000264 RID: 612 RVA: 0x00002AD8 File Offset: 0x00000CD8
		[Token(Token = "0x6000264")]
		[Address(RVA = "0x1004020", Offset = "0x1003420", VA = "0x11004020")]
		public static int IndexOf(string s, char c)
		{
			return 0;
		}

		// Token: 0x06000265 RID: 613 RVA: 0x00002AF0 File Offset: 0x00000CF0
		[Token(Token = "0x6000265")]
		[Address(RVA = "0x1003990", Offset = "0x1002D90", VA = "0x11003990")]
		public static bool EndsWith(this string source, char value)
		{
			return default(bool);
		}

		// Token: 0x06000266 RID: 614 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000266")]
		[Address(RVA = "0x10043C0", Offset = "0x10037C0", VA = "0x110043C0")]
		public static string Trim(this string s, int start, int length)
		{
			return null;
		}
	}
}
