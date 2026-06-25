using System;
using System.Globalization;
using System.IO;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000043 RID: 67
	[Token(Token = "0x2000043")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x1D920", Offset = "0x1CD20")]
	[Attribute(Name = "NullableAttribute", RVA = "0x1D920", Offset = "0x1CD20")]
	internal static class DateTimeUtils
	{
		// Token: 0x06000143 RID: 323 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000143")]
		[Address(RVA = "0x43B080", Offset = "0x43A480", VA = "0x1043B080")]
		static DateTimeUtils()
		{
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00002508 File Offset: 0x00000708
		[Token(Token = "0x6000144")]
		[Address(RVA = "0x43A380", Offset = "0x439780", VA = "0x1043A380")]
		public static TimeSpan GetUtcOffset(this DateTime d)
		{
			return default(TimeSpan);
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00002520 File Offset: 0x00000720
		[Token(Token = "0x6000145")]
		[Address(RVA = "0x43A020", Offset = "0x439420", VA = "0x1043A020")]
		internal static DateTime EnsureDateTime(DateTime value, DateTimeZoneHandling timeZone)
		{
			return default(DateTime);
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00002538 File Offset: 0x00000738
		[Token(Token = "0x6000146")]
		[Address(RVA = "0x3885B0", Offset = "0x3879B0", VA = "0x103885B0")]
		private static DateTime SwitchToLocalTime(DateTime value)
		{
			return default(DateTime);
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00002550 File Offset: 0x00000750
		[Token(Token = "0x6000147")]
		[Address(RVA = "0x388620", Offset = "0x387A20", VA = "0x10388620")]
		private static DateTime SwitchToUtcTime(DateTime value)
		{
			return default(DateTime);
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00002568 File Offset: 0x00000768
		[Token(Token = "0x6000148")]
		[Address(RVA = "0x43A3B0", Offset = "0x4397B0", VA = "0x1043A3B0")]
		private static long ToUniversalTicks(DateTime dateTime, TimeSpan offset)
		{
			return 0L;
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00002580 File Offset: 0x00000780
		[Token(Token = "0x6000149")]
		[Address(RVA = "0x439DC0", Offset = "0x4391C0", VA = "0x10439DC0")]
		internal static long ConvertDateTimeToJavaScriptTicks(DateTime dateTime, TimeSpan offset)
		{
			return 0L;
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00002598 File Offset: 0x00000798
		[Token(Token = "0x600014A")]
		[Address(RVA = "0x43A4D0", Offset = "0x4398D0", VA = "0x1043A4D0")]
		private static long UniversalTicksToJavaScriptTicks(long universalTicks)
		{
			return 0L;
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600014B")]
		[Address(RVA = "0x43ACD0", Offset = "0x43A0D0", VA = "0x1043ACD0")]
		internal static void WriteDateTimeString(TextWriter writer, DateTime value, DateFormatHandling format, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] string formatString, CultureInfo culture)
		{
		}

		// Token: 0x0600014C RID: 332 RVA: 0x000025B0 File Offset: 0x000007B0
		[Token(Token = "0x600014C")]
		[Address(RVA = "0x43A7F0", Offset = "0x439BF0", VA = "0x1043A7F0")]
		internal static int WriteDateTimeString(char[] chars, int start, DateTime value, TimeSpan? offset, DateTimeKind kind, DateFormatHandling format)
		{
			return 0;
		}

		// Token: 0x0600014D RID: 333 RVA: 0x000025C8 File Offset: 0x000007C8
		[Token(Token = "0x600014D")]
		[Address(RVA = "0x43ADD0", Offset = "0x43A1D0", VA = "0x1043ADD0")]
		internal static int WriteDefaultIsoDate(char[] chars, int start, DateTime dt)
		{
			return 0;
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600014E")]
		[Address(RVA = "0x439F90", Offset = "0x439390", VA = "0x10439F90")]
		private static void CopyIntToCharArray(char[] chars, int start, int value, int digits)
		{
		}

		// Token: 0x0600014F RID: 335 RVA: 0x000025E0 File Offset: 0x000007E0
		[Token(Token = "0x600014F")]
		[Address(RVA = "0x43A680", Offset = "0x439A80", VA = "0x1043A680")]
		internal static int WriteDateTimeOffset(char[] chars, int start, TimeSpan offset, DateFormatHandling format)
		{
			return 0;
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000150")]
		[Address(RVA = "0x43A540", Offset = "0x439940", VA = "0x1043A540")]
		internal static void WriteDateTimeOffsetString(TextWriter writer, DateTimeOffset value, DateFormatHandling format, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] string formatString, CultureInfo culture)
		{
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000151")]
		[Address(RVA = "0x43A1F0", Offset = "0x4395F0", VA = "0x1043A1F0")]
		private static void GetDateValues(DateTime td, out int year, out int month, out int day)
		{
		}

		// Token: 0x04000151 RID: 337
		[Token(Token = "0x4000151")]
		internal static readonly long InitialJavaScriptDateTicks;

		// Token: 0x04000152 RID: 338
		[Token(Token = "0x4000152")]
		private static readonly int[] DaysToMonth365;

		// Token: 0x04000153 RID: 339
		[Token(Token = "0x4000153")]
		private static readonly int[] DaysToMonth366;
	}
}
