using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Globalization
{
	// Token: 0x020002C0 RID: 704
	[Token(Token = "0x20002C0")]
	internal class DateTimeFormatInfoScanner
	{
		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06001927 RID: 6439 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000326")]
		private static Dictionary<string, string> KnownWords
		{
			[Token(Token = "0x6001927")]
			[Address(RVA = "0xA70950", Offset = "0xA6FD50", VA = "0x10A70950")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001928 RID: 6440 RVA: 0x00010B30 File Offset: 0x0000ED30
		[Token(Token = "0x6001928")]
		[Address(RVA = "0xA70840", Offset = "0xA6FC40", VA = "0x10A70840")]
		internal static int SkipWhiteSpacesAndNonLetter(string pattern, int currentIndex)
		{
			return 0;
		}

		// Token: 0x06001929 RID: 6441 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001929")]
		[Address(RVA = "0xA6FA20", Offset = "0xA6EE20", VA = "0x10A6FA20")]
		internal void AddDateWordOrPostfix(string formatPostfix, string str)
		{
		}

		// Token: 0x0600192A RID: 6442 RVA: 0x00010B48 File Offset: 0x0000ED48
		[Token(Token = "0x600192A")]
		[Address(RVA = "0xA6FBC0", Offset = "0xA6EFC0", VA = "0x10A6FBC0")]
		internal int AddDateWords(string pattern, int index, string formatPostfix)
		{
			return 0;
		}

		// Token: 0x0600192B RID: 6443 RVA: 0x00010B60 File Offset: 0x0000ED60
		[Token(Token = "0x600192B")]
		[Address(RVA = "0xA707F0", Offset = "0xA6FBF0", VA = "0x10A707F0")]
		internal static int ScanRepeatChar(string pattern, char ch, int index, out int count)
		{
			return 0;
		}

		// Token: 0x0600192C RID: 6444 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600192C")]
		[Address(RVA = "0xA6FDB0", Offset = "0xA6F1B0", VA = "0x10A6FDB0")]
		internal void AddIgnorableSymbols(string text)
		{
		}

		// Token: 0x0600192D RID: 6445 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600192D")]
		[Address(RVA = "0xA705F0", Offset = "0xA6F9F0", VA = "0x10A705F0")]
		internal void ScanDateWord(string pattern)
		{
		}

		// Token: 0x0600192E RID: 6446 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600192E")]
		[Address(RVA = "0xA701D0", Offset = "0xA6F5D0", VA = "0x10A701D0")]
		internal string[] GetDateWordsOfDTFI(DateTimeFormatInfo dtfi)
		{
			return null;
		}

		// Token: 0x0600192F RID: 6447 RVA: 0x00010B78 File Offset: 0x0000ED78
		[Token(Token = "0x600192F")]
		[Address(RVA = "0xA704B0", Offset = "0xA6F8B0", VA = "0x10A704B0")]
		internal static FORMATFLAGS GetFormatFlagGenitiveMonth(string[] monthNames, string[] genitveMonthNames, string[] abbrevMonthNames, string[] genetiveAbbrevMonthNames)
		{
			return FORMATFLAGS.None;
		}

		// Token: 0x06001930 RID: 6448 RVA: 0x00010B90 File Offset: 0x0000ED90
		[Token(Token = "0x6001930")]
		[Address(RVA = "0xA70540", Offset = "0xA6F940", VA = "0x10A70540")]
		internal static FORMATFLAGS GetFormatFlagUseSpaceInMonthNames(string[] monthNames, string[] genitveMonthNames, string[] abbrevMonthNames, string[] genetiveAbbrevMonthNames)
		{
			return FORMATFLAGS.None;
		}

		// Token: 0x06001931 RID: 6449 RVA: 0x00010BA8 File Offset: 0x0000EDA8
		[Token(Token = "0x6001931")]
		[Address(RVA = "0xA70510", Offset = "0xA6F910", VA = "0x10A70510")]
		internal static FORMATFLAGS GetFormatFlagUseSpaceInDayNames(string[] dayNames, string[] abbrevDayNames)
		{
			return FORMATFLAGS.None;
		}

		// Token: 0x06001932 RID: 6450 RVA: 0x00010BC0 File Offset: 0x0000EDC0
		[Token(Token = "0x6001932")]
		[Address(RVA = "0xA704F0", Offset = "0xA6F8F0", VA = "0x10A704F0")]
		internal static FORMATFLAGS GetFormatFlagUseHebrewCalendar(int calID)
		{
			return FORMATFLAGS.None;
		}

		// Token: 0x06001933 RID: 6451 RVA: 0x00010BD8 File Offset: 0x0000EDD8
		[Token(Token = "0x6001933")]
		[Address(RVA = "0xA70140", Offset = "0xA6F540", VA = "0x10A70140")]
		private static bool EqualStringArrays(string[] array1, string[] array2)
		{
			return default(bool);
		}

		// Token: 0x06001934 RID: 6452 RVA: 0x00010BF0 File Offset: 0x0000EDF0
		[Token(Token = "0x6001934")]
		[Address(RVA = "0xA70090", Offset = "0xA6F490", VA = "0x10A70090")]
		private static bool ArrayElementsHaveSpace(string[] array)
		{
			return default(bool);
		}

		// Token: 0x06001935 RID: 6453 RVA: 0x00010C08 File Offset: 0x0000EE08
		[Token(Token = "0x6001935")]
		[Address(RVA = "0xA6FE50", Offset = "0xA6F250", VA = "0x10A6FE50")]
		private static bool ArrayElementsBeginWithDigit(string[] array)
		{
			return default(bool);
		}

		// Token: 0x06001936 RID: 6454 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001936")]
		[Address(RVA = "0xA708F0", Offset = "0xA6FCF0", VA = "0x10A708F0")]
		public DateTimeFormatInfoScanner()
		{
		}

		// Token: 0x04000DA7 RID: 3495
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000DA7")]
		internal List<string> m_dateWords;

		// Token: 0x04000DA8 RID: 3496
		[Token(Token = "0x4000DA8")]
		private static Dictionary<string, string> s_knownWords;

		// Token: 0x04000DA9 RID: 3497
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000DA9")]
		private DateTimeFormatInfoScanner.FoundDatePattern m_ymdFlags;

		// Token: 0x020002C1 RID: 705
		[Token(Token = "0x20002C1")]
		private enum FoundDatePattern
		{
			// Token: 0x04000DAB RID: 3499
			[Token(Token = "0x4000DAB")]
			None,
			// Token: 0x04000DAC RID: 3500
			[Token(Token = "0x4000DAC")]
			FoundYearPatternFlag,
			// Token: 0x04000DAD RID: 3501
			[Token(Token = "0x4000DAD")]
			FoundMonthPatternFlag,
			// Token: 0x04000DAE RID: 3502
			[Token(Token = "0x4000DAE")]
			FoundDayPatternFlag = 4,
			// Token: 0x04000DAF RID: 3503
			[Token(Token = "0x4000DAF")]
			FoundYMDPatternFlag = 7
		}
	}
}
