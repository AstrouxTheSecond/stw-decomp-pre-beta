using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x020000EC RID: 236
	[Token(Token = "0x20000EC")]
	internal struct __DTString
	{
		// Token: 0x0600089F RID: 2207 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600089F")]
		[Address(RVA = "0xFFD330", Offset = "0xFFC730", VA = "0x10FFD330")]
		internal __DTString(string str, DateTimeFormatInfo dtfi, bool checkDigitToken)
		{
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008A0")]
		[Address(RVA = "0xFFD3C0", Offset = "0xFFC7C0", VA = "0x10FFD3C0")]
		internal __DTString(string str, DateTimeFormatInfo dtfi)
		{
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060008A1 RID: 2209 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170000B9")]
		internal CompareInfo CompareInfo
		{
			[Token(Token = "0x60008A1")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x00007F20 File Offset: 0x00006120
		[Token(Token = "0x60008A2")]
		[Address(RVA = "0xFFC460", Offset = "0xFFB860", VA = "0x10FFC460")]
		internal bool GetNext()
		{
			return default(bool);
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x00007F38 File Offset: 0x00006138
		[Token(Token = "0x60008A3")]
		[Address(RVA = "0xFFC320", Offset = "0xFFB720", VA = "0x10FFC320")]
		internal bool AtEnd()
		{
			return default(bool);
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x00007F50 File Offset: 0x00006150
		[Token(Token = "0x60008A4")]
		[Address(RVA = "0xFFC2E0", Offset = "0xFFB6E0", VA = "0x10FFC2E0")]
		internal bool Advance(int count)
		{
			return default(bool);
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008A5")]
		[Address(RVA = "0xFFC4A0", Offset = "0xFFB8A0", VA = "0x10FFC4A0")]
		internal void GetRegularToken(out TokenType tokenType, out int tokenValue, DateTimeFormatInfo dtfi)
		{
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x00007F68 File Offset: 0x00006168
		[Token(Token = "0x60008A6")]
		[Address(RVA = "0xFFC770", Offset = "0xFFBB70", VA = "0x10FFC770")]
		internal TokenType GetSeparatorToken(DateTimeFormatInfo dtfi, out int indexBeforeSeparator, out char charBeforeSeparator)
		{
			return (TokenType)0;
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x00007F80 File Offset: 0x00006180
		[Token(Token = "0x60008A7")]
		[Address(RVA = "0xFFCA70", Offset = "0xFFBE70", VA = "0x10FFCA70")]
		internal bool MatchSpecifiedWord(string target)
		{
			return default(bool);
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x00007F98 File Offset: 0x00006198
		[Token(Token = "0x60008A8")]
		[Address(RVA = "0xFFCA10", Offset = "0xFFBE10", VA = "0x10FFCA10")]
		internal bool MatchSpecifiedWord(string target, int endIndex)
		{
			return default(bool);
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x00007FB0 File Offset: 0x000061B0
		[Token(Token = "0x60008A9")]
		[Address(RVA = "0xFFCAD0", Offset = "0xFFBED0", VA = "0x10FFCAD0")]
		internal bool MatchSpecifiedWords(string target, bool checkWordBoundary, ref int matchLength)
		{
			return default(bool);
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x00007FC8 File Offset: 0x000061C8
		[Token(Token = "0x60008AA")]
		[Address(RVA = "0xFFCDC0", Offset = "0xFFC1C0", VA = "0x10FFCDC0")]
		internal bool Match(string str)
		{
			return default(bool);
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x00007FE0 File Offset: 0x000061E0
		[Token(Token = "0x60008AB")]
		[Address(RVA = "0xFFCE40", Offset = "0xFFC240", VA = "0x10FFCE40")]
		internal bool Match(char ch)
		{
			return default(bool);
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x00007FF8 File Offset: 0x000061F8
		[Token(Token = "0x60008AC")]
		[Address(RVA = "0xFFC970", Offset = "0xFFBD70", VA = "0x10FFC970")]
		internal int MatchLongestWords(string[] words, ref int maxMatchStrLen)
		{
			return 0;
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x00008010 File Offset: 0x00006210
		[Token(Token = "0x60008AD")]
		[Address(RVA = "0xFFC700", Offset = "0xFFBB00", VA = "0x10FFC700")]
		internal int GetRepeatCount()
		{
			return 0;
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x00008028 File Offset: 0x00006228
		[Token(Token = "0x60008AE")]
		[Address(RVA = "0xFFC3E0", Offset = "0xFFB7E0", VA = "0x10FFC3E0")]
		internal bool GetNextDigit()
		{
			return default(bool);
		}

		// Token: 0x060008AF RID: 2223 RVA: 0x00008040 File Offset: 0x00006240
		[Token(Token = "0x60008AF")]
		[Address(RVA = "0xFFC380", Offset = "0xFFB780", VA = "0x10FFC380")]
		internal char GetChar()
		{
			return '\0';
		}

		// Token: 0x060008B0 RID: 2224 RVA: 0x00008058 File Offset: 0x00006258
		[Token(Token = "0x60008B0")]
		[Address(RVA = "0xFFC3B0", Offset = "0xFFB7B0", VA = "0x10FFC3B0")]
		internal int GetDigit()
		{
			return 0;
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008B1")]
		[Address(RVA = "0xFFD170", Offset = "0xFFC570", VA = "0x10FFD170")]
		internal void SkipWhiteSpaces()
		{
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x00008070 File Offset: 0x00006270
		[Token(Token = "0x60008B2")]
		[Address(RVA = "0xFFD0A0", Offset = "0xFFC4A0", VA = "0x10FFD0A0")]
		internal bool SkipWhiteSpaceCurrent()
		{
			return default(bool);
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008B3")]
		[Address(RVA = "0xFFD200", Offset = "0xFFC600", VA = "0x10FFD200")]
		internal void TrimTail()
		{
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008B4")]
		[Address(RVA = "0xFFCF70", Offset = "0xFFC370", VA = "0x10FFCF70")]
		internal void RemoveTrailingInQuoteSpaces()
		{
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008B5")]
		[Address(RVA = "0xFFCE90", Offset = "0xFFC290", VA = "0x10FFCE90")]
		internal void RemoveLeadingInQuoteSpaces()
		{
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x00008088 File Offset: 0x00006288
		[Token(Token = "0x60008B6")]
		[Address(RVA = "0xFFC850", Offset = "0xFFBC50", VA = "0x10FFC850")]
		internal DTSubString GetSubString()
		{
			return default(DTSubString);
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008B7")]
		[Address(RVA = "0xFFC340", Offset = "0xFFB740", VA = "0x10FFC340")]
		internal void ConsumeSubString(DTSubString sub)
		{
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60008B8")]
		[Address(RVA = "0xFFD2B0", Offset = "0xFFC6B0", VA = "0x10FFD2B0")]
		static __DTString()
		{
		}

		// Token: 0x040003A2 RID: 930
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40003A2")]
		internal string Value;

		// Token: 0x040003A3 RID: 931
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40003A3")]
		internal int Index;

		// Token: 0x040003A4 RID: 932
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40003A4")]
		internal int len;

		// Token: 0x040003A5 RID: 933
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40003A5")]
		internal char m_current;

		// Token: 0x040003A6 RID: 934
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40003A6")]
		private CompareInfo m_info;

		// Token: 0x040003A7 RID: 935
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40003A7")]
		private bool m_checkDigitToken;

		// Token: 0x040003A8 RID: 936
		[Token(Token = "0x40003A8")]
		private static char[] WhiteSpaceChecks;
	}
}
