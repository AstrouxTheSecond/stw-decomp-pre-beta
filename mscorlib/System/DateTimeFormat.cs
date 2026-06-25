using System;
using System.Globalization;
using System.Text;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x020000E6 RID: 230
	[Token(Token = "0x20000E6")]
	internal static class DateTimeFormat
	{
		// Token: 0x0600083D RID: 2109 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600083D")]
		[Address(RVA = "0xB2A380", Offset = "0xB29780", VA = "0x10B2A380")]
		internal static void FormatDigits(StringBuilder outputBuffer, int value, int len)
		{
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600083E")]
		[Address(RVA = "0xB2A3E0", Offset = "0xB297E0", VA = "0x10B2A3E0")]
		internal static void FormatDigits(StringBuilder outputBuffer, int value, int len, bool overrideLengthLimit)
		{
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600083F")]
		[Address(RVA = "0xB2AAA0", Offset = "0xB29EA0", VA = "0x10B2AAA0")]
		private static void HebrewFormatDigits(StringBuilder outputBuffer, int digits)
		{
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x00007848 File Offset: 0x00005A48
		[Token(Token = "0x6000840")]
		[Address(RVA = "0xB2ADB0", Offset = "0xB2A1B0", VA = "0x10B2ADB0")]
		internal static int ParseRepeatPattern(string format, int pos, char patternChar)
		{
			return 0;
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000841")]
		[Address(RVA = "0xB2A350", Offset = "0xB29750", VA = "0x10B2A350")]
		private static string FormatDayOfWeek(int dayOfWeek, int repeat, DateTimeFormatInfo dtfi)
		{
			return null;
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000842")]
		[Address(RVA = "0xB2A540", Offset = "0xB29940", VA = "0x10B2A540")]
		private static string FormatMonth(int month, int repeatCount, DateTimeFormatInfo dtfi)
		{
			return null;
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000843")]
		[Address(RVA = "0xB2A4A0", Offset = "0xB298A0", VA = "0x10B2A4A0")]
		private static string FormatHebrewMonthName(DateTime time, int month, int repeatCount, DateTimeFormatInfo dtfi)
		{
			return null;
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x00007860 File Offset: 0x00005A60
		[Token(Token = "0x6000844")]
		[Address(RVA = "0xB2AC30", Offset = "0xB2A030", VA = "0x10B2AC30")]
		internal static int ParseQuoteString(string format, int pos, StringBuilder result)
		{
			return 0;
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x00007878 File Offset: 0x00005A78
		[Token(Token = "0x6000845")]
		[Address(RVA = "0xB2ABF0", Offset = "0xB29FF0", VA = "0x10B2ABF0")]
		internal static int ParseNextChar(string format, int pos)
		{
			return 0;
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x00007890 File Offset: 0x00005A90
		[Token(Token = "0x6000846")]
		[Address(RVA = "0xB2AB10", Offset = "0xB29F10", VA = "0x10B2AB10")]
		private static bool IsUseGenitiveForm(string format, int index, int tokenLen, char patternToMatch)
		{
			return default(bool);
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000847")]
		[Address(RVA = "0xB29320", Offset = "0xB28720", VA = "0x10B29320")]
		private static string FormatCustomized(DateTime dateTime, string format, DateTimeFormatInfo dtfi, TimeSpan offset)
		{
			return null;
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000848")]
		[Address(RVA = "0xB28FF0", Offset = "0xB283F0", VA = "0x10B28FF0")]
		private static void FormatCustomizedTimeZone(DateTime dateTime, TimeSpan offset, string format, int tokenLen, bool timeOnly, StringBuilder result)
		{
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000849")]
		[Address(RVA = "0xB28E10", Offset = "0xB28210", VA = "0x10B28E10")]
		private static void FormatCustomizedRoundripTimeZone(DateTime dateTime, TimeSpan offset, StringBuilder result)
		{
		}

		// Token: 0x0600084A RID: 2122 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600084A")]
		[Address(RVA = "0xB2A7F0", Offset = "0xB29BF0", VA = "0x10B2A7F0")]
		internal static string GetRealFormat(string format, DateTimeFormatInfo dtfi)
		{
			return null;
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600084B")]
		[Address(RVA = "0xB289E0", Offset = "0xB27DE0", VA = "0x10B289E0")]
		private static string ExpandPredefinedFormat(string format, ref DateTime dateTime, ref DateTimeFormatInfo dtfi, ref TimeSpan offset)
		{
			return null;
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600084C")]
		[Address(RVA = "0xB2A570", Offset = "0xB29970", VA = "0x10B2A570")]
		internal static string Format(DateTime dateTime, string format, DateTimeFormatInfo dtfi)
		{
			return null;
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600084D")]
		[Address(RVA = "0xB2A5E0", Offset = "0xB299E0", VA = "0x10B2A5E0")]
		internal static string Format(DateTime dateTime, string format, DateTimeFormatInfo dtfi, TimeSpan offset)
		{
			return null;
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600084E")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		internal static void InvalidFormatForLocal(string format, DateTime dateTime)
		{
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600084F")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		internal static void InvalidFormatForUtc(string format, DateTime dateTime)
		{
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000850")]
		[Address(RVA = "0xB2AE10", Offset = "0xB2A210", VA = "0x10B2AE10")]
		static DateTimeFormat()
		{
		}

		// Token: 0x0400035B RID: 859
		[Token(Token = "0x400035B")]
		internal static readonly TimeSpan NullOffset;

		// Token: 0x0400035C RID: 860
		[Token(Token = "0x400035C")]
		internal static char[] allStandardFormats;

		// Token: 0x0400035D RID: 861
		[Token(Token = "0x400035D")]
		internal static string[] fixedNumberFormats;
	}
}
