using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x02000081 RID: 129
	[Token(Token = "0x2000081")]
	internal static class UriHelper
	{
		// Token: 0x0600026A RID: 618 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600026A")]
		[Address(RVA = "0xD45F60", Offset = "0xD45360", VA = "0x10D45F60")]
		internal static char[] EscapeString(string input, int start, int end, char[] dest, ref int destPos, bool isUriString, char force1, char force2, char rsvd)
		{
			return null;
		}

		// Token: 0x0600026B RID: 619 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600026B")]
		[Address(RVA = "0xD45D70", Offset = "0xD45170", VA = "0x10D45D70")]
		private unsafe static char[] EnsureDestinationSize(char* pStr, char[] dest, int currentInputPos, short charsToAdd, short minReallocateChars, ref int destPos, int prevInputPos)
		{
			return null;
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600026C")]
		[Address(RVA = "0xD46BB0", Offset = "0xD45FB0", VA = "0x10D46BB0")]
		internal static char[] UnescapeString(string input, int start, int end, char[] dest, ref int destPosition, char rsvd1, char rsvd2, char rsvd3, UnescapeMode unescapeMode, UriParser syntax, bool isQuery)
		{
			return null;
		}

		// Token: 0x0600026D RID: 621 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600026D")]
		[Address(RVA = "0xD46C30", Offset = "0xD46030", VA = "0x10D46C30")]
		internal unsafe static char[] UnescapeString(char* pStr, int start, int end, char[] dest, ref int destPosition, char rsvd1, char rsvd2, char rsvd3, UnescapeMode unescapeMode, UriParser syntax, bool isQuery)
		{
			return null;
		}

		// Token: 0x0600026E RID: 622 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600026E")]
		[Address(RVA = "0xD46820", Offset = "0xD45C20", VA = "0x10D46820")]
		internal unsafe static void MatchUTF8Sequence(char* pDest, char[] dest, ref int destOffset, char[] unescapedChars, int charCount, byte[] bytes, int byteCount, bool isQuery, bool iriParsing)
		{
		}

		// Token: 0x0600026F RID: 623 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600026F")]
		[Address(RVA = "0xD45E40", Offset = "0xD45240", VA = "0x10D45E40")]
		internal static void EscapeAsciiChar(char ch, char[] to, ref int pos)
		{
		}

		// Token: 0x06000270 RID: 624 RVA: 0x00002D30 File Offset: 0x00000F30
		[Token(Token = "0x6000270")]
		[Address(RVA = "0xD46470", Offset = "0xD45870", VA = "0x10D46470")]
		internal static char EscapedAscii(char digit, char next)
		{
			return '\0';
		}

		// Token: 0x06000271 RID: 625 RVA: 0x00002D48 File Offset: 0x00000F48
		[Token(Token = "0x6000271")]
		[Address(RVA = "0xD465A0", Offset = "0xD459A0", VA = "0x10D465A0")]
		internal static bool IsNotSafeForUnescape(char ch)
		{
			return default(bool);
		}

		// Token: 0x06000272 RID: 626 RVA: 0x00002D60 File Offset: 0x00000F60
		[Token(Token = "0x6000272")]
		[Address(RVA = "0xD46600", Offset = "0xD45A00", VA = "0x10D46600")]
		private static bool IsReservedUnreservedOrHash(char c)
		{
			return default(bool);
		}

		// Token: 0x06000273 RID: 627 RVA: 0x00002D78 File Offset: 0x00000F78
		[Token(Token = "0x6000273")]
		[Address(RVA = "0xD46710", Offset = "0xD45B10", VA = "0x10D46710")]
		internal static bool IsUnreserved(char c)
		{
			return default(bool);
		}

		// Token: 0x06000274 RID: 628 RVA: 0x00002D90 File Offset: 0x00000F90
		[Token(Token = "0x6000274")]
		[Address(RVA = "0xD46520", Offset = "0xD45920", VA = "0x10D46520")]
		internal static bool Is3986Unreserved(char c)
		{
			return default(bool);
		}

		// Token: 0x06000275 RID: 629 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000275")]
		[Address(RVA = "0xD47480", Offset = "0xD46880", VA = "0x10D47480")]
		static UriHelper()
		{
		}

		// Token: 0x040001E2 RID: 482
		[Token(Token = "0x40001E2")]
		private static readonly char[] HexUpperChars;
	}
}
