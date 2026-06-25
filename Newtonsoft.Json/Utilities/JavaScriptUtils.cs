using System;
using System.IO;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200005E RID: 94
	[Token(Token = "0x200005E")]
	[Attribute(Name = "NullableAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	internal static class JavaScriptUtils
	{
		// Token: 0x060001DE RID: 478 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001DE")]
		[Address(RVA = "0xFFE3B0", Offset = "0xFFD7B0", VA = "0x10FFE3B0")]
		static JavaScriptUtils()
		{
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60001DF")]
		[Address(RVA = "0xFFDB80", Offset = "0xFFCF80", VA = "0x10FFDB80")]
		public static bool[] GetCharEscapeFlags(StringEscapeHandling stringEscapeHandling, char quoteChar)
		{
			return null;
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x000027C0 File Offset: 0x000009C0
		[Token(Token = "0x60001E0")]
		[Address(RVA = "0xFFDC30", Offset = "0xFFD030", VA = "0x10FFDC30")]
		public static bool ShouldEscapeJavaScriptString([Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] string s, bool[] charEscapeFlags)
		{
			return default(bool);
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E1")]
		[Address(RVA = "0xFFDF10", Offset = "0xFFD310", VA = "0x10FFDF10")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		public static void WriteEscapedJavaScriptString([Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")] TextWriter writer, string s, char delimiter, bool appendDelimiters, [Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")] bool[] charEscapeFlags, StringEscapeHandling stringEscapeHandling, IArrayPool<char> bufferPool, ref char[] writeBuffer)
		{
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60001E2")]
		[Address(RVA = "0xFFDC90", Offset = "0xFFD090", VA = "0x10FFDC90")]
		public static string ToEscapedJavaScriptString([Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] string value, char delimiter, bool appendDelimiters, StringEscapeHandling stringEscapeHandling)
		{
			return null;
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x000027D8 File Offset: 0x000009D8
		[Token(Token = "0x60001E3")]
		[Address(RVA = "0xFFDB00", Offset = "0xFFCF00", VA = "0x10FFDB00")]
		private static int FirstCharToEscape(string s, bool[] charEscapeFlags, StringEscapeHandling stringEscapeHandling)
		{
			return 0;
		}

		// Token: 0x0400018F RID: 399
		[Token(Token = "0x400018F")]
		internal static readonly bool[] SingleQuoteCharEscapeFlags;

		// Token: 0x04000190 RID: 400
		[Token(Token = "0x4000190")]
		internal static readonly bool[] DoubleQuoteCharEscapeFlags;

		// Token: 0x04000191 RID: 401
		[Token(Token = "0x4000191")]
		internal static readonly bool[] HtmlCharEscapeFlags;
	}
}
