using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Globalization
{
	// Token: 0x020002C5 RID: 709
	[Token(Token = "0x20002C5")]
	[Serializable]
	internal class GregorianCalendarHelper
	{
		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06001951 RID: 6481 RVA: 0x00010DD0 File Offset: 0x0000EFD0
		[Token(Token = "0x1700032C")]
		internal int MaxYear
		{
			[Token(Token = "0x6001951")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06001952 RID: 6482 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001952")]
		[Address(RVA = "0xA7EB10", Offset = "0xA7DF10", VA = "0x10A7EB10")]
		internal GregorianCalendarHelper(Calendar cal, EraInfo[] eraInfo)
		{
		}

		// Token: 0x06001953 RID: 6483 RVA: 0x00010DE8 File Offset: 0x0000EFE8
		[Token(Token = "0x6001953")]
		[Address(RVA = "0xA7E060", Offset = "0xA7D460", VA = "0x10A7E060")]
		internal int GetGregorianYear(int year, int era)
		{
			return 0;
		}

		// Token: 0x06001954 RID: 6484 RVA: 0x00010E00 File Offset: 0x0000F000
		[Token(Token = "0x6001954")]
		[Address(RVA = "0xA7E490", Offset = "0xA7D890", VA = "0x10A7E490")]
		internal bool IsValidYear(int year, int era)
		{
			return default(bool);
		}

		// Token: 0x06001955 RID: 6485 RVA: 0x00010E18 File Offset: 0x0000F018
		[Token(Token = "0x6001955")]
		[Address(RVA = "0xA7DB70", Offset = "0xA7CF70", VA = "0x10A7DB70", Slot = "4")]
		internal virtual int GetDatePart(long ticks, int part)
		{
			return 0;
		}

		// Token: 0x06001956 RID: 6486 RVA: 0x00010E30 File Offset: 0x0000F030
		[Token(Token = "0x6001956")]
		[Address(RVA = "0xA7D9C0", Offset = "0xA7CDC0", VA = "0x10A7D9C0")]
		internal static long GetAbsoluteDate(int year, int month, int day)
		{
			return 0L;
		}

		// Token: 0x06001957 RID: 6487 RVA: 0x00010E48 File Offset: 0x0000F048
		[Token(Token = "0x6001957")]
		[Address(RVA = "0xA7D950", Offset = "0xA7CD50", VA = "0x10A7D950")]
		internal static long DateToTicks(int year, int month, int day)
		{
			return 0L;
		}

		// Token: 0x06001958 RID: 6488 RVA: 0x00010E60 File Offset: 0x0000F060
		[Token(Token = "0x6001958")]
		[Address(RVA = "0xA7E560", Offset = "0xA7D960", VA = "0x10A7E560")]
		internal static long TimeToTicks(int hour, int minute, int second, int millisecond)
		{
			return 0L;
		}

		// Token: 0x06001959 RID: 6489 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001959")]
		[Address(RVA = "0xA7D7C0", Offset = "0xA7CBC0", VA = "0x10A7D7C0")]
		internal void CheckTicksRange(long ticks)
		{
		}

		// Token: 0x0600195A RID: 6490 RVA: 0x00010E78 File Offset: 0x0000F078
		[Token(Token = "0x600195A")]
		[Address(RVA = "0xA7DD20", Offset = "0xA7D120", VA = "0x10A7DD20")]
		public int GetDayOfMonth(DateTime time)
		{
			return 0;
		}

		// Token: 0x0600195B RID: 6491 RVA: 0x00010E90 File Offset: 0x0000F090
		[Token(Token = "0x600195B")]
		[Address(RVA = "0xA7DD50", Offset = "0xA7D150", VA = "0x10A7DD50")]
		public DayOfWeek GetDayOfWeek(DateTime time)
		{
			return DayOfWeek.Sunday;
		}

		// Token: 0x0600195C RID: 6492 RVA: 0x00010EA8 File Offset: 0x0000F0A8
		[Token(Token = "0x600195C")]
		[Address(RVA = "0xA7DDA0", Offset = "0xA7D1A0", VA = "0x10A7DDA0")]
		public int GetDaysInMonth(int year, int month, int era)
		{
			return 0;
		}

		// Token: 0x0600195D RID: 6493 RVA: 0x00010EC0 File Offset: 0x0000F0C0
		[Token(Token = "0x600195D")]
		[Address(RVA = "0xA7DF00", Offset = "0xA7D300", VA = "0x10A7DF00")]
		public int GetDaysInYear(int year, int era)
		{
			return 0;
		}

		// Token: 0x0600195E RID: 6494 RVA: 0x00010ED8 File Offset: 0x0000F0D8
		[Token(Token = "0x600195E")]
		[Address(RVA = "0xA7DF80", Offset = "0xA7D380", VA = "0x10A7DF80")]
		public int GetEra(DateTime time)
		{
			return 0;
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x0600195F RID: 6495 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700032D")]
		public int[] Eras
		{
			[Token(Token = "0x600195F")]
			[Address(RVA = "0xA7EBB0", Offset = "0xA7DFB0", VA = "0x10A7EBB0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001960 RID: 6496 RVA: 0x00010EF0 File Offset: 0x0000F0F0
		[Token(Token = "0x6001960")]
		[Address(RVA = "0xA7E2D0", Offset = "0xA7D6D0", VA = "0x10A7E2D0")]
		public int GetMonth(DateTime time)
		{
			return 0;
		}

		// Token: 0x06001961 RID: 6497 RVA: 0x00010F08 File Offset: 0x0000F108
		[Token(Token = "0x6001961")]
		[Address(RVA = "0xA7E300", Offset = "0xA7D700", VA = "0x10A7E300")]
		public int GetMonthsInYear(int year, int era)
		{
			return 0;
		}

		// Token: 0x06001962 RID: 6498 RVA: 0x00010F20 File Offset: 0x0000F120
		[Token(Token = "0x6001962")]
		[Address(RVA = "0xA7E320", Offset = "0xA7D720", VA = "0x10A7E320")]
		public int GetYear(DateTime time)
		{
			return 0;
		}

		// Token: 0x06001963 RID: 6499 RVA: 0x00010F38 File Offset: 0x0000F138
		[Token(Token = "0x6001963")]
		[Address(RVA = "0xA7E420", Offset = "0xA7D820", VA = "0x10A7E420")]
		public bool IsLeapYear(int year, int era)
		{
			return default(bool);
		}

		// Token: 0x06001964 RID: 6500 RVA: 0x00010F50 File Offset: 0x0000F150
		[Token(Token = "0x6001964")]
		[Address(RVA = "0xA7E6C0", Offset = "0xA7DAC0", VA = "0x10A7E6C0")]
		public DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era)
		{
			return default(DateTime);
		}

		// Token: 0x06001965 RID: 6501 RVA: 0x00010F68 File Offset: 0x0000F168
		[Token(Token = "0x6001965")]
		[Address(RVA = "0xA7E920", Offset = "0xA7DD20", VA = "0x10A7E920")]
		public int ToFourDigitYear(int year, int twoDigitYearMax)
		{
			return 0;
		}

		// Token: 0x06001966 RID: 6502 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001966")]
		[Address(RVA = "0xA7EA90", Offset = "0xA7DE90", VA = "0x10A7EA90")]
		static GregorianCalendarHelper()
		{
		}

		// Token: 0x04000DC7 RID: 3527
		[Token(Token = "0x4000DC7")]
		internal static readonly int[] DaysToMonth365;

		// Token: 0x04000DC8 RID: 3528
		[Token(Token = "0x4000DC8")]
		internal static readonly int[] DaysToMonth366;

		// Token: 0x04000DC9 RID: 3529
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000DC9")]
		[OptionalField]
		internal int m_maxYear;

		// Token: 0x04000DCA RID: 3530
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000DCA")]
		[OptionalField]
		internal int m_minYear;

		// Token: 0x04000DCB RID: 3531
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000DCB")]
		internal Calendar m_Cal;

		// Token: 0x04000DCC RID: 3532
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000DCC")]
		[OptionalField]
		internal EraInfo[] m_EraInfo;

		// Token: 0x04000DCD RID: 3533
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000DCD")]
		[OptionalField]
		internal int[] m_eras;

		// Token: 0x04000DCE RID: 3534
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000DCE")]
		[OptionalField]
		internal DateTime m_minDate;
	}
}
