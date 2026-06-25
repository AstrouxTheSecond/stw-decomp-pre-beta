using System;
using Cpp2IlInjected;

namespace System.Globalization
{
	/// <summary>Represents the Hijri calendar.</summary>
	// Token: 0x020002CD RID: 717
	[Token(Token = "0x20002CD")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class HijriCalendar : Calendar
	{
		/// <summary>Gets the earliest date and time supported by this calendar.</summary>
		/// <returns>The earliest date and time supported by the <see cref="T:System.Globalization.HijriCalendar" /> type, which is equivalent to the first moment of July 18, 622 C.E. in the Gregorian calendar.</returns>
		// Token: 0x1700032E RID: 814
		// (get) Token: 0x0600196D RID: 6509 RVA: 0x00010FB0 File Offset: 0x0000F1B0
		[Token(Token = "0x1700032E")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public override DateTime MinSupportedDateTime
		{
			[Token(Token = "0x600196D")]
			[Address(RVA = "0xA826F0", Offset = "0xA81AF0", VA = "0x10A826F0", Slot = "5")]
			get
			{
				return default(DateTime);
			}
		}

		/// <summary>Gets the latest date and time supported by this calendar.</summary>
		/// <returns>The latest date and time supported by the <see cref="T:System.Globalization.HijriCalendar" /> type, which is equivalent to the last moment of December 31, 9999 C.E. in the Gregorian calendar.</returns>
		// Token: 0x1700032F RID: 815
		// (get) Token: 0x0600196E RID: 6510 RVA: 0x00010FC8 File Offset: 0x0000F1C8
		[Token(Token = "0x1700032F")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public override DateTime MaxSupportedDateTime
		{
			[Token(Token = "0x600196E")]
			[Address(RVA = "0xA826A0", Offset = "0xA81AA0", VA = "0x10A826A0", Slot = "6")]
			get
			{
				return default(DateTime);
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Globalization.HijriCalendar" /> class.</summary>
		// Token: 0x0600196F RID: 6511 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600196F")]
		[Address(RVA = "0xA825A0", Offset = "0xA819A0", VA = "0x10A825A0")]
		public HijriCalendar()
		{
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06001970 RID: 6512 RVA: 0x00010FE0 File Offset: 0x0000F1E0
		[Token(Token = "0x17000330")]
		internal override int ID
		{
			[Token(Token = "0x6001970")]
			[Address(RVA = "0x5B4590", Offset = "0x5B3990", VA = "0x105B4590", Slot = "7")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06001971 RID: 6513 RVA: 0x00010FF8 File Offset: 0x0000F1F8
		[Token(Token = "0x6001971")]
		[Address(RVA = "0xA81970", Offset = "0xA80D70", VA = "0x10A81970")]
		private long GetAbsoluteDateHijri(int y, int m, int d)
		{
			return 0L;
		}

		// Token: 0x06001972 RID: 6514 RVA: 0x00011010 File Offset: 0x0000F210
		[Token(Token = "0x6001972")]
		[Address(RVA = "0xA818D0", Offset = "0xA80CD0", VA = "0x10A818D0")]
		private long DaysUpToHijriYear(int HijriYear)
		{
			return 0L;
		}

		/// <summary>Gets or sets the number of days to add or subtract from the calendar to accommodate the variances in the start and the end of Ramadan and to accommodate the date difference between countries/regions.</summary>
		/// <returns>An integer from -2 to 2 that represents the number of days to add or subtract from the calendar.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The property is being set to an invalid value.</exception>
		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06001973 RID: 6515 RVA: 0x00011028 File Offset: 0x0000F228
		[Token(Token = "0x17000331")]
		public int HijriAdjustment
		{
			[Token(Token = "0x6001973")]
			[Address(RVA = "0xA82640", Offset = "0xA81A40", VA = "0x10A82640")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06001974 RID: 6516 RVA: 0x00011040 File Offset: 0x0000F240
		[Token(Token = "0x6001974")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20")]
		private static int GetAdvanceHijriDate()
		{
			return 0;
		}

		// Token: 0x06001975 RID: 6517 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001975")]
		[Address(RVA = "0xA81420", Offset = "0xA80820", VA = "0x10A81420")]
		internal static void CheckTicksRange(long ticks)
		{
		}

		// Token: 0x06001976 RID: 6518 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001976")]
		[Address(RVA = "0xA81380", Offset = "0xA80780", VA = "0x10A81380")]
		internal static void CheckEraRange(int era)
		{
		}

		// Token: 0x06001977 RID: 6519 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001977")]
		[Address(RVA = "0xA81740", Offset = "0xA80B40", VA = "0x10A81740")]
		internal static void CheckYearRange(int year, int era)
		{
		}

		// Token: 0x06001978 RID: 6520 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001978")]
		[Address(RVA = "0xA815F0", Offset = "0xA809F0", VA = "0x10A815F0")]
		internal static void CheckYearMonthRange(int year, int month, int era)
		{
		}

		// Token: 0x06001979 RID: 6521 RVA: 0x00011058 File Offset: 0x0000F258
		[Token(Token = "0x6001979")]
		[Address(RVA = "0xA81A80", Offset = "0xA80E80", VA = "0x10A81A80", Slot = "29")]
		internal virtual int GetDatePart(long ticks, int part)
		{
			return 0;
		}

		/// <summary>Returns the day of the month in the specified <see cref="T:System.DateTime" />.</summary>
		/// <param name="time">The <see cref="T:System.DateTime" /> to read.</param>
		/// <returns>An integer from 1 to 30 that represents the day of the month in the specified <see cref="T:System.DateTime" />.</returns>
		// Token: 0x0600197A RID: 6522 RVA: 0x00011070 File Offset: 0x0000F270
		[Token(Token = "0x600197A")]
		[Address(RVA = "0xA7EFF0", Offset = "0xA7E3F0", VA = "0x10A7EFF0", Slot = "11")]
		public override int GetDayOfMonth(DateTime time)
		{
			return 0;
		}

		/// <summary>Returns the day of the week in the specified <see cref="T:System.DateTime" />.</summary>
		/// <param name="time">The <see cref="T:System.DateTime" /> to read.</param>
		/// <returns>A <see cref="T:System.DayOfWeek" /> value that represents the day of the week in the specified <see cref="T:System.DateTime" />.</returns>
		// Token: 0x0600197B RID: 6523 RVA: 0x00011088 File Offset: 0x0000F288
		[Token(Token = "0x600197B")]
		[Address(RVA = "0x86CBA0", Offset = "0x86BFA0", VA = "0x1086CBA0", Slot = "12")]
		public override DayOfWeek GetDayOfWeek(DateTime time)
		{
			return DayOfWeek.Sunday;
		}

		/// <summary>Returns the number of days in the specified month of the specified year and era.</summary>
		/// <param name="year">An integer that represents the year.</param>
		/// <param name="month">An integer from 1 to 12 that represents the month.</param>
		/// <param name="era">An integer that represents the era.</param>
		/// <returns>The number of days in the specified month in the specified year in the specified era.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="era" /> is outside the range supported by this calendar.  
		/// -or-  
		/// <paramref name="year" /> is outside the range supported by this calendar.  
		/// -or-  
		/// <paramref name="month" /> is outside the range supported by this calendar.</exception>
		// Token: 0x0600197C RID: 6524 RVA: 0x000110A0 File Offset: 0x0000F2A0
		[Token(Token = "0x600197C")]
		[Address(RVA = "0xA81D70", Offset = "0xA81170", VA = "0x10A81D70", Slot = "13")]
		public override int GetDaysInMonth(int year, int month, int era)
		{
			return 0;
		}

		/// <summary>Returns the number of days in the specified year and era.</summary>
		/// <param name="year">An integer that represents the year.</param>
		/// <param name="era">An integer that represents the era.</param>
		/// <returns>The number of days in the specified year and era. The number of days is 354 in a common year or 355 in a leap year.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" /> or <paramref name="era" /> is outside the range supported by this calendar.</exception>
		// Token: 0x0600197D RID: 6525 RVA: 0x000110B8 File Offset: 0x0000F2B8
		[Token(Token = "0x600197D")]
		[Address(RVA = "0xA81F40", Offset = "0xA81340", VA = "0x10A81F40", Slot = "14")]
		public override int GetDaysInYear(int year, int era)
		{
			return 0;
		}

		/// <summary>Returns the era in the specified <see cref="T:System.DateTime" />.</summary>
		/// <param name="time">The <see cref="T:System.DateTime" /> to read.</param>
		/// <returns>An integer that represents the era in the specified <see cref="T:System.DateTime" />.</returns>
		// Token: 0x0600197E RID: 6526 RVA: 0x000110D0 File Offset: 0x0000F2D0
		[Token(Token = "0x600197E")]
		[Address(RVA = "0xA81FC0", Offset = "0xA813C0", VA = "0x10A81FC0", Slot = "15")]
		public override int GetEra(DateTime time)
		{
			return 0;
		}

		/// <summary>Gets the list of eras in the <see cref="T:System.Globalization.HijriCalendar" />.</summary>
		/// <returns>An array of integers that represents the eras in the <see cref="T:System.Globalization.HijriCalendar" />.</returns>
		// Token: 0x17000332 RID: 818
		// (get) Token: 0x0600197F RID: 6527 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000332")]
		public override int[] Eras
		{
			[Token(Token = "0x600197F")]
			[Address(RVA = "0xA825C0", Offset = "0xA819C0", VA = "0x10A825C0", Slot = "16")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns the month in the specified <see cref="T:System.DateTime" />.</summary>
		/// <param name="time">The <see cref="T:System.DateTime" /> to read.</param>
		/// <returns>An integer from 1 to 12 that represents the month in the specified <see cref="T:System.DateTime" />.</returns>
		// Token: 0x06001980 RID: 6528 RVA: 0x000110E8 File Offset: 0x0000F2E8
		[Token(Token = "0x6001980")]
		[Address(RVA = "0xA7F480", Offset = "0xA7E880", VA = "0x10A7F480", Slot = "17")]
		public override int GetMonth(DateTime time)
		{
			return 0;
		}

		/// <summary>Returns the number of months in the specified year and era.</summary>
		/// <param name="year">An integer that represents the year.</param>
		/// <param name="era">An integer that represents the era.</param>
		/// <returns>The number of months in the specified year and era.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="era" /> is outside the range supported by this calendar.  
		/// -or-  
		/// <paramref name="year" /> is outside the range supported by this calendar.</exception>
		// Token: 0x06001981 RID: 6529 RVA: 0x00011100 File Offset: 0x0000F300
		[Token(Token = "0x6001981")]
		[Address(RVA = "0xA82030", Offset = "0xA81430", VA = "0x10A82030", Slot = "18")]
		public override int GetMonthsInYear(int year, int era)
		{
			return 0;
		}

		/// <summary>Returns the year in the specified <see cref="T:System.DateTime" />.</summary>
		/// <param name="time">The <see cref="T:System.DateTime" /> to read.</param>
		/// <returns>An integer that represents the year in the specified <see cref="T:System.DateTime" />.</returns>
		// Token: 0x06001982 RID: 6530 RVA: 0x00011118 File Offset: 0x0000F318
		[Token(Token = "0x6001982")]
		[Address(RVA = "0xA7F5E0", Offset = "0xA7E9E0", VA = "0x10A7F5E0", Slot = "19")]
		public override int GetYear(DateTime time)
		{
			return 0;
		}

		/// <summary>Determines whether the specified year in the specified era is a leap year.</summary>
		/// <param name="year">An integer that represents the year.</param>
		/// <param name="era">An integer that represents the era.</param>
		/// <returns>
		///   <see langword="true" /> if the specified year is a leap year; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="era" /> is outside the range supported by this calendar.  
		/// -or-  
		/// <paramref name="year" /> is outside the range supported by this calendar.</exception>
		// Token: 0x06001983 RID: 6531 RVA: 0x00011130 File Offset: 0x0000F330
		[Token(Token = "0x6001983")]
		[Address(RVA = "0xA82090", Offset = "0xA81490", VA = "0x10A82090", Slot = "21")]
		public override bool IsLeapYear(int year, int era)
		{
			return default(bool);
		}

		/// <summary>Returns a <see cref="T:System.DateTime" /> that is set to the specified date, time, and era.</summary>
		/// <param name="year">An integer that represents the year.</param>
		/// <param name="month">An integer from 1 to 12 that represents the month.</param>
		/// <param name="day">An integer from 1 to 30 that represents the day.</param>
		/// <param name="hour">An integer from 0 to 23 that represents the hour.</param>
		/// <param name="minute">An integer from 0 to 59 that represents the minute.</param>
		/// <param name="second">An integer from 0 to 59 that represents the second.</param>
		/// <param name="millisecond">An integer from 0 to 999 that represents the millisecond.</param>
		/// <param name="era">An integer that represents the era.</param>
		/// <returns>The <see cref="T:System.DateTime" /> that is set to the specified date and time in the current era.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="era" /> is outside the range supported by this calendar.  
		/// -or-  
		/// <paramref name="year" /> is outside the range supported by this calendar.  
		/// -or-  
		/// <paramref name="month" /> is outside the range supported by this calendar.  
		/// -or-  
		/// <paramref name="day" /> is outside the range supported by this calendar.  
		/// -or-  
		/// <paramref name="hour" /> is less than zero or greater than 23.  
		/// -or-  
		/// <paramref name="minute" /> is less than zero or greater than 59.  
		/// -or-  
		/// <paramref name="second" /> is less than zero or greater than 59.  
		/// -or-  
		/// <paramref name="millisecond" /> is less than zero or greater than 999.</exception>
		// Token: 0x06001984 RID: 6532 RVA: 0x00011148 File Offset: 0x0000F348
		[Token(Token = "0x6001984")]
		[Address(RVA = "0xA82100", Offset = "0xA81500", VA = "0x10A82100", Slot = "22")]
		public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era)
		{
			return default(DateTime);
		}

		/// <summary>Gets or sets the last year of a 100-year range that can be represented by a 2-digit year.</summary>
		/// <returns>The last year of a 100-year range that can be represented by a 2-digit year.</returns>
		/// <exception cref="T:System.InvalidOperationException">This calendar is read-only.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value in a set operation is less than 100 or greater than 9666.</exception>
		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06001985 RID: 6533 RVA: 0x00011160 File Offset: 0x0000F360
		[Token(Token = "0x17000333")]
		public override int TwoDigitYearMax
		{
			[Token(Token = "0x6001985")]
			[Address(RVA = "0x86D6D0", Offset = "0x86CAD0", VA = "0x1086D6D0", Slot = "27")]
			get
			{
				return 0;
			}
		}

		/// <summary>Converts the specified year to a four-digit year by using the <see cref="P:System.Globalization.HijriCalendar.TwoDigitYearMax" /> property to determine the appropriate century.</summary>
		/// <param name="year">A two-digit or four-digit integer that represents the year to convert.</param>
		/// <returns>An integer that contains the four-digit representation of <paramref name="year" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" /> is outside the range supported by this calendar.</exception>
		// Token: 0x06001986 RID: 6534 RVA: 0x00011178 File Offset: 0x0000F378
		[Token(Token = "0x6001986")]
		[Address(RVA = "0xA823A0", Offset = "0xA817A0", VA = "0x10A823A0", Slot = "28")]
		public override int ToFourDigitYear(int year)
		{
			return 0;
		}

		// Token: 0x06001987 RID: 6535 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001987")]
		[Address(RVA = "0xA824D0", Offset = "0xA818D0", VA = "0x10A824D0")]
		static HijriCalendar()
		{
		}

		/// <summary>Represents the current era. This field is constant.</summary>
		// Token: 0x04000E02 RID: 3586
		[Token(Token = "0x4000E02")]
		public static readonly int HijriEra;

		// Token: 0x04000E03 RID: 3587
		[Token(Token = "0x4000E03")]
		internal static readonly int[] HijriMonthDays;

		// Token: 0x04000E04 RID: 3588
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000E04")]
		private int m_HijriAdvance;

		// Token: 0x04000E05 RID: 3589
		[Token(Token = "0x4000E05")]
		internal static readonly DateTime calendarMinValue;

		// Token: 0x04000E06 RID: 3590
		[Token(Token = "0x4000E06")]
		internal static readonly DateTime calendarMaxValue;
	}
}
