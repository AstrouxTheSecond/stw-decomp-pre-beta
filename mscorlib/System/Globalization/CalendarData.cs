using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.Globalization
{
	// Token: 0x020002B5 RID: 693
	[Token(Token = "0x20002B5")]
	[StructLayout(0)]
	internal class CalendarData
	{
		// Token: 0x06001890 RID: 6288 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001890")]
		[Address(RVA = "0x3D5560", Offset = "0x3D4960", VA = "0x103D5560")]
		private CalendarData()
		{
		}

		// Token: 0x06001891 RID: 6289 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001891")]
		[Address(RVA = "0x3D3E40", Offset = "0x3D3240", VA = "0x103D3E40")]
		static CalendarData()
		{
		}

		// Token: 0x06001892 RID: 6290 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001892")]
		[Address(RVA = "0x3D5030", Offset = "0x3D4430", VA = "0x103D5030")]
		internal CalendarData(string localeName, int calendarId, bool bUseUserOverrides)
		{
		}

		// Token: 0x06001893 RID: 6291 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001893")]
		[Address(RVA = "0x3D3860", Offset = "0x3D2C60", VA = "0x103D3860")]
		private void InitializeEraNames(string localeName, int calendarId)
		{
		}

		// Token: 0x06001894 RID: 6292 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001894")]
		[Address(RVA = "0x3D34E0", Offset = "0x3D28E0", VA = "0x103D34E0")]
		private void InitializeAbbreviatedEraNames(string localeName, int calendarId)
		{
		}

		// Token: 0x06001895 RID: 6293 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001895")]
		[Address(RVA = "0x3D3390", Offset = "0x3D2790", VA = "0x103D3390")]
		internal static CalendarData GetCalendarData(int calendarId)
		{
			return null;
		}

		// Token: 0x06001896 RID: 6294 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001896")]
		[Address(RVA = "0x3D32D0", Offset = "0x3D26D0", VA = "0x103D32D0")]
		private static string CalendarIdToCultureName(int calendarId)
		{
			return null;
		}

		// Token: 0x06001897 RID: 6295 RVA: 0x000107E8 File Offset: 0x0000E9E8
		[Token(Token = "0x6001897")]
		[Address(RVA = "0x3D55D0", Offset = "0x3D49D0", VA = "0x103D55D0")]
		public static int nativeGetTwoDigitYearMax(int calID)
		{
			return 0;
		}

		// Token: 0x06001898 RID: 6296 RVA: 0x00010800 File Offset: 0x0000EA00
		[Token(Token = "0x6001898")]
		[Address(RVA = "0x3D55A0", Offset = "0x3D49A0", VA = "0x103D55A0")]
		private static bool nativeGetCalendarData(CalendarData data, string localeName, int calendarId)
		{
			return default(bool);
		}

		// Token: 0x06001899 RID: 6297 RVA: 0x00010818 File Offset: 0x0000EA18
		[Token(Token = "0x6001899")]
		[Address(RVA = "0x3D5580", Offset = "0x3D4980", VA = "0x103D5580")]
		private bool fill_calendar_data(string localeName, int datetimeIndex)
		{
			return default(bool);
		}

		// Token: 0x04000CDF RID: 3295
		[Token(Token = "0x4000CDF")]
		internal const int MAX_CALENDARS = 23;

		// Token: 0x04000CE0 RID: 3296
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000CE0")]
		internal string sNativeName;

		// Token: 0x04000CE1 RID: 3297
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000CE1")]
		internal string[] saShortDates;

		// Token: 0x04000CE2 RID: 3298
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000CE2")]
		internal string[] saYearMonths;

		// Token: 0x04000CE3 RID: 3299
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000CE3")]
		internal string[] saLongDates;

		// Token: 0x04000CE4 RID: 3300
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000CE4")]
		internal string sMonthDay;

		// Token: 0x04000CE5 RID: 3301
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000CE5")]
		internal string[] saEraNames;

		// Token: 0x04000CE6 RID: 3302
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000CE6")]
		internal string[] saAbbrevEraNames;

		// Token: 0x04000CE7 RID: 3303
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000CE7")]
		internal string[] saAbbrevEnglishEraNames;

		// Token: 0x04000CE8 RID: 3304
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000CE8")]
		internal string[] saDayNames;

		// Token: 0x04000CE9 RID: 3305
		[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000CE9")]
		internal string[] saAbbrevDayNames;

		// Token: 0x04000CEA RID: 3306
		[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000CEA")]
		internal string[] saSuperShortDayNames;

		// Token: 0x04000CEB RID: 3307
		[Cpp2IlInjected.FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000CEB")]
		internal string[] saMonthNames;

		// Token: 0x04000CEC RID: 3308
		[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000CEC")]
		internal string[] saAbbrevMonthNames;

		// Token: 0x04000CED RID: 3309
		[Cpp2IlInjected.FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000CED")]
		internal string[] saMonthGenitiveNames;

		// Token: 0x04000CEE RID: 3310
		[Cpp2IlInjected.FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000CEE")]
		internal string[] saAbbrevMonthGenitiveNames;

		// Token: 0x04000CEF RID: 3311
		[Cpp2IlInjected.FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000CEF")]
		internal string[] saLeapYearMonthNames;

		// Token: 0x04000CF0 RID: 3312
		[Cpp2IlInjected.FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000CF0")]
		internal int iTwoDigitYearMax;

		// Token: 0x04000CF1 RID: 3313
		[Cpp2IlInjected.FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000CF1")]
		internal int iCurrentEra;

		// Token: 0x04000CF2 RID: 3314
		[Cpp2IlInjected.FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000CF2")]
		internal bool bUseUserOverrides;

		// Token: 0x04000CF3 RID: 3315
		[Token(Token = "0x4000CF3")]
		internal static CalendarData Invariant;
	}
}
