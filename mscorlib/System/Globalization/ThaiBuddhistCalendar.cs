using System;
using Cpp2IlInjected;

namespace System.Globalization
{
	/// <summary>Represents the Thai Buddhist calendar.</summary>
	// Token: 0x020002D4 RID: 724
	[Token(Token = "0x20002D4")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class ThaiBuddhistCalendar : Calendar
	{
		/// <summary>Gets the earliest date and time supported by the <see cref="T:System.Globalization.ThaiBuddhistCalendar" /> class.</summary>
		/// <returns>The earliest date and time supported by the <see cref="T:System.Globalization.ThaiBuddhistCalendar" /> class, which is equivalent to the first moment of January 1, 0001 C.E. in the Gregorian calendar.</returns>
		// Token: 0x1700035D RID: 861
		// (get) Token: 0x060019FF RID: 6655 RVA: 0x00011730 File Offset: 0x0000F930
		[Token(Token = "0x1700035D")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public override DateTime MinSupportedDateTime
		{
			[Token(Token = "0x60019FF")]
			[Address(RVA = "0x866BF0", Offset = "0x865FF0", VA = "0x10866BF0", Slot = "5")]
			get
			{
				return default(DateTime);
			}
		}

		/// <summary>Gets the latest date and time supported by the <see cref="T:System.Globalization.ThaiBuddhistCalendar" /> class.</summary>
		/// <returns>The latest date and time supported by the <see cref="T:System.Globalization.ThaiBuddhistCalendar" /> class, which is equivalent to the last moment of December 31, 9999 C.E. in the Gregorian calendar.</returns>
		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06001A00 RID: 6656 RVA: 0x00011748 File Offset: 0x0000F948
		[Token(Token = "0x1700035E")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public override DateTime MaxSupportedDateTime
		{
			[Token(Token = "0x6001A00")]
			[Address(RVA = "0x866BA0", Offset = "0x865FA0", VA = "0x10866BA0", Slot = "6")]
			get
			{
				return default(DateTime);
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Globalization.ThaiBuddhistCalendar" /> class.</summary>
		// Token: 0x06001A01 RID: 6657 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001A01")]
		[Address(RVA = "0x866B20", Offset = "0x865F20", VA = "0x10866B20")]
		public ThaiBuddhistCalendar()
		{
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06001A02 RID: 6658 RVA: 0x00011760 File Offset: 0x0000F960
		[Token(Token = "0x1700035F")]
		internal override int ID
		{
			[Token(Token = "0x6001A02")]
			[Address(RVA = "0x1F03C0", Offset = "0x1EF7C0", VA = "0x101F03C0", Slot = "7")]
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
		// Token: 0x06001A03 RID: 6659 RVA: 0x00011778 File Offset: 0x0000F978
		[Token(Token = "0x6001A03")]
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
		// Token: 0x06001A04 RID: 6660 RVA: 0x00011790 File Offset: 0x0000F990
		[Token(Token = "0x6001A04")]
		[Address(RVA = "0x862300", Offset = "0x861700", VA = "0x10862300", Slot = "14")]
		public override int GetDaysInYear(int year, int era)
		{
			return 0;
		}

		/// <summary>Returns the day of the month in the specified <see cref="T:System.DateTime" />.</summary>
		/// <param name="time">The <see cref="T:System.DateTime" /> to read.</param>
		/// <returns>An integer from 1 to 31 that represents the day of the month in the specified <see cref="T:System.DateTime" />.</returns>
		// Token: 0x06001A05 RID: 6661 RVA: 0x000117A8 File Offset: 0x0000F9A8
		[Token(Token = "0x6001A05")]
		[Address(RVA = "0x862270", Offset = "0x861670", VA = "0x10862270", Slot = "11")]
		public override int GetDayOfMonth(DateTime time)
		{
			return 0;
		}

		/// <summary>Returns the day of the week in the specified <see cref="T:System.DateTime" />.</summary>
		/// <param name="time">The <see cref="T:System.DateTime" /> to read.</param>
		/// <returns>A <see cref="T:System.DayOfWeek" /> value that represents the day of the week in the specified <see cref="T:System.DateTime" />.</returns>
		// Token: 0x06001A06 RID: 6662 RVA: 0x000117C0 File Offset: 0x0000F9C0
		[Token(Token = "0x6001A06")]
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
		// Token: 0x06001A07 RID: 6663 RVA: 0x000117D8 File Offset: 0x0000F9D8
		[Token(Token = "0x6001A07")]
		[Address(RVA = "0x862780", Offset = "0x861B80", VA = "0x10862780", Slot = "18")]
		public override int GetMonthsInYear(int year, int era)
		{
			return 0;
		}

		/// <summary>Returns the era in the specified <see cref="T:System.DateTime" />.</summary>
		/// <param name="time">The <see cref="T:System.DateTime" /> to read.</param>
		/// <returns>An integer that represents the era in the specified <see cref="T:System.DateTime" />.</returns>
		// Token: 0x06001A08 RID: 6664 RVA: 0x000117F0 File Offset: 0x0000F9F0
		[Token(Token = "0x6001A08")]
		[Address(RVA = "0x862720", Offset = "0x861B20", VA = "0x10862720", Slot = "15")]
		public override int GetEra(DateTime time)
		{
			return 0;
		}

		/// <summary>Returns the month in the specified <see cref="T:System.DateTime" />.</summary>
		/// <param name="time">The <see cref="T:System.DateTime" /> to read.</param>
		/// <returns>An integer from 1 to 12 that represents the month in the specified <see cref="T:System.DateTime" />.</returns>
		// Token: 0x06001A09 RID: 6665 RVA: 0x00011808 File Offset: 0x0000FA08
		[Token(Token = "0x6001A09")]
		[Address(RVA = "0x862750", Offset = "0x861B50", VA = "0x10862750", Slot = "17")]
		public override int GetMonth(DateTime time)
		{
			return 0;
		}

		/// <summary>Returns the year in the specified <see cref="T:System.DateTime" />.</summary>
		/// <param name="time">The <see cref="T:System.DateTime" /> to read.</param>
		/// <returns>An integer that represents the year in the specified <see cref="T:System.DateTime" />.</returns>
		// Token: 0x06001A0A RID: 6666 RVA: 0x00011820 File Offset: 0x0000FA20
		[Token(Token = "0x6001A0A")]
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
		// Token: 0x06001A0B RID: 6667 RVA: 0x00011838 File Offset: 0x0000FA38
		[Token(Token = "0x6001A0B")]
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
		// Token: 0x06001A0C RID: 6668 RVA: 0x00011850 File Offset: 0x0000FA50
		[Token(Token = "0x6001A0C")]
		[Address(RVA = "0x862840", Offset = "0x861C40", VA = "0x10862840", Slot = "22")]
		public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era)
		{
			return default(DateTime);
		}

		/// <summary>Gets the list of eras in the <see cref="T:System.Globalization.ThaiBuddhistCalendar" /> class.</summary>
		/// <returns>An array that consists of a single element having a value that is always the current era.</returns>
		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06001A0D RID: 6669 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000360")]
		public override int[] Eras
		{
			[Token(Token = "0x6001A0D")]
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
		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06001A0E RID: 6670 RVA: 0x00011868 File Offset: 0x0000FA68
		[Token(Token = "0x17000361")]
		public override int TwoDigitYearMax
		{
			[Token(Token = "0x6001A0E")]
			[Address(RVA = "0x866C40", Offset = "0x866040", VA = "0x10866C40", Slot = "27")]
			get
			{
				return 0;
			}
		}

		/// <summary>Converts the specified year to a four-digit year by using the <see cref="P:System.Globalization.ThaiBuddhistCalendar.TwoDigitYearMax" /> property to determine the appropriate century.</summary>
		/// <param name="year">A two-digit or four-digit integer that represents the year to convert.</param>
		/// <returns>An integer that contains the four-digit representation of <paramref name="year" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" /> is outside the range supported by the calendar.</exception>
		// Token: 0x06001A0F RID: 6671 RVA: 0x00011880 File Offset: 0x0000FA80
		[Token(Token = "0x6001A0F")]
		[Address(RVA = "0x8669D0", Offset = "0x865DD0", VA = "0x108669D0", Slot = "28")]
		public override int ToFourDigitYear(int year)
		{
			return 0;
		}

		// Token: 0x06001A10 RID: 6672 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001A10")]
		[Address(RVA = "0x866A70", Offset = "0x865E70", VA = "0x10866A70")]
		static ThaiBuddhistCalendar()
		{
		}

		// Token: 0x04000E53 RID: 3667
		[Token(Token = "0x4000E53")]
		internal static EraInfo[] thaiBuddhistEraInfo;

		// Token: 0x04000E54 RID: 3668
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000E54")]
		internal GregorianCalendarHelper helper;
	}
}
