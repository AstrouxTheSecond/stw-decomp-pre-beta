using System;
using Cpp2IlInjected;

namespace System.Globalization
{
	/// <summary>the Taiwan calendar.</summary>
	// Token: 0x020002D2 RID: 722
	[Token(Token = "0x20002D2")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class TaiwanCalendar : Calendar
	{
		// Token: 0x060019C8 RID: 6600 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60019C8")]
		[Address(RVA = "0x864730", Offset = "0x863B30", VA = "0x10864730")]
		internal static Calendar GetDefaultInstance()
		{
			return null;
		}

		/// <summary>Gets the earliest date and time supported by the <see cref="T:System.Globalization.TaiwanCalendar" /> class.</summary>
		/// <returns>The earliest date and time supported by the <see cref="T:System.Globalization.TaiwanCalendar" /> class, which is equivalent to the first moment of January 1, 1912 C.E. in the Gregorian calendar.</returns>
		// Token: 0x17000355 RID: 853
		// (get) Token: 0x060019C9 RID: 6601 RVA: 0x000113E8 File Offset: 0x0000F5E8
		[Token(Token = "0x17000355")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public override DateTime MinSupportedDateTime
		{
			[Token(Token = "0x60019C9")]
			[Address(RVA = "0x864BF0", Offset = "0x863FF0", VA = "0x10864BF0", Slot = "5")]
			get
			{
				return default(DateTime);
			}
		}

		/// <summary>Gets the latest date and time supported by the <see cref="T:System.Globalization.TaiwanCalendar" /> class.</summary>
		/// <returns>The latest date and time supported by the <see cref="T:System.Globalization.TaiwanCalendar" /> class, which is equivalent to the last moment of December 31, 9999 C.E. in the Gregorian calendar.</returns>
		// Token: 0x17000356 RID: 854
		// (get) Token: 0x060019CA RID: 6602 RVA: 0x00011400 File Offset: 0x0000F600
		[Token(Token = "0x17000356")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public override DateTime MaxSupportedDateTime
		{
			[Token(Token = "0x60019CA")]
			[Address(RVA = "0x864BA0", Offset = "0x863FA0", VA = "0x10864BA0", Slot = "6")]
			get
			{
				return default(DateTime);
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Globalization.TaiwanCalendar" /> class.</summary>
		/// <exception cref="T:System.TypeInitializationException">Unable to initialize a <see cref="T:System.Globalization.TaiwanCalendar" /> object because of missing culture information.</exception>
		// Token: 0x060019CB RID: 6603 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60019CB")]
		[Address(RVA = "0x864A30", Offset = "0x863E30", VA = "0x10864A30")]
		public TaiwanCalendar()
		{
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x060019CC RID: 6604 RVA: 0x00011418 File Offset: 0x0000F618
		[Token(Token = "0x17000357")]
		internal override int ID
		{
			[Token(Token = "0x60019CC")]
			[Address(RVA = "0x384DC0", Offset = "0x3841C0", VA = "0x10384DC0", Slot = "7")]
			get
			{
				return 0;
			}
		}

		/// <summary>Returns the number of days in the specified month in the specified year in the specified era.</summary>
		/// <param name="year">An integer that represents the year.</param>
		/// <param name="month">An integer from 1 to 12 that represents the month.</param>
		/// <param name="era">An integer that represents the era.</param>
		/// <returns>The number of days in the specified month in the specified year in the specified era.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" /> is outside the range supported by the calendar.  
		/// -or-  
		/// <paramref name="month" /> is outside the range supported by the calendar.  
		/// -or-  
		/// <paramref name="era" /> is outside the range supported by the calendar.</exception>
		// Token: 0x060019CD RID: 6605 RVA: 0x00011430 File Offset: 0x0000F630
		[Token(Token = "0x60019CD")]
		[Address(RVA = "0x8622D0", Offset = "0x8616D0", VA = "0x108622D0", Slot = "13")]
		public override int GetDaysInMonth(int year, int month, int era)
		{
			return 0;
		}

		/// <summary>Returns the number of days in the specified year in the specified era.</summary>
		/// <param name="year">An integer that represents the year.</param>
		/// <param name="era">An integer that represents the era.</param>
		/// <returns>The number of days in the specified year in the specified era.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" /> is outside the range supported by the calendar.  
		/// -or-  
		/// <paramref name="era" /> is outside the range supported by the calendar.</exception>
		// Token: 0x060019CE RID: 6606 RVA: 0x00011448 File Offset: 0x0000F648
		[Token(Token = "0x60019CE")]
		[Address(RVA = "0x862300", Offset = "0x861700", VA = "0x10862300", Slot = "14")]
		public override int GetDaysInYear(int year, int era)
		{
			return 0;
		}

		/// <summary>Returns the day of the month in the specified <see cref="T:System.DateTime" />.</summary>
		/// <param name="time">The <see cref="T:System.DateTime" /> to read.</param>
		/// <returns>An integer from 1 to 31 that represents the day of the month in the specified <see cref="T:System.DateTime" />.</returns>
		// Token: 0x060019CF RID: 6607 RVA: 0x00011460 File Offset: 0x0000F660
		[Token(Token = "0x60019CF")]
		[Address(RVA = "0x862270", Offset = "0x861670", VA = "0x10862270", Slot = "11")]
		public override int GetDayOfMonth(DateTime time)
		{
			return 0;
		}

		/// <summary>Returns the day of the week in the specified <see cref="T:System.DateTime" />.</summary>
		/// <param name="time">The <see cref="T:System.DateTime" /> to read.</param>
		/// <returns>A <see cref="T:System.DayOfWeek" /> value that represents the day of the week in the specified <see cref="T:System.DateTime" />.</returns>
		// Token: 0x060019D0 RID: 6608 RVA: 0x00011478 File Offset: 0x0000F678
		[Token(Token = "0x60019D0")]
		[Address(RVA = "0x8622A0", Offset = "0x8616A0", VA = "0x108622A0", Slot = "12")]
		public override DayOfWeek GetDayOfWeek(DateTime time)
		{
			return DayOfWeek.Sunday;
		}

		/// <summary>Returns the number of months in the specified year in the specified era.</summary>
		/// <param name="year">An integer that represents the year.</param>
		/// <param name="era">An integer that represents the era.</param>
		/// <returns>The number of months in the specified year in the specified era.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" /> is outside the range supported by the calendar.  
		/// -or-  
		/// <paramref name="era" /> is outside the range supported by the calendar.</exception>
		// Token: 0x060019D1 RID: 6609 RVA: 0x00011490 File Offset: 0x0000F690
		[Token(Token = "0x60019D1")]
		[Address(RVA = "0x862780", Offset = "0x861B80", VA = "0x10862780", Slot = "18")]
		public override int GetMonthsInYear(int year, int era)
		{
			return 0;
		}

		/// <summary>Returns the era in the specified <see cref="T:System.DateTime" />.</summary>
		/// <param name="time">The <see cref="T:System.DateTime" /> to read.</param>
		/// <returns>An integer that represents the era in the specified <see cref="T:System.DateTime" />.</returns>
		// Token: 0x060019D2 RID: 6610 RVA: 0x000114A8 File Offset: 0x0000F6A8
		[Token(Token = "0x60019D2")]
		[Address(RVA = "0x862720", Offset = "0x861B20", VA = "0x10862720", Slot = "15")]
		public override int GetEra(DateTime time)
		{
			return 0;
		}

		/// <summary>Returns the month in the specified <see cref="T:System.DateTime" />.</summary>
		/// <param name="time">The <see cref="T:System.DateTime" /> to read.</param>
		/// <returns>An integer from 1 to 12 that represents the month in the specified <see cref="T:System.DateTime" />.</returns>
		// Token: 0x060019D3 RID: 6611 RVA: 0x000114C0 File Offset: 0x0000F6C0
		[Token(Token = "0x60019D3")]
		[Address(RVA = "0x862750", Offset = "0x861B50", VA = "0x10862750", Slot = "17")]
		public override int GetMonth(DateTime time)
		{
			return 0;
		}

		/// <summary>Returns the year in the specified <see cref="T:System.DateTime" />.</summary>
		/// <param name="time">The <see cref="T:System.DateTime" /> to read.</param>
		/// <returns>An integer that represents the year in the specified <see cref="T:System.DateTime" />.</returns>
		// Token: 0x060019D4 RID: 6612 RVA: 0x000114D8 File Offset: 0x0000F6D8
		[Token(Token = "0x60019D4")]
		[Address(RVA = "0x8627B0", Offset = "0x861BB0", VA = "0x108627B0", Slot = "19")]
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
		///   <paramref name="year" /> is outside the range supported by the calendar.  
		/// -or-  
		/// <paramref name="era" /> is outside the range supported by the calendar.</exception>
		// Token: 0x060019D5 RID: 6613 RVA: 0x000114F0 File Offset: 0x0000F6F0
		[Token(Token = "0x60019D5")]
		[Address(RVA = "0x8627E0", Offset = "0x861BE0", VA = "0x108627E0", Slot = "21")]
		public override bool IsLeapYear(int year, int era)
		{
			return default(bool);
		}

		/// <summary>Returns a <see cref="T:System.DateTime" /> that is set to the specified date and time in the specified era.</summary>
		/// <param name="year">An integer that represents the year.</param>
		/// <param name="month">An integer from 1 to 12 that represents the month.</param>
		/// <param name="day">An integer from 1 to 31 that represents the day.</param>
		/// <param name="hour">An integer from 0 to 23 that represents the hour.</param>
		/// <param name="minute">An integer from 0 to 59 that represents the minute.</param>
		/// <param name="second">An integer from 0 to 59 that represents the second.</param>
		/// <param name="millisecond">An integer from 0 to 999 that represents the millisecond.</param>
		/// <param name="era">An integer that represents the era.</param>
		/// <returns>The <see cref="T:System.DateTime" /> that is set to the specified date and time in the current era.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" /> is outside the range supported by the calendar.  
		/// -or-  
		/// <paramref name="month" /> is outside the range supported by the calendar.  
		/// -or-  
		/// <paramref name="day" /> is outside the range supported by the calendar.  
		/// -or-  
		/// <paramref name="hour" /> is less than zero or greater than 23.  
		/// -or-  
		/// <paramref name="minute" /> is less than zero or greater than 59.  
		/// -or-  
		/// <paramref name="second" /> is less than zero or greater than 59.  
		/// -or-  
		/// <paramref name="millisecond" /> is less than zero or greater than 999.  
		/// -or-  
		/// <paramref name="era" /> is outside the range supported by the calendar.</exception>
		// Token: 0x060019D6 RID: 6614 RVA: 0x00011508 File Offset: 0x0000F708
		[Token(Token = "0x60019D6")]
		[Address(RVA = "0x862840", Offset = "0x861C40", VA = "0x10862840", Slot = "22")]
		public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era)
		{
			return default(DateTime);
		}

		/// <summary>Gets the list of eras in the <see cref="T:System.Globalization.TaiwanCalendar" />.</summary>
		/// <returns>An array that consists of a single element for which the value is always the current era.</returns>
		// Token: 0x17000358 RID: 856
		// (get) Token: 0x060019D7 RID: 6615 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000358")]
		public override int[] Eras
		{
			[Token(Token = "0x60019D7")]
			[Address(RVA = "0x862B80", Offset = "0x861F80", VA = "0x10862B80", Slot = "16")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the last year of a 100-year range that can be represented by a 2-digit year.</summary>
		/// <returns>The last year of a 100-year range that can be represented by a 2-digit year.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value specified in a set operation is less than 99.  
		///  -or-  
		///  The value specified in a set operation is greater than <see langword="MaxSupportedDateTime.Year" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">In a set operation, the current instance is read-only.</exception>
		// Token: 0x17000359 RID: 857
		// (get) Token: 0x060019D8 RID: 6616 RVA: 0x00011520 File Offset: 0x0000F720
		[Token(Token = "0x17000359")]
		public override int TwoDigitYearMax
		{
			[Token(Token = "0x60019D8")]
			[Address(RVA = "0x862C50", Offset = "0x862050", VA = "0x10862C50", Slot = "27")]
			get
			{
				return 0;
			}
		}

		/// <summary>Converts the specified year to a four-digit year by using the <see cref="P:System.Globalization.TaiwanCalendar.TwoDigitYearMax" /> property to determine the appropriate century.</summary>
		/// <param name="year">A two-digit or four-digit integer that represents the year to convert.</param>
		/// <returns>An integer that contains the four-digit representation of <paramref name="year" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" /> is outside the range supported by the calendar.</exception>
		// Token: 0x060019D9 RID: 6617 RVA: 0x00011538 File Offset: 0x0000F738
		[Token(Token = "0x60019D9")]
		[Address(RVA = "0x864800", Offset = "0x863C00", VA = "0x10864800", Slot = "28")]
		public override int ToFourDigitYear(int year)
		{
			return 0;
		}

		// Token: 0x060019DA RID: 6618 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60019DA")]
		[Address(RVA = "0x864940", Offset = "0x863D40", VA = "0x10864940")]
		static TaiwanCalendar()
		{
		}

		// Token: 0x04000E43 RID: 3651
		[Token(Token = "0x4000E43")]
		internal static EraInfo[] taiwanEraInfo;

		// Token: 0x04000E44 RID: 3652
		[Token(Token = "0x4000E44")]
		internal static Calendar s_defaultInstance;

		// Token: 0x04000E45 RID: 3653
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000E45")]
		internal GregorianCalendarHelper helper;

		// Token: 0x04000E46 RID: 3654
		[Token(Token = "0x4000E46")]
		internal static readonly DateTime calendarMinValue;
	}
}
