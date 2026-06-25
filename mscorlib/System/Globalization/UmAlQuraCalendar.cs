using System;
using Cpp2IlInjected;

namespace System.Globalization
{
	/// <summary>Represents the Saudi Hijri (Um Al Qura) calendar.</summary>
	// Token: 0x020002E1 RID: 737
	[Token(Token = "0x20002E1")]
	[Serializable]
	public class UmAlQuraCalendar : Calendar
	{
		// Token: 0x06001A46 RID: 6726 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001A46")]
		[Address(RVA = "0x86CE10", Offset = "0x86C210", VA = "0x1086CE10")]
		private static UmAlQuraCalendar.DateMapping[] InitDateMapping()
		{
			return null;
		}

		/// <summary>Gets the earliest date and time supported by this calendar.</summary>
		/// <returns>The earliest date and time supported by the <see cref="T:System.Globalization.UmAlQuraCalendar" /> class, which is equivalent to the first moment of April 30, 1900 C.E. in the Gregorian calendar.</returns>
		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06001A47 RID: 6727 RVA: 0x00011B80 File Offset: 0x0000FD80
		[Token(Token = "0x1700036F")]
		public override DateTime MinSupportedDateTime
		{
			[Token(Token = "0x6001A47")]
			[Address(RVA = "0x86D680", Offset = "0x86CA80", VA = "0x1086D680", Slot = "5")]
			get
			{
				return default(DateTime);
			}
		}

