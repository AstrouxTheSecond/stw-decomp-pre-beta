using System;
using System.Globalization;
using System.Text;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x020000E7 RID: 231
	[Token(Token = "0x20000E7")]
	internal static class DateTimeParse
	{
		// Token: 0x06000851 RID: 2129 RVA: 0x000078A8 File Offset: 0x00005AA8
		[Token(Token = "0x6000851")]
		[Address(RVA = "0xB32D70", Offset = "0xB32170", VA = "0x10B32D70")]
		internal static DateTime ParseExact(string s, string format, DateTimeFormatInfo dtfi, DateTimeStyles style)
		{
			return default(DateTime);
		}

		// Token: 0x06000852 RID: 2130 RVA: 0x000078C0 File Offset: 0x00005AC0
		[Token(Token = "0x6000852")]
		[Address(RVA = "0xB34F60", Offset = "0xB34360", VA = "0x10B34F60")]
		internal static bool TryParseExact(string s, string format, DateTimeFormatInfo dtfi, DateTimeStyles style, ref DateTimeResult result)
		{
			return default(bool);
		}

		// Token: 0x06000853 RID: 2131 RVA: 0x000078D8 File Offset: 0x00005AD8
		[Token(Token = "0x6000853")]
		[Address(RVA = "0xB32C70", Offset = "0xB32070", VA = "0x10B32C70")]
		internal static DateTime ParseExactMultiple(string s, string[] formats, DateTimeFormatInfo dtfi, DateTimeStyles style)
		{
			return default(DateTime);
		}

		// Token: 0x06000854 RID: 2132 RVA: 0x000078F0 File Offset: 0x00005AF0
		[Token(Token = "0x6000854")]
		[Address(RVA = "0xB34D20", Offset = "0xB34120", VA = "0x10B34D20")]
		internal static bool TryParseExactMultiple(string s, string[] formats, DateTimeFormatInfo dtfi, DateTimeStyles style, ref DateTimeResult result)
		{
			return default(bool);
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x00007908 File Offset: 0x00005B08
		[Token(Token = "0x6000855")]
		[Address(RVA = "0xB31470", Offset = "0xB30870", VA = "0x10B31470")]
		private static bool MatchWord(ref __DTString str, string target)
		{
			return default(bool);
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x00007920 File Offset: 0x00005B20
		[Token(Token = "0x6000856")]
		[Address(RVA = "0xB2FA40", Offset = "0xB2EE40", VA = "0x10B2FA40")]
		private static bool GetTimeZoneName(ref __DTString str)
		{
			return default(bool);
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x00007938 File Offset: 0x00005B38
		[Token(Token = "0x6000857")]
		[Address(RVA = "0xB2FF10", Offset = "0xB2F310", VA = "0x10B2FF10")]
		internal static bool IsDigit(char ch)
		{
			return default(bool);
		}

		// Token: 0x06000858 RID: 2136 RVA: 0x00007950 File Offset: 0x00005B50
		[Token(Token = "0x6000858")]
		[Address(RVA = "0xB33040", Offset = "0xB32440", VA = "0x10B33040")]
		private static bool ParseFraction(ref __DTString str, out double result)
		{
			return default(bool);
		}

		// Token: 0x06000859 RID: 2137 RVA: 0x00007968 File Offset: 0x00005B68
		[Token(Token = "0x6000859")]
		[Address(RVA = "0xB338E0", Offset = "0xB32CE0", VA = "0x10B338E0")]
		private static bool ParseTimeZone(ref __DTString str, ref TimeSpan result)
		{
			return default(bool);
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x00007980 File Offset: 0x00005B80
		[Token(Token = "0x600085A")]
		[Address(RVA = "0xB2FDE0", Offset = "0xB2F1E0", VA = "0x10B2FDE0")]
		private static bool HandleTimeZone(ref __DTString str, ref DateTimeResult result)
		{
			return default(bool);
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x00007998 File Offset: 0x00005B98
		[Token(Token = "0x600085B")]
		[Address(RVA = "0xB2FF30", Offset = "0xB2F330", VA = "0x10B2FF30")]
		private static bool Lex(DateTimeParse.DS dps, ref __DTString str, ref DateTimeToken dtok, ref DateTimeRawInfo raw, ref DateTimeResult result, ref DateTimeFormatInfo dtfi, DateTimeStyles styles)
		{
			return default(bool);
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x000079B0 File Offset: 0x00005BB0
		[Token(Token = "0x600085C")]
		[Address(RVA = "0xB359A0", Offset = "0xB34DA0", VA = "0x10B359A0")]
		private static bool VerifyValidPunctuation(ref __DTString str)
		{
			return default(bool);
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x000079C8 File Offset: 0x00005BC8
		[Token(Token = "0x600085D")]
		[Address(RVA = "0xB2FAD0", Offset = "0xB2EED0", VA = "0x10B2FAD0")]
		private static bool GetYearMonthDayOrder(string datePattern, DateTimeFormatInfo dtfi, out int order)
		{
			return default(bool);
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x000079E0 File Offset: 0x00005BE0
		[Token(Token = "0x600085E")]
		[Address(RVA = "0xB2FCA0", Offset = "0xB2F0A0", VA = "0x10B2FCA0")]
		private static bool GetYearMonthOrder(string pattern, DateTimeFormatInfo dtfi, out int order)
		{
			return default(bool);
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x000079F8 File Offset: 0x00005BF8
		[Token(Token = "0x600085F")]
		[Address(RVA = "0xB2F7A0", Offset = "0xB2EBA0", VA = "0x10B2F7A0")]
		private static bool GetMonthDayOrder(string pattern, DateTimeFormatInfo dtfi, out int order)
		{
			return default(bool);
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x00007A10 File Offset: 0x00005C10
		[Token(Token = "0x6000860")]
		[Address(RVA = "0xB34C20", Offset = "0xB34020", VA = "0x10B34C20")]
		private static bool TryAdjustYear(ref DateTimeResult result, int year, out int adjustedYear)
		{
			return default(bool);
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x00007A28 File Offset: 0x00005C28
		[Token(Token = "0x6000861")]
		[Address(RVA = "0xB34BC0", Offset = "0xB33FC0", VA = "0x10B34BC0")]
		private static bool SetDateYMD(ref DateTimeResult result, int year, int month, int day)
		{
			return default(bool);
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x00007A40 File Offset: 0x00005C40
		[Token(Token = "0x6000862")]
		[Address(RVA = "0xB34AA0", Offset = "0xB33EA0", VA = "0x10B34AA0")]
		private static bool SetDateMDY(ref DateTimeResult result, int month, int day, int year)
		{
			return default(bool);
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x00007A58 File Offset: 0x00005C58
		[Token(Token = "0x6000863")]
		[Address(RVA = "0xB34A10", Offset = "0xB33E10", VA = "0x10B34A10")]
		private static bool SetDateDMY(ref DateTimeResult result, int day, int month, int year)
		{
			return default(bool);
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x00007A70 File Offset: 0x00005C70
		[Token(Token = "0x6000864")]
		[Address(RVA = "0xB34B30", Offset = "0xB33F30", VA = "0x10B34B30")]
		private static bool SetDateYDM(ref DateTimeResult result, int year, int day, int month)
		{
			return default(bool);
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000865")]
		[Address(RVA = "0xB2F5F0", Offset = "0xB2E9F0", VA = "0x10B2F5F0")]
		private static void GetDefaultYear(ref DateTimeResult result, ref DateTimeStyles styles)
		{
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x00007A88 File Offset: 0x00005C88
		[Token(Token = "0x6000866")]
		[Address(RVA = "0xB2F030", Offset = "0xB2E430", VA = "0x10B2F030")]
		private static bool GetDayOfNN(ref DateTimeResult result, ref DateTimeStyles styles, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi)
		{
			return default(bool);
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x00007AA0 File Offset: 0x00005CA0
		[Token(Token = "0x6000867")]
		[Address(RVA = "0xB2EA90", Offset = "0xB2DE90", VA = "0x10B2EA90")]
		private static bool GetDayOfNNN(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi)
		{
			return default(bool);
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x00007AB8 File Offset: 0x00005CB8
		[Token(Token = "0x6000868")]
		[Address(RVA = "0xB2E650", Offset = "0xB2DA50", VA = "0x10B2E650")]
		private static bool GetDayOfMN(ref DateTimeResult result, ref DateTimeStyles styles, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi)
		{
			return default(bool);
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x00007AD0 File Offset: 0x00005CD0
		[Token(Token = "0x6000869")]
		[Address(RVA = "0xB2F680", Offset = "0xB2EA80", VA = "0x10B2F680")]
		private static bool GetHebrewDayOfNM(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi)
		{
			return default(bool);
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x00007AE8 File Offset: 0x00005CE8
		[Token(Token = "0x600086A")]
		[Address(RVA = "0xB2E870", Offset = "0xB2DC70", VA = "0x10B2E870")]
		private static bool GetDayOfNM(ref DateTimeResult result, ref DateTimeStyles styles, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi)
		{
			return default(bool);
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x00007B00 File Offset: 0x00005D00
		[Token(Token = "0x600086B")]
		[Address(RVA = "0xB2E2D0", Offset = "0xB2D6D0", VA = "0x10B2E2D0")]
		private static bool GetDayOfMNN(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi)
		{
			return default(bool);
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x00007B18 File Offset: 0x00005D18
		[Token(Token = "0x600086C")]
		[Address(RVA = "0xB2F370", Offset = "0xB2E770", VA = "0x10B2F370")]
		private static bool GetDayOfYNN(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi)
		{
			return default(bool);
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x00007B30 File Offset: 0x00005D30
		[Token(Token = "0x600086D")]
		[Address(RVA = "0xB2EEA0", Offset = "0xB2E2A0", VA = "0x10B2EEA0")]
		private static bool GetDayOfNNY(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi)
		{
			return default(bool);
		}

		// Token: 0x0600086E RID: 2158 RVA: 0x00007B48 File Offset: 0x00005D48
		[Token(Token = "0x600086E")]
		[Address(RVA = "0xB2F1B0", Offset = "0xB2E5B0", VA = "0x10B2F1B0")]
		private static bool GetDayOfYMN(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi)
		{
			return default(bool);
		}

		// Token: 0x0600086F RID: 2159 RVA: 0x00007B60 File Offset: 0x00005D60
		[Token(Token = "0x600086F")]
		[Address(RVA = "0xB2F510", Offset = "0xB2E910", VA = "0x10B2F510")]
		private static bool GetDayOfYN(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi)
		{
			return default(bool);
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x00007B78 File Offset: 0x00005D78
		[Token(Token = "0x6000870")]
		[Address(RVA = "0xB2F290", Offset = "0xB2E690", VA = "0x10B2F290")]
		private static bool GetDayOfYM(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi)
		{
			return default(bool);
		}

		// Token: 0x06000871 RID: 2161 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000871")]
		[Address(RVA = "0xB2CB00", Offset = "0xB2BF00", VA = "0x10B2CB00")]
		private static void AdjustTimeMark(DateTimeFormatInfo dtfi, ref DateTimeRawInfo raw)
		{
		}

		// Token: 0x06000872 RID: 2162 RVA: 0x00007B90 File Offset: 0x00005D90
		[Token(Token = "0x6000872")]
		[Address(RVA = "0xB2CAC0", Offset = "0xB2BEC0", VA = "0x10B2CAC0")]
		private static bool AdjustHour(ref int hour, DateTimeParse.TM timeMark)
		{
			return default(bool);
		}

		// Token: 0x06000873 RID: 2163 RVA: 0x00007BA8 File Offset: 0x00005DA8
		[Token(Token = "0x6000873")]
		[Address(RVA = "0xB2F9E0", Offset = "0xB2EDE0", VA = "0x10B2F9E0")]
		private static bool GetTimeOfN(DateTimeFormatInfo dtfi, ref DateTimeResult result, ref DateTimeRawInfo raw)
		{
			return default(bool);
		}

		// Token: 0x06000874 RID: 2164 RVA: 0x00007BC0 File Offset: 0x00005DC0
		[Token(Token = "0x6000874")]
		[Address(RVA = "0xB2F970", Offset = "0xB2ED70", VA = "0x10B2F970")]
		private static bool GetTimeOfNN(DateTimeFormatInfo dtfi, ref DateTimeResult result, ref DateTimeRawInfo raw)
		{
			return default(bool);
		}

		// Token: 0x06000875 RID: 2165 RVA: 0x00007BD8 File Offset: 0x00005DD8
		[Token(Token = "0x6000875")]
		[Address(RVA = "0xB2F900", Offset = "0xB2ED00", VA = "0x10B2F900")]
		private static bool GetTimeOfNNN(DateTimeFormatInfo dtfi, ref DateTimeResult result, ref DateTimeRawInfo raw)
		{
			return default(bool);
		}

		// Token: 0x06000876 RID: 2166 RVA: 0x00007BF0 File Offset: 0x00005DF0
		[Token(Token = "0x6000876")]
		[Address(RVA = "0xB2DD50", Offset = "0xB2D150", VA = "0x10B2DD50")]
		private static bool GetDateOfDSN(ref DateTimeResult result, ref DateTimeRawInfo raw)
		{
			return default(bool);
		}

		// Token: 0x06000877 RID: 2167 RVA: 0x00007C08 File Offset: 0x00005E08
		[Token(Token = "0x6000877")]
		[Address(RVA = "0xB2DDB0", Offset = "0xB2D1B0", VA = "0x10B2DDB0")]
		private static bool GetDateOfNDS(ref DateTimeResult result, ref DateTimeRawInfo raw)
		{
			return default(bool);
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x00007C20 File Offset: 0x00005E20
		[Token(Token = "0x6000878")]
		[Address(RVA = "0xB2DE40", Offset = "0xB2D240", VA = "0x10B2DE40")]
		private static bool GetDateOfNNDS(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi)
		{
			return default(bool);
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x00007C38 File Offset: 0x00005E38
		[Token(Token = "0x6000879")]
		[Address(RVA = "0xB33D70", Offset = "0xB33170", VA = "0x10B33D70")]
		private static bool ProcessDateTimeSuffix(ref DateTimeResult result, ref DateTimeRawInfo raw, ref DateTimeToken dtok)
		{
			return default(bool);
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x00007C50 File Offset: 0x00005E50
		[Token(Token = "0x600087A")]
		[Address(RVA = "0xB33E80", Offset = "0xB33280", VA = "0x10B33E80")]
		internal static bool ProcessHebrewTerminalState(DateTimeParse.DS dps, ref DateTimeResult result, ref DateTimeStyles styles, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi)
		{
			return default(bool);
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x00007C68 File Offset: 0x00005E68
		[Token(Token = "0x600087B")]
		[Address(RVA = "0xB34280", Offset = "0xB33680", VA = "0x10B34280")]
		internal static bool ProcessTerminaltState(DateTimeParse.DS dps, ref DateTimeResult result, ref DateTimeStyles styles, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi)
		{
			return default(bool);
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x00007C80 File Offset: 0x00005E80
		[Token(Token = "0x600087C")]
		[Address(RVA = "0xB33B60", Offset = "0xB32F60", VA = "0x10B33B60")]
		internal static DateTime Parse(string s, DateTimeFormatInfo dtfi, DateTimeStyles styles)
		{
			return default(DateTime);
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x00007C98 File Offset: 0x00005E98
		[Token(Token = "0x600087D")]
		[Address(RVA = "0xB33C60", Offset = "0xB33060", VA = "0x10B33C60")]
		internal static DateTime Parse(string s, DateTimeFormatInfo dtfi, DateTimeStyles styles, out TimeSpan offset)
		{
			return default(DateTime);
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x00007CB0 File Offset: 0x00005EB0
		[Token(Token = "0x600087E")]
		[Address(RVA = "0xB358A0", Offset = "0xB34CA0", VA = "0x10B358A0")]
		internal static bool TryParse(string s, DateTimeFormatInfo dtfi, DateTimeStyles styles, out DateTime result)
		{
			return default(bool);
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x00007CC8 File Offset: 0x00005EC8
		[Token(Token = "0x600087F")]
		[Address(RVA = "0xB35110", Offset = "0xB34510", VA = "0x10B35110")]
		internal static bool TryParse(string s, DateTimeFormatInfo dtfi, DateTimeStyles styles, ref DateTimeResult result)
		{
			return default(bool);
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x00007CE0 File Offset: 0x00005EE0
		[Token(Token = "0x6000880")]
		[Address(RVA = "0xB2D270", Offset = "0xB2C670", VA = "0x10B2D270")]
		private static bool DetermineTimeZoneAdjustments(ref DateTimeResult result, DateTimeStyles styles, bool bTimeOnly)
		{
			return default(bool);
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x00007CF8 File Offset: 0x00005EF8
		[Token(Token = "0x6000881")]
		[Address(RVA = "0xB2D090", Offset = "0xB2C490", VA = "0x10B2D090")]
		private static bool DateTimeOffsetTimeZonePostProcessing(ref DateTimeResult result, DateTimeStyles styles)
		{
			return default(bool);
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x00007D10 File Offset: 0x00005F10
		[Token(Token = "0x6000882")]
		[Address(RVA = "0xB2CD70", Offset = "0xB2C170", VA = "0x10B2CD70")]
		private static bool AdjustTimeZoneToUniversal(ref DateTimeResult result)
		{
			return default(bool);
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x00007D28 File Offset: 0x00005F28
		[Token(Token = "0x6000883")]
		[Address(RVA = "0xB2CB60", Offset = "0xB2BF60", VA = "0x10B2CB60")]
		private static bool AdjustTimeZoneToLocal(ref DateTimeResult result, bool bTimeOnly)
		{
			return default(bool);
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x00007D40 File Offset: 0x00005F40
		[Token(Token = "0x6000884")]
		[Address(RVA = "0xB33130", Offset = "0xB32530", VA = "0x10B33130")]
		private static bool ParseISO8601(ref DateTimeRawInfo raw, ref __DTString str, DateTimeStyles styles, ref DateTimeResult result)
		{
			return default(bool);
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x00007D58 File Offset: 0x00005F58
		[Token(Token = "0x6000885")]
		[Address(RVA = "0xB31160", Offset = "0xB30560", VA = "0x10B31160")]
		internal static bool MatchHebrewDigits(ref __DTString str, int digitLen, out int number)
		{
			return default(bool);
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x00007D70 File Offset: 0x00005F70
		[Token(Token = "0x6000886")]
		[Address(RVA = "0xB32B70", Offset = "0xB31F70", VA = "0x10B32B70")]
		internal static bool ParseDigits(ref __DTString str, int digitLen, out int result)
		{
			return default(bool);
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x00007D88 File Offset: 0x00005F88
		[Token(Token = "0x6000887")]
		[Address(RVA = "0xB32C00", Offset = "0xB32000", VA = "0x10B32C00")]
		internal static bool ParseDigits(ref __DTString str, int minDigitLen, int maxDigitLen, out int result)
		{
			return default(bool);
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x00007DA0 File Offset: 0x00005FA0
		[Token(Token = "0x6000888")]
		[Address(RVA = "0xB32F20", Offset = "0xB32320", VA = "0x10B32F20")]
		private static bool ParseFractionExact(ref __DTString str, int maxDigitLen, ref double result)
		{
			return default(bool);
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x00007DB8 File Offset: 0x00005FB8
		[Token(Token = "0x6000889")]
		[Address(RVA = "0xB33620", Offset = "0xB32A20", VA = "0x10B33620")]
		private static bool ParseSign(ref __DTString str, ref bool result)
		{
			return default(bool);
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x00007DD0 File Offset: 0x00005FD0
		[Token(Token = "0x600088A")]
		[Address(RVA = "0xB33670", Offset = "0xB32A70", VA = "0x10B33670")]
		private static bool ParseTimeZoneOffset(ref __DTString str, int len, ref TimeSpan result)
		{
			return default(bool);
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x00007DE8 File Offset: 0x00005FE8
		[Token(Token = "0x600088B")]
		[Address(RVA = "0xB30DC0", Offset = "0xB301C0", VA = "0x10B30DC0")]
		private static bool MatchAbbreviatedMonthName(ref __DTString str, DateTimeFormatInfo dtfi, ref int result)
		{
			return default(bool);
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x00007E00 File Offset: 0x00006000
		[Token(Token = "0x600088C")]
		[Address(RVA = "0xB31220", Offset = "0xB30620", VA = "0x10B31220")]
		private static bool MatchMonthName(ref __DTString str, DateTimeFormatInfo dtfi, ref int result)
		{
			return default(bool);
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x00007E18 File Offset: 0x00006018
		[Token(Token = "0x600088D")]
		[Address(RVA = "0xB30CF0", Offset = "0xB300F0", VA = "0x10B30CF0")]
		private static bool MatchAbbreviatedDayName(ref __DTString str, DateTimeFormatInfo dtfi, ref int result)
		{
			return default(bool);
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x00007E30 File Offset: 0x00006030
		[Token(Token = "0x600088E")]
		[Address(RVA = "0xB30F90", Offset = "0xB30390", VA = "0x10B30F90")]
		private static bool MatchDayName(ref __DTString str, DateTimeFormatInfo dtfi, ref int result)
		{
			return default(bool);
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x00007E48 File Offset: 0x00006048
		[Token(Token = "0x600088F")]
		[Address(RVA = "0xB31060", Offset = "0xB30460", VA = "0x10B31060")]
		private static bool MatchEraName(ref __DTString str, DateTimeFormatInfo dtfi, ref int result)
		{
			return default(bool);
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x00007E60 File Offset: 0x00006060
		[Token(Token = "0x6000890")]
		[Address(RVA = "0xB31390", Offset = "0xB30790", VA = "0x10B31390")]
		private static bool MatchTimeMark(ref __DTString str, DateTimeFormatInfo dtfi, ref DateTimeParse.TM result)
		{
			return default(bool);
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x00007E78 File Offset: 0x00006078
		[Token(Token = "0x6000891")]
		[Address(RVA = "0xB30EF0", Offset = "0xB302F0", VA = "0x10B30EF0")]
		private static bool MatchAbbreviatedTimeMark(ref __DTString str, DateTimeFormatInfo dtfi, ref DateTimeParse.TM result)
		{
			return default(bool);
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x00007E90 File Offset: 0x00006090
		[Token(Token = "0x6000892")]
		[Address(RVA = "0xB2D020", Offset = "0xB2C420", VA = "0x10B2D020")]
		private static bool CheckNewValue(ref int currentValue, int newValue, char patternChar, ref DateTimeResult result)
		{
			return default(bool);
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x00007EA8 File Offset: 0x000060A8
		[Token(Token = "0x6000893")]
		[Address(RVA = "0xB2E070", Offset = "0xB2D470", VA = "0x10B2E070")]
		private static DateTime GetDateTimeNow(ref DateTimeResult result, ref DateTimeStyles styles)
		{
			return default(DateTime);
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x00007EC0 File Offset: 0x000060C0
		[Token(Token = "0x6000894")]
		[Address(RVA = "0xB2CE30", Offset = "0xB2C230", VA = "0x10B2CE30")]
		private static bool CheckDefaultDateTime(ref DateTimeResult result, ref Calendar cal, DateTimeStyles styles)
		{
			return default(bool);
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000895")]
		[Address(RVA = "0xB2D9C0", Offset = "0xB2CDC0", VA = "0x10B2D9C0")]
		private static string ExpandPredefinedFormat(string format, ref DateTimeFormatInfo dtfi, ref ParsingInfo parseInfo, ref DateTimeResult result)
		{
			return null;
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x00007ED8 File Offset: 0x000060D8
		[Token(Token = "0x6000896")]
		[Address(RVA = "0xB31570", Offset = "0xB30970", VA = "0x10B31570")]
		private static bool ParseByFormat(ref __DTString str, ref __DTString format, ref ParsingInfo parseInfo, DateTimeFormatInfo dtfi, ref DateTimeResult result)
		{
			return default(bool);
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x00007EF0 File Offset: 0x000060F0
		[Token(Token = "0x6000897")]
		[Address(RVA = "0xB35050", Offset = "0xB34450", VA = "0x10B35050")]
		internal static bool TryParseQuoteString(string format, int pos, StringBuilder result, out int returnValue)
		{
			return default(bool);
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x00007F08 File Offset: 0x00006108
		[Token(Token = "0x6000898")]
		[Address(RVA = "0xB2D430", Offset = "0xB2C830", VA = "0x10B2D430")]
		private static bool DoStrictParse(string s, string formatParam, DateTimeStyles styles, DateTimeFormatInfo dtfi, ref DateTimeResult result)
		{
			return default(bool);
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000899")]
		[Address(RVA = "0xB2E180", Offset = "0xB2D580", VA = "0x10B2E180")]
		private static Exception GetDateTimeParseException(ref DateTimeResult result)
		{
			return null;
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600089A")]
		[Address(RVA = "0xB35AF0", Offset = "0xB34EF0", VA = "0x10B35AF0")]
		static DateTimeParse()
		{
		}

		// Token: 0x0400035E RID: 862
		[Token(Token = "0x400035E")]
		internal static DateTimeParse.MatchNumberDelegate m_hebrewNumberParser;

		// Token: 0x0400035F RID: 863
		[Token(Token = "0x400035F")]
		private static DateTimeParse.DS[][] dateParsingStates;

		// Token: 0x020000E8 RID: 232
		// (Invoke) Token: 0x0600089C RID: 2204
		[Token(Token = "0x20000E8")]
		internal delegate bool MatchNumberDelegate(ref __DTString str, int digitLen, out int result);

		// Token: 0x020000E9 RID: 233
		[Token(Token = "0x20000E9")]
		internal enum DTT
		{
			// Token: 0x04000361 RID: 865
			[Token(Token = "0x4000361")]
			End,
			// Token: 0x04000362 RID: 866
			[Token(Token = "0x4000362")]
			NumEnd,
			// Token: 0x04000363 RID: 867
			[Token(Token = "0x4000363")]
			NumAmpm,
			// Token: 0x04000364 RID: 868
			[Token(Token = "0x4000364")]
			NumSpace,
			// Token: 0x04000365 RID: 869
			[Token(Token = "0x4000365")]
			NumDatesep,
			// Token: 0x04000366 RID: 870
			[Token(Token = "0x4000366")]
			NumTimesep,
			// Token: 0x04000367 RID: 871
			[Token(Token = "0x4000367")]
			MonthEnd,
			// Token: 0x04000368 RID: 872
			[Token(Token = "0x4000368")]
			MonthSpace,
			// Token: 0x04000369 RID: 873
			[Token(Token = "0x4000369")]
			MonthDatesep,
			// Token: 0x0400036A RID: 874
			[Token(Token = "0x400036A")]
			NumDatesuff,
			// Token: 0x0400036B RID: 875
			[Token(Token = "0x400036B")]
			NumTimesuff,
			// Token: 0x0400036C RID: 876
			[Token(Token = "0x400036C")]
			DayOfWeek,
			// Token: 0x0400036D RID: 877
			[Token(Token = "0x400036D")]
			YearSpace,
			// Token: 0x0400036E RID: 878
			[Token(Token = "0x400036E")]
			YearDateSep,
			// Token: 0x0400036F RID: 879
			[Token(Token = "0x400036F")]
			YearEnd,
			// Token: 0x04000370 RID: 880
			[Token(Token = "0x4000370")]
			TimeZone,
			// Token: 0x04000371 RID: 881
			[Token(Token = "0x4000371")]
			Era,
			// Token: 0x04000372 RID: 882
			[Token(Token = "0x4000372")]
			NumUTCTimeMark,
			// Token: 0x04000373 RID: 883
			[Token(Token = "0x4000373")]
			Unk,
			// Token: 0x04000374 RID: 884
			[Token(Token = "0x4000374")]
			NumLocalTimeMark,
			// Token: 0x04000375 RID: 885
			[Token(Token = "0x4000375")]
			Max
		}

		// Token: 0x020000EA RID: 234
		[Token(Token = "0x20000EA")]
		internal enum TM
		{
			// Token: 0x04000377 RID: 887
			[Token(Token = "0x4000377")]
			NotSet = -1,
			// Token: 0x04000378 RID: 888
			[Token(Token = "0x4000378")]
			AM,
			// Token: 0x04000379 RID: 889
			[Token(Token = "0x4000379")]
			PM
		}

		// Token: 0x020000EB RID: 235
		[Token(Token = "0x20000EB")]
		internal enum DS
		{
			// Token: 0x0400037B RID: 891
			[Token(Token = "0x400037B")]
			BEGIN,
			// Token: 0x0400037C RID: 892
			[Token(Token = "0x400037C")]
			N,
			// Token: 0x0400037D RID: 893
			[Token(Token = "0x400037D")]
			NN,
			// Token: 0x0400037E RID: 894
			[Token(Token = "0x400037E")]
			D_Nd,
			// Token: 0x0400037F RID: 895
			[Token(Token = "0x400037F")]
			D_NN,
			// Token: 0x04000380 RID: 896
			[Token(Token = "0x4000380")]
			D_NNd,
			// Token: 0x04000381 RID: 897
			[Token(Token = "0x4000381")]
			D_M,
			// Token: 0x04000382 RID: 898
			[Token(Token = "0x4000382")]
			D_MN,
			// Token: 0x04000383 RID: 899
			[Token(Token = "0x4000383")]
			D_NM,
			// Token: 0x04000384 RID: 900
			[Token(Token = "0x4000384")]
			D_MNd,
			// Token: 0x04000385 RID: 901
			[Token(Token = "0x4000385")]
			D_NDS,
			// Token: 0x04000386 RID: 902
			[Token(Token = "0x4000386")]
			D_Y,
			// Token: 0x04000387 RID: 903
			[Token(Token = "0x4000387")]
			D_YN,
			// Token: 0x04000388 RID: 904
			[Token(Token = "0x4000388")]
			D_YNd,
			// Token: 0x04000389 RID: 905
			[Token(Token = "0x4000389")]
			D_YM,
			// Token: 0x0400038A RID: 906
			[Token(Token = "0x400038A")]
			D_YMd,
			// Token: 0x0400038B RID: 907
			[Token(Token = "0x400038B")]
			D_S,
			// Token: 0x0400038C RID: 908
			[Token(Token = "0x400038C")]
			T_S,
			// Token: 0x0400038D RID: 909
			[Token(Token = "0x400038D")]
			T_Nt,
			// Token: 0x0400038E RID: 910
			[Token(Token = "0x400038E")]
			T_NNt,
			// Token: 0x0400038F RID: 911
			[Token(Token = "0x400038F")]
			ERROR,
			// Token: 0x04000390 RID: 912
			[Token(Token = "0x4000390")]
			DX_NN,
			// Token: 0x04000391 RID: 913
			[Token(Token = "0x4000391")]
			DX_NNN,
			// Token: 0x04000392 RID: 914
			[Token(Token = "0x4000392")]
			DX_MN,
			// Token: 0x04000393 RID: 915
			[Token(Token = "0x4000393")]
			DX_NM,
			// Token: 0x04000394 RID: 916
			[Token(Token = "0x4000394")]
			DX_MNN,
			// Token: 0x04000395 RID: 917
			[Token(Token = "0x4000395")]
			DX_DS,
			// Token: 0x04000396 RID: 918
			[Token(Token = "0x4000396")]
			DX_DSN,
			// Token: 0x04000397 RID: 919
			[Token(Token = "0x4000397")]
			DX_NDS,
			// Token: 0x04000398 RID: 920
			[Token(Token = "0x4000398")]
			DX_NNDS,
			// Token: 0x04000399 RID: 921
			[Token(Token = "0x4000399")]
			DX_YNN,
			// Token: 0x0400039A RID: 922
			[Token(Token = "0x400039A")]
			DX_YMN,
			// Token: 0x0400039B RID: 923
			[Token(Token = "0x400039B")]
			DX_YN,
			// Token: 0x0400039C RID: 924
			[Token(Token = "0x400039C")]
			DX_YM,
			// Token: 0x0400039D RID: 925
			[Token(Token = "0x400039D")]
			TX_N,
			// Token: 0x0400039E RID: 926
			[Token(Token = "0x400039E")]
			TX_NN,
			// Token: 0x0400039F RID: 927
			[Token(Token = "0x400039F")]
			TX_NNN,
			// Token: 0x040003A0 RID: 928
			[Token(Token = "0x40003A0")]
			TX_TS,
			// Token: 0x040003A1 RID: 929
			[Token(Token = "0x40003A1")]
			DX_NNY
		}
	}
}
