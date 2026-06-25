using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.Globalization
{
	// Token: 0x020002E5 RID: 741
	[Token(Token = "0x20002E5")]
	[StructLayout(0)]
	internal class CultureData
	{
		// Token: 0x06001A6D RID: 6765 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001A6D")]
		[Address(RVA = "0xA6ABF0", Offset = "0xA69FF0", VA = "0x10A6ABF0")]
		private CultureData(string name)
		{
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06001A6E RID: 6766 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000377")]
		public static CultureData Invariant
		{
			[Token(Token = "0x6001A6E")]
			[Address(RVA = "0xA6ADA0", Offset = "0xA6A1A0", VA = "0x10A6ADA0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001A6F RID: 6767 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001A6F")]
		[Address(RVA = "0xA6A520", Offset = "0xA69920", VA = "0x10A6A520")]
		public static CultureData GetCultureData(string cultureName, bool useUserOverride)
		{
			return null;
		}

		// Token: 0x06001A70 RID: 6768 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001A70")]
		[Address(RVA = "0xA6A610", Offset = "0xA69A10", VA = "0x10A6A610")]
		public static CultureData GetCultureData(string cultureName, bool useUserOverride, int datetimeIndex, int calendarId, int numberIndex, string iso2lang, int ansiCodePage, int oemCodePage, int macCodePage, int ebcdicCodePage, bool rightToLeft, string listSeparator)
		{
			return null;
		}

		// Token: 0x06001A71 RID: 6769 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001A71")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20")]
		internal static CultureData GetCultureData(int culture, bool bUseUserOverride)
		{
			return null;
		}

		// Token: 0x06001A72 RID: 6770 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001A72")]
		[Address(RVA = "0xA6AC10", Offset = "0xA6A010", VA = "0x10A6AC10")]
		private void fill_culture_data(int datetimeIndex)
		{
		}

		// Token: 0x06001A73 RID: 6771 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001A73")]
		[Address(RVA = "0xA6A420", Offset = "0xA69820", VA = "0x10A6A420")]
		public CalendarData GetCalendar(int calendarId)
		{
			return null;
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06001A74 RID: 6772 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000378")]
		internal string[] LongTimes
		{
			[Token(Token = "0x6001A74")]
			[Address(RVA = "0x883630", Offset = "0x882A30", VA = "0x10883630")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06001A75 RID: 6773 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000379")]
		internal string[] ShortTimes
		{
			[Token(Token = "0x6001A75")]
			[Address(RVA = "0xA6B140", Offset = "0xA6A540", VA = "0x10A6B140")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06001A76 RID: 6774 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700037A")]
		internal string SISO639LANGNAME
		{
			[Token(Token = "0x6001A76")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06001A77 RID: 6775 RVA: 0x00011D90 File Offset: 0x0000FF90
		[Token(Token = "0x1700037B")]
		internal int IFIRSTDAYOFWEEK
		{
			[Token(Token = "0x6001A77")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06001A78 RID: 6776 RVA: 0x00011DA8 File Offset: 0x0000FFA8
		[Token(Token = "0x1700037C")]
		internal int IFIRSTWEEKOFYEAR
		{
			[Token(Token = "0x6001A78")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06001A79 RID: 6777 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700037D")]
		internal string SAM1159
		{
			[Token(Token = "0x6001A79")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06001A7A RID: 6778 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700037E")]
		internal string SPM2359
		{
			[Token(Token = "0x6001A7A")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06001A7B RID: 6779 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700037F")]
		internal string TimeSeparator
		{
			[Token(Token = "0x6001A7B")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06001A7C RID: 6780 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000380")]
		internal int[] CalendarIds
		{
			[Token(Token = "0x6001A7C")]
			[Address(RVA = "0xA6AC50", Offset = "0xA6A050", VA = "0x10A6AC50")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06001A7D RID: 6781 RVA: 0x00011DC0 File Offset: 0x0000FFC0
		[Token(Token = "0x17000381")]
		internal bool IsInvariantCulture
		{
			[Token(Token = "0x6001A7D")]
			[Address(RVA = "0xA6B0F0", Offset = "0xA6A4F0", VA = "0x10A6B0F0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06001A7E RID: 6782 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000382")]
		internal string CultureName
		{
			[Token(Token = "0x6001A7E")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06001A7F RID: 6783 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000383")]
		internal string SCOMPAREINFO
		{
			[Token(Token = "0x6001A7F")]
			[Address(RVA = "0xA6B110", Offset = "0xA6A510", VA = "0x10A6B110")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06001A80 RID: 6784 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000384")]
		internal string STEXTINFO
		{
			[Token(Token = "0x6001A80")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06001A81 RID: 6785 RVA: 0x00011DD8 File Offset: 0x0000FFD8
		[Token(Token = "0x17000385")]
		internal int ILANGUAGE
		{
			[Token(Token = "0x6001A81")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06001A82 RID: 6786 RVA: 0x00011DF0 File Offset: 0x0000FFF0
		[Token(Token = "0x17000386")]
		internal bool UseUserOverride
		{
			[Token(Token = "0x6001A82")]
			[Address(RVA = "0x2B0DF0", Offset = "0x2B01F0", VA = "0x102B0DF0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06001A83 RID: 6787 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001A83")]
		[Address(RVA = "0xA6A3C0", Offset = "0xA697C0", VA = "0x10A6A3C0")]
		internal string[] EraNames(int calendarId)
		{
			return null;
		}

		// Token: 0x06001A84 RID: 6788 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001A84")]
		[Address(RVA = "0xA6A190", Offset = "0xA69590", VA = "0x10A6A190")]
		internal string[] AbbrevEraNames(int calendarId)
		{
			return null;
		}

		// Token: 0x06001A85 RID: 6789 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001A85")]
		[Address(RVA = "0xA6A1F0", Offset = "0xA695F0", VA = "0x10A6A1F0")]
		internal string[] AbbreviatedEnglishEraNames(int calendarId)
		{
			return null;
		}

		// Token: 0x06001A86 RID: 6790 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001A86")]
		[Address(RVA = "0xA6AA10", Offset = "0xA69E10", VA = "0x10A6AA10")]
		internal string[] ShortDates(int calendarId)
		{
			return null;
		}

		// Token: 0x06001A87 RID: 6791 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001A87")]
		[Address(RVA = "0xA6A980", Offset = "0xA69D80", VA = "0x10A6A980")]
		internal string[] LongDates(int calendarId)
		{
			return null;
		}

		// Token: 0x06001A88 RID: 6792 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001A88")]
		[Address(RVA = "0xA6ABC0", Offset = "0xA69FC0", VA = "0x10A6ABC0")]
		internal string[] YearMonths(int calendarId)
		{
			return null;
		}

		// Token: 0x06001A89 RID: 6793 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001A89")]
		[Address(RVA = "0xA6A390", Offset = "0xA69790", VA = "0x10A6A390")]
		internal string[] DayNames(int calendarId)
		{
			return null;
		}

		// Token: 0x06001A8A RID: 6794 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001A8A")]
		[Address(RVA = "0xA6A1C0", Offset = "0xA695C0", VA = "0x10A6A1C0")]
		internal string[] AbbreviatedDayNames(int calendarId)
		{
			return null;
		}

		// Token: 0x06001A8B RID: 6795 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001A8B")]
		[Address(RVA = "0xA6A9E0", Offset = "0xA69DE0", VA = "0x10A6A9E0")]
		internal string[] MonthNames(int calendarId)
		{
			return null;
		}

		// Token: 0x06001A8C RID: 6796 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001A8C")]
		[Address(RVA = "0xA6A3F0", Offset = "0xA697F0", VA = "0x10A6A3F0")]
		internal string[] GenitiveMonthNames(int calendarId)
		{
			return null;
		}

		// Token: 0x06001A8D RID: 6797 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001A8D")]
		[Address(RVA = "0xA6A250", Offset = "0xA69650", VA = "0x10A6A250")]
		internal string[] AbbreviatedMonthNames(int calendarId)
		{
			return null;
		}

		// Token: 0x06001A8E RID: 6798 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001A8E")]
		[Address(RVA = "0xA6A220", Offset = "0xA69620", VA = "0x10A6A220")]
		internal string[] AbbreviatedGenitiveMonthNames(int calendarId)
		{
			return null;
		}

		// Token: 0x06001A8F RID: 6799 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001A8F")]
		[Address(RVA = "0xA6A950", Offset = "0xA69D50", VA = "0x10A6A950")]
		internal string[] LeapYearMonthNames(int calendarId)
		{
			return null;
		}

		// Token: 0x06001A90 RID: 6800 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001A90")]
		[Address(RVA = "0xA6A9B0", Offset = "0xA69DB0", VA = "0x10A6A9B0")]
		internal string MonthDay(int calendarId)
		{
			return null;
		}

		// Token: 0x06001A91 RID: 6801 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001A91")]
		[Address(RVA = "0xA6A280", Offset = "0xA69680", VA = "0x10A6A280")]
		internal string DateSeparator(int calendarId)
		{
			return null;
		}

		// Token: 0x06001A92 RID: 6802 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001A92")]
		[Address(RVA = "0xA6A6C0", Offset = "0xA69AC0", VA = "0x10A6A6C0")]
		private static string GetDateSeparator(string format)
		{
			return null;
		}

		// Token: 0x06001A93 RID: 6803 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001A93")]
		[Address(RVA = "0xA6A7F0", Offset = "0xA69BF0", VA = "0x10A6A7F0")]
		private static string GetSeparator(string format, string timeParts)
		{
			return null;
		}

		// Token: 0x06001A94 RID: 6804 RVA: 0x00011E08 File Offset: 0x00010008
		[Token(Token = "0x6001A94")]
		[Address(RVA = "0xA6A8A0", Offset = "0xA69CA0", VA = "0x10A6A8A0")]
		private static int IndexOfTimePart(string format, int startIndex, string timeParts)
		{
			return 0;
		}

		// Token: 0x06001A95 RID: 6805 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001A95")]
		[Address(RVA = "0xA6AA40", Offset = "0xA69E40", VA = "0x10A6AA40")]
		private static string UnescapeNlsString(string str, int start, int end)
		{
			return null;
		}

		// Token: 0x06001A96 RID: 6806 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001A96")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0")]
		internal static string[] ReescapeWin32Strings(string[] array)
		{
			return null;
		}

		// Token: 0x06001A97 RID: 6807 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001A97")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0")]
		internal static string ReescapeWin32String(string str)
		{
			return null;
		}

		// Token: 0x06001A98 RID: 6808 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001A98")]
		[Address(RVA = "0xA6A7A0", Offset = "0xA69BA0", VA = "0x10A6A7A0")]
		internal void GetNFIValues(NumberFormatInfo nfi)
		{
		}

		// Token: 0x06001A99 RID: 6809 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001A99")]
		[Address(RVA = "0xA6AC30", Offset = "0xA6A030", VA = "0x10A6AC30")]
		private static void fill_number_data(NumberFormatInfo nfi, int numberIndex)
		{
		}

		// Token: 0x04000EB8 RID: 3768
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000EB8")]
		private string sAM1159;

		// Token: 0x04000EB9 RID: 3769
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000EB9")]
		private string sPM2359;

		// Token: 0x04000EBA RID: 3770
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000EBA")]
		private string sTimeSeparator;

		// Token: 0x04000EBB RID: 3771
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000EBB")]
		private string[] saLongTimes;

		// Token: 0x04000EBC RID: 3772
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000EBC")]
		private string[] saShortTimes;

		// Token: 0x04000EBD RID: 3773
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000EBD")]
		private int iFirstDayOfWeek;

		// Token: 0x04000EBE RID: 3774
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000EBE")]
		private int iFirstWeekOfYear;

		// Token: 0x04000EBF RID: 3775
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000EBF")]
		private int[] waCalendars;

		// Token: 0x04000EC0 RID: 3776
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000EC0")]
		private CalendarData[] calendars;

		// Token: 0x04000EC1 RID: 3777
		[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000EC1")]
		private string sISO639Language;

		// Token: 0x04000EC2 RID: 3778
		[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000EC2")]
		private readonly string sRealName;

		// Token: 0x04000EC3 RID: 3779
		[Cpp2IlInjected.FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000EC3")]
		private bool bUseOverrides;

		// Token: 0x04000EC4 RID: 3780
		[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000EC4")]
		private int calendarId;

		// Token: 0x04000EC5 RID: 3781
		[Cpp2IlInjected.FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000EC5")]
		private int numberIndex;

		// Token: 0x04000EC6 RID: 3782
		[Cpp2IlInjected.FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000EC6")]
		private int iDefaultAnsiCodePage;

		// Token: 0x04000EC7 RID: 3783
		[Cpp2IlInjected.FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000EC7")]
		private int iDefaultOemCodePage;

		// Token: 0x04000EC8 RID: 3784
		[Cpp2IlInjected.FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000EC8")]
		private int iDefaultMacCodePage;

		// Token: 0x04000EC9 RID: 3785
		[Cpp2IlInjected.FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000EC9")]
		private int iDefaultEbcdicCodePage;

		// Token: 0x04000ECA RID: 3786
		[Cpp2IlInjected.FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000ECA")]
		private bool isRightToLeft;

		// Token: 0x04000ECB RID: 3787
		[Cpp2IlInjected.FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000ECB")]
		private string sListSeparator;

		// Token: 0x04000ECC RID: 3788
		[Token(Token = "0x4000ECC")]
		private static CultureData s_Invariant;
	}
}