		/// <summary>Gets the latest date and time supported by this calendar.</summary>
		/// <returns>The latest date and time supported by the <see cref="T:System.Globalization.UmAlQuraCalendar" /> class, which is equivalent to the last moment of November 16, 2077 C.E. in the Gregorian calendar.</returns>
		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06001A48 RID: 6728 RVA: 0x00011B98 File Offset: 0x0000FD98
		[Token(Token = "0x17000370")]
		public override DateTime MaxSupportedDateTime
		{
			[Token(Token = "0x6001A48")]
			[Address(RVA = "0x86D630", Offset = "0x86CA30", VA = "0x1086D630", Slot = "6")]
			get
			{
				return default(DateTime);
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Globalization.UmAlQuraCalendar" /> class.</summary>
		// Token: 0x06001A49 RID: 6729 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001A49")]
		[Address(RVA = "0x86D5C0", Offset = "0x86C9C0", VA = "0x1086D5C0")]
		public UmAlQuraCalendar()
		{
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06001A4A RID: 6730 RVA: 0x00011BB0 File Offset: 0x0000FDB0
		[Token(Token = "0x17000371")]
		internal override int BaseCalendarID
		{
			[Token(Token = "0x6001A4A")]
			[Address(RVA = "0x5B4590", Offset = "0x5B3990", VA = "0x105B4590", Slot = "8")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06001A4B RID: 6731 RVA: 0x00011BC8 File Offset: 0x0000FDC8
		[Token(Token = "0x17000372")]
		internal override int ID
		{
			[Token(Token = "0x6001A4B")]
			[Address(RVA = "0x822F80", Offset = "0x822380", VA = "0x10822F80", Slot = "7")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06001A4C RID: 6732 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001A4C")]
		[Address(RVA = "0x86C760", Offset = "0x86BB60", VA = "0x1086C760")]
		private static void ConvertHijriToGregorian(int HijriYear, int HijriMonth, int HijriDay, ref int yg, ref int mg, ref int dg)
		{
		}

		// Token: 0x06001A4D RID: 6733 RVA: 0x00011BE0 File Offset: 0x0000FDE0
		[Token(Token = "0x6001A4D")]
		[Address(RVA = "0x86C890", Offset = "0x86BC90", VA = "0x1086C890")]
		private static long GetAbsoluteDateUmAlQura(int year, int month, int day)
		{
			return 0L;
		}

		// Token: 0x06001A4E RID: 6734 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001A4E")]
		[Address(RVA = "0x86C150", Offset = "0x86B550", VA = "0x1086C150")]
		internal static void CheckTicksRange(long ticks)
		{
		}

		// Token: 0x06001A4F RID: 6735 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001A4F")]
		[Address(RVA = "0x86C0E0", Offset = "0x86B4E0", VA = "0x1086C0E0")]
		internal static void CheckEraRange(int era)
		{
		}

		// Token: 0x06001A50 RID: 6736 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001A50")]
		[Address(RVA = "0x86C3A0", Offset = "0x86B7A0", VA = "0x1086C3A0")]
		internal static void CheckYearRange(int year, int era)
		{
		}

		// Token: 0x06001A51 RID: 6737 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001A51")]
		[Address(RVA = "0x86C300", Offset = "0x86B700", VA = "0x1086C300")]
		internal static void CheckYearMonthRange(int year, int month, int era)
		{
		}

		// Token: 0x06001A52 RID: 6738 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001A52")]
		[Address(RVA = "0x86C500", Offset = "0x86B900", VA = "0x1086C500")]
		private static void ConvertGregorianToHijri(DateTime time, ref int HijriYear, ref int HijriMonth, ref int HijriDay)
		{
		}

		// Token: 0x06001A53 RID: 6739 RVA: 0x00011BF8 File Offset: 0x0000FDF8
		[Token(Token = "0x6001A53")]
		[Address(RVA = "0x86CA30", Offset = "0x86BE30", VA = "0x1086CA30", Slot = "29")]
		internal virtual int GetDatePart(DateTime time, int part)
		{
			return 0;
		}

		/// <summary>Calculates the day of the month on which a specified date occurs.</summary>
		/// <param name="time">The date value to read. The <see cref="T:System.Globalization.UmAlQuraCalendar" /> class supports only dates from 04/30/1900 00.00.00 (Gregorian date) through 11/16/2077 23:59:59 (Gregorian date).</param>
		/// <returns>An integer from 1 through 30 that represents the day of the month specified by the <paramref name="time" /> parameter.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="time" /> is outside the range supported by this calendar.</exception>
		// Token: 0x06001A54 RID: 6740 RVA: 0x00011C10 File Offset: 0x0000FE10
		[Token(Token = "0x6001A54")]
		[Address(RVA = "0x86CB70", Offset = "0x86BF70", VA = "0x1086CB70", Slot = "11")]
		public override int GetDayOfMonth(DateTime time)
		{
			return 0;
		}

		/// <summary>Calculates the day of the week on which a specified date occurs.</summary>
		/// <param name="time">The date value to read. The <see cref="T:System.Globalization.UmAlQuraCalendar" /> class supports only dates from 04/30/1900 00.00.00 (Gregorian date) through 11/16/2077 23:59:59 (Gregorian date).</param>
		/// <returns>A <see cref="T:System.DayOfWeek" /> value that represents the day of the week specified by the <paramref name="time" /> parameter.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="time" /> is outside the range supported by this calendar.</exception>
		// Token: 0x06001A55 RID: 6741 RVA: 0x00011C28 File Offset: 0x0000FE28
		[Token(Token = "0x6001A55")]
		[Address(RVA = "0x86CBA0", Offset = "0x86BFA0", VA = "0x1086CBA0", Slot = "12")]
		public override DayOfWeek GetDayOfWeek(DateTime time)
		{
			return DayOfWeek.Sunday;
		}

		/// <summary>Calculates the number of days in the specified month of the specified year and era.</summary>
		/// <param name="year">A year.</param>
		/// <param name="month">An integer from 1 through 12 that represents a month.</param>
		/// <param name="era">An era. Specify <see langword="UmAlQuraCalendar.Eras[UmAlQuraCalendar.CurrentEra]" /> or <see cref="F:System.Globalization.UmAlQuraCalendar.UmAlQuraEra" />.</param>
		/// <returns>The number of days in the specified month in the specified year and era. The return value is 29 in a common year and 30 in a leap year.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" />, <paramref name="month" />, or <paramref name="era" /> is outside the range supported by the <see cref="T:System.Globalization.UmAlQuraCalendar" /> class.</exception>
		// Token: 0x06001A56 RID: 6742 RVA: 0x00011C40 File Offset: 0x0000FE40
		[Token(Token = "0x6001A56")]
		[Address(RVA = "0x86CBD0", Offset = "0x86BFD0", VA = "0x1086CBD0", Slot = "13")]
		public override int GetDaysInMonth(int year, int month, int era)
		{
			return 0;
		}

		// Token: 0x06001A57 RID: 6743 RVA: 0x00011C58 File Offset: 0x0000FE58
		[Token(Token = "0x6001A57")]
		[Address(RVA = "0x86CFD0", Offset = "0x86C3D0", VA = "0x1086CFD0")]
		internal static int RealGetDaysInYear(int year)
		{
			return 0;
		}

		/// <summary>Calculates the number of days in the specified year of the specified era.</summary>
		/// <param name="year">A year.</param>
		/// <param name="era">An era. Specify <see langword="UmAlQuraCalendar.Eras[UmAlQuraCalendar.CurrentEra]" /> or <see cref="F:System.Globalization.UmAlQuraCalendar.UmAlQuraEra" />.</param>
		/// <returns>The number of days in the specified year and era. The number of days is 354 in a common year or 355 in a leap year.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" /> or <paramref name="era" /> is outside the range supported by the <see cref="T:System.Globalization.UmAlQuraCalendar" /> class.</exception>
		// Token: 0x06001A58 RID: 6744 RVA: 0x00011C70 File Offset: 0x0000FE70
		[Token(Token = "0x6001A58")]
		[Address(RVA = "0x86CC80", Offset = "0x86C080", VA = "0x1086CC80", Slot = "14")]
		public override int GetDaysInYear(int year, int era)
		{
			return 0;
		}

		/// <summary>Calculates the era in which a specified date occurs.</summary>
		/// <param name="time">The date value to read.</param>
		/// <returns>Always returns the <see cref="F:System.Globalization.UmAlQuraCalendar.UmAlQuraEra" /> value.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="time" /> is outside the range supported by this calendar.</exception>
		// Token: 0x06001A59 RID: 6745 RVA: 0x00011C88 File Offset: 0x0000FE88
		[Token(Token = "0x6001A59")]
		[Address(RVA = "0x86CCE0", Offset = "0x86C0E0", VA = "0x1086CCE0", Slot = "15")]
		public override int GetEra(DateTime time)
		{
			return 0;
		}

		/// <summary>Gets a list of the eras that are supported by the current <see cref="T:System.Globalization.UmAlQuraCalendar" />.</summary>
		/// <returns>An array that consists of a single element having a value that is <see cref="F:System.Globalization.UmAlQuraCalendar.UmAlQuraEra" />.</returns>
		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06001A5A RID: 6746 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000373")]
		public override int[] Eras
		{
			[Token(Token = "0x6001A5A")]
			[Address(RVA = "0x86D5D0", Offset = "0x86C9D0", VA = "0x1086D5D0", Slot = "16")]
			get
			{
				return null;
			}
		}

		/// <summary>Calculates the month in which a specified date occurs.</summary>
		/// <param name="time">The date value to read. The <see cref="T:System.Globalization.UmAlQuraCalendar" /> class supports only dates from 04/30/1900 00.00.00 (Gregorian date) through 11/16/2077 23:59:59 (Gregorian date).</param>
		/// <returns>An integer from 1 through 12 that represents the month in the date specified by the <paramref name="time" /> parameter.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="time" /> is outside the range supported by this calendar.</exception>
		// Token: 0x06001A5B RID: 6747 RVA: 0x00011CA0 File Offset: 0x0000FEA0
		[Token(Token = "0x6001A5B")]
		[Address(RVA = "0x86CD50", Offset = "0x86C150", VA = "0x1086CD50", Slot = "17")]
		public override int GetMonth(DateTime time)
		{
			return 0;
		}

		/// <summary>Calculates the number of months in the specified year of the specified era.</summary>
		/// <param name="year">A year.</param>
		/// <param name="era">An era. Specify <see langword="UmAlQuaraCalendar.Eras[UmAlQuraCalendar.CurrentEra]" /> or <see cref="F:System.Globalization.UmAlQuraCalendar.UmAlQuraEra" />.</param>
		/// <returns>Always 12.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" /> is outside the range supported by this calendar.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="era" /> is outside the range supported by this calendar.</exception>
		// Token: 0x06001A5C RID: 6748 RVA: 0x00011CB8 File Offset: 0x0000FEB8
		[Token(Token = "0x6001A5C")]
		[Address(RVA = "0x86CD80", Offset = "0x86C180", VA = "0x1086CD80", Slot = "18")]
		public override int GetMonthsInYear(int year, int era)
		{
			return 0;
		}

		/// <summary>Calculates the year of a date represented by a specified <see cref="T:System.DateTime" />.</summary>
		/// <param name="time">The date value to read. The <see cref="T:System.Globalization.UmAlQuraCalendar" /> class supports only dates from 04/30/1900 00.00.00 (Gregorian date) through 11/16/2077 23:59:59 (Gregorian date).</param>
		/// <returns>An integer that represents the year specified by the <paramref name="time" /> parameter.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="time" /> is outside the range supported by this calendar.</exception>
		// Token: 0x06001A5D RID: 6749 RVA: 0x00011CD0 File Offset: 0x0000FED0
		[Token(Token = "0x6001A5D")]
		[Address(RVA = "0x86CDE0", Offset = "0x86C1E0", VA = "0x1086CDE0", Slot = "19")]
		public override int GetYear(DateTime time)
		{
			return 0;
		}

		/// <summary>Determines whether the specified year in the specified era is a leap year.</summary>
		/// <param name="year">A year.</param>
		/// <param name="era">An era. Specify <see langword="UmAlQuraCalendar.Eras[UmAlQuraCalendar.CurrentEra]" /> or <see cref="F:System.Globalization.UmAlQuraCalendar.UmAlQuraEra" />.</param>
		/// <returns>
		///   <see langword="true" /> if the specified year is a leap year; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" /> or <paramref name="era" /> is outside the range supported by the <see cref="T:System.Globalization.UmAlQuraCalendar" /> class.</exception>
		// Token: 0x06001A5E RID: 6750 RVA: 0x00011CE8 File Offset: 0x0000FEE8
		[Token(Token = "0x6001A5E")]
		[Address(RVA = "0x86CF50", Offset = "0x86C350", VA = "0x1086CF50", Slot = "21")]
		public override bool IsLeapYear(int year, int era)
		{
			return default(bool);
		}

		/// <summary>Returns a <see cref="T:System.DateTime" /> that is set to the specified date, time, and era.</summary>
		/// <param name="year">A year.</param>
		/// <param name="month">An integer from 1 through 12 that represents a month.</param>
		/// <param name="day">An integer from 1 through 29 that represents a day.</param>
		/// <param name="hour">An integer from 0 through 23 that represents an hour.</param>
		/// <param name="minute">An integer from 0 through 59 that represents a minute.</param>
		/// <param name="second">An integer from 0 through 59 that represents a second.</param>
		/// <param name="millisecond">An integer from 0 through 999 that represents a millisecond.</param>
		/// <param name="era">An era. Specify <see langword="UmAlQuraCalendar.Eras[UmAlQuraCalendar.CurrentEra]" /> or <see cref="F:System.Globalization.UmAlQuraCalendar.UmAlQuraEra" />.</param>
		/// <returns>The <see cref="T:System.DateTime" /> that is set to the specified date and time in the current era.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" />, <paramref name="month" />, <paramref name="day" />, or <paramref name="era" /> is outside the range supported by the <see cref="T:System.Globalization.UmAlQuraCalendar" /> class.  
		/// -or-  
		/// <paramref name="hour" /> is less than zero or greater than 23.  
		/// -or-  
		/// <paramref name="minute" /> is less than zero or greater than 59.  
		/// -or-  
		/// <paramref name="second" /> is less than zero or greater than 59.  
		/// -or-  
		/// <paramref name="millisecond" /> is less than zero or greater than 999.</exception>
		// Token: 0x06001A5F RID: 6751 RVA: 0x00011D00 File Offset: 0x0000FF00
		[Token(Token = "0x6001A5F")]
		[Address(RVA = "0x86D060", Offset = "0x86C460", VA = "0x1086D060", Slot = "22")]
		public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era)
		{
			return default(DateTime);
		}

		/// <summary>Gets or sets the last year of a 100-year range that can be represented by a 2-digit year.</summary>
		/// <returns>The last year of a 100-year range that can be represented by a 2-digit year.</returns>
		/// <exception cref="T:System.InvalidOperationException">This calendar is read-only.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">In a set operation, the Um Al Qura calendar year value is less than 1318 but not 99, or is greater than 1450.</exception>
		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06001A60 RID: 6752 RVA: 0x00011D18 File Offset: 0x0000FF18
		[Token(Token = "0x17000374")]
		public override int TwoDigitYearMax
		{
			[Token(Token = "0x6001A60")]
			[Address(RVA = "0x86D6D0", Offset = "0x86CAD0", VA = "0x1086D6D0", Slot = "27")]
			get
			{
				return 0;
			}
		}

		/// <summary>Converts the specified year to a four-digit year by using the <see cref="P:System.Globalization.UmAlQuraCalendar.TwoDigitYearMax" /> property to determine the appropriate century.</summary>
		/// <param name="year">A 2-digit year from 0 through 99, or a 4-digit Um Al Qura calendar year from 1318 through 1450.</param>
		/// <returns>If the <paramref name="year" /> parameter is a 2-digit year, the return value is the corresponding 4-digit year. If the <paramref name="year" /> parameter is a 4-digit year, the return value is the unchanged <paramref name="year" /> parameter.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" /> is outside the range supported by this calendar.</exception>
		// Token: 0x06001A61 RID: 6753 RVA: 0x00011D30 File Offset: 0x0000FF30
		[Token(Token = "0x6001A61")]
		[Address(RVA = "0x86D270", Offset = "0x86C670", VA = "0x1086D270", Slot = "28")]
		public override int ToFourDigitYear(int year)
		{
			return 0;
		}

		// Token: 0x06001A62 RID: 6754 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001A62")]
		[Address(RVA = "0x86D3A0", Offset = "0x86C7A0", VA = "0x1086D3A0")]
		static UmAlQuraCalendar()
		{
		}

		// Token: 0x04000E90 RID: 3728
		[Token(Token = "0x4000E90")]
		private static readonly UmAlQuraCalendar.DateMapping[] HijriYearInfo;

		// Token: 0x04000E91 RID: 3729
		[Token(Token = "0x4000E91")]
		internal static DateTime minDate;

		// Token: 0x04000E92 RID: 3730
		[Token(Token = "0x4000E92")]
		internal static DateTime maxDate;

		// Token: 0x020002E2 RID: 738
		[Token(Token = "0x20002E2")]
		internal struct DateMapping
		{
			// Token: 0x06001A63 RID: 6755 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001A63")]
			[Address(RVA = "0x85D750", Offset = "0x85CB50", VA = "0x1085D750")]
			internal DateMapping(int MonthsLengthFlags, int GYear, int GMonth, int GDay)
			{
			}

			// Token: 0x04000E93 RID: 3731
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000E93")]
			internal int HijriMonthsLengthFlags;

			// Token: 0x04000E94 RID: 3732
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000E94")]
			internal DateTime GregorianDate;
		}
	}
}
