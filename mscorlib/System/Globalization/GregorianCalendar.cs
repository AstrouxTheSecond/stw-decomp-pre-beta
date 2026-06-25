using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Globalization
{
	/// <summary>Represents the Gregorian calendar.</summary>
	// Token: 0x020002C3 RID: 707
	[Token(Token = "0x20002C3")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class GregorianCalendar : Calendar
	{
		// Token: 0x06001937 RID: 6455 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001937")]
		[Address(RVA = "0xA7F780", Offset = "0xA7EB80", VA = "0x10A7F780")]
		[OnDeserialized]
		private void OnDeserialized(StreamingContext ctx)
		{
		}

		/// <summary>Gets the earliest date and time supported by the <see cref="T:System.Globalization.GregorianCalendar" /> type.</summary>
		/// <returns>The earliest date and time supported by the <see cref="T:System.Globalization.GregorianCalendar" /> type, which is the first moment of January 1, 0001 C.E. and is equivalent to <see cref="F:System.DateTime.MinValue" />.</returns>
		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06001938 RID: 6456 RVA: 0x00010C20 File Offset: 0x0000EE20
		[Token(Token = "0x17000327")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public override DateTime MinSupportedDateTime
		{
			[Token(Token = "0x6001938")]
			[Address(RVA = "0xA7FD10", Offset = "0xA7F110", VA = "0x10A7FD10", Slot = "5")]
			get
			{
				return default(DateTime);
			}
		}

		/// <summary>Gets the latest date and time supported by the <see cref="T:System.Globalization.GregorianCalendar" /> type.</summary>
		/// <returns>The latest date and time supported by the <see cref="T:System.Globalization.GregorianCalendar" /> type, which is the last moment of December 31, 9999 C.E. and is equivalent to <see cref="F:System.DateTime.MaxValue" />.</returns>
		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06001939 RID: 6457 RVA: 0x00010C38 File Offset: 0x0000EE38
		[Token(Token = "0x17000328")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public override DateTime MaxSupportedDateTime
		{
			[Token(Token = "0x6001939")]
			[Address(RVA = "0xA7FCC0", Offset = "0xA7F0C0", VA = "0x10A7FCC0", Slot = "6")]
			get
			{
				return default(DateTime);
			}
		}

		// Token: 0x0600193A RID: 6458 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600193A")]
		[Address(RVA = "0xA7F3B0", Offset = "0xA7E7B0", VA = "0x10A7F3B0")]
		internal static Calendar GetDefaultInstance()
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Globalization.GregorianCalendar" /> class using the default <see cref="T:System.Globalization.GregorianCalendarTypes" /> value.</summary>
		// Token: 0x0600193B RID: 6459 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600193B")]
		[Address(RVA = "0xA7FC40", Offset = "0xA7F040", VA = "0x10A7FC40")]
		public GregorianCalendar()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Globalization.GregorianCalendar" /> class using the specified <see cref="T:System.Globalization.GregorianCalendarTypes" /> value.</summary>
		/// <param name="type">The <see cref="T:System.Globalization.GregorianCalendarTypes" /> value that denotes which language version of the calendar to create.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="type" /> is not a member of the <see cref="T:System.Globalization.GregorianCalendarTypes" /> enumeration.</exception>
		// Token: 0x0600193C RID: 6460 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600193C")]
		[Address(RVA = "0xA7FB40", Offset = "0xA7EF40", VA = "0x10A7FB40")]
		public GregorianCalendar(GregorianCalendarTypes type)
		{
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x0600193D RID: 6461 RVA: 0x00010C50 File Offset: 0x0000EE50
		[Token(Token = "0x17000329")]
		internal override int ID
		{
			[Token(Token = "0x600193D")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570", Slot = "7")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600193E RID: 6462 RVA: 0x00010C68 File Offset: 0x0000EE68
		[Token(Token = "0x600193E")]
		[Address(RVA = "0xA7EE50", Offset = "0xA7E250", VA = "0x10A7EE50", Slot = "29")]
		internal virtual int GetDatePart(long ticks, int part)
		{
			return 0;
		}

		// Token: 0x0600193F RID: 6463 RVA: 0x00010C80 File Offset: 0x0000EE80
		[Token(Token = "0x600193F")]
		[Address(RVA = "0xA7ECA0", Offset = "0xA7E0A0", VA = "0x10A7ECA0")]
		internal static long GetAbsoluteDate(int year, int month, int day)
		{
			return 0L;
		}

		/// <summary>Returns the day of the month in the specified <see cref="T:System.DateTime" />.</summary>
		/// <param name="time">The <see cref="T:System.DateTime" /> to read.</param>
		/// <returns>An integer from 1 to 31 that represents the day of the month in <paramref name="time" />.</returns>
		// Token: 0x06001940 RID: 6464 RVA: 0x00010C98 File Offset: 0x0000EE98
		[Token(Token = "0x6001940")]
		[Address(RVA = "0xA7EFF0", Offset = "0xA7E3F0", VA = "0x10A7EFF0", Slot = "11")]
		public override int GetDayOfMonth(DateTime time)
		{
			return 0;
		}

		/// <summary>Returns the day of the week in the specified <see cref="T:System.DateTime" />.</summary>
		/// <param name="time">The <see cref="T:System.DateTime" /> to read.</param>
		/// <returns>A <see cref="T:System.DayOfWeek" /> value that represents the day of the week in <paramref name="time" />.</returns>
		// Token: 0x06001941 RID: 6465 RVA: 0x00010CB0 File Offset: 0x0000EEB0
		[Token(Token = "0x6001941")]
		[Address(RVA = "0x86CBA0", Offset = "0x86BFA0", VA = "0x1086CBA0", Slot = "12")]
		public override DayOfWeek GetDayOfWeek(DateTime time)
		{
			return DayOfWeek.Sunday;
		}

		/// <summary>Returns the number of days in the specified month in the specified year in the specified era.</summary>
		/// <param name="year">An integer that represents the year.</param>
		/// <param name="month">An integer from 1 to 12 that represents the month.</param>
		/// <param name="era">An integer that represents the era.</param>
		/// <returns>The number of days in the specified month in the specified year in the specified era.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="era" /> is outside the range supported by the calendar.  
		/// -or-  
		/// <paramref name="year" /> is outside the range supported by the calendar.  
		/// -or-  
		/// <paramref name="month" /> is outside the range supported by the calendar.</exception>
		// Token: 0x06001942 RID: 6466 RVA: 0x00010CC8 File Offset: 0x0000EEC8
		[Token(Token = "0x6001942")]
		[Address(RVA = "0xA7F020", Offset = "0xA7E420", VA = "0x10A7F020", Slot = "13")]
		public override int GetDaysInMonth(int year, int month, int era)
		{
			return 0;
		}

		/// <summary>Returns the number of days in the specified year in the specified era.</summary>
		/// <param name="year">An integer that represents the year.</param>
		/// <param name="era">An integer that represents the era.</param>
		/// <returns>The number of days in the specified year in the specified era.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="era" /> is outside the range supported by the calendar.  
		/// -or-  
		/// <paramref name="year" /> is outside the range supported by the calendar.</exception>
		// Token: 0x06001943 RID: 6467 RVA: 0x00010CE0 File Offset: 0x0000EEE0
		[Token(Token = "0x6001943")]
		[Address(RVA = "0xA7F250", Offset = "0xA7E650", VA = "0x10A7F250", Slot = "14")]
		public override int GetDaysInYear(int year, int era)
		{
			return 0;
		}

		/// <summary>Returns the era in the specified <see cref="T:System.DateTime" />.</summary>
		/// <param name="time">The <see cref="T:System.DateTime" /> to read.</param>
		/// <returns>An integer that represents the era in <paramref name="time" />.</returns>
		// Token: 0x06001944 RID: 6468 RVA: 0x00010CF8 File Offset: 0x0000EEF8
		[Token(Token = "0x6001944")]
		[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "15")]
		public override int GetEra(DateTime time)
		{
			return 0;
		}

		/// <summary>Gets the list of eras in the <see cref="T:System.Globalization.GregorianCalendar" />.</summary>
		/// <returns>An array of integers that represents the eras in the <see cref="T:System.Globalization.GregorianCalendar" />.</returns>
		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06001945 RID: 6469 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700032A")]
		public override int[] Eras
		{
			[Token(Token = "0x6001945")]
			[Address(RVA = "0xA7FC60", Offset = "0xA7F060", VA = "0x10A7FC60", Slot = "16")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns the month in the specified <see cref="T:System.DateTime" />.</summary>
		/// <param name="time">The <see cref="T:System.DateTime" /> to read.</param>
		/// <returns>An integer from 1 to 12 that represents the month in <paramref name="time" />.</returns>
		// Token: 0x06001946 RID: 6470 RVA: 0x00010D10 File Offset: 0x0000EF10
		[Token(Token = "0x6001946")]
		[Address(RVA = "0xA7F480", Offset = "0xA7E880", VA = "0x10A7F480", Slot = "17")]
		public override int GetMonth(DateTime time)
		{
			return 0;
		}

		/// <summary>Returns the number of months in the specified year in the specified era.</summary>
		/// <param name="year">An integer that represents the year.</param>
		/// <param name="era">An integer that represents the era.</param>
		/// <returns>The number of months in the specified year in the specified era.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="era" /> is outside the range supported by the calendar.  
		/// -or-  
		/// <paramref name="year" /> is outside the range supported by the calendar.</exception>
		// Token: 0x06001947 RID: 6471 RVA: 0x00010D28 File Offset: 0x0000EF28
		[Token(Token = "0x6001947")]
		[Address(RVA = "0xA7F4B0", Offset = "0xA7E8B0", VA = "0x10A7F4B0", Slot = "18")]
		public override int GetMonthsInYear(int year, int era)
		{
			return 0;
		}

		/// <summary>Returns the year in the specified <see cref="T:System.DateTime" />.</summary>
		/// <param name="time">The <see cref="T:System.DateTime" /> to read.</param>
		/// <returns>An integer that represents the year in <paramref name="time" />.</returns>
		// Token: 0x06001948 RID: 6472 RVA: 0x00010D40 File Offset: 0x0000EF40
		[Token(Token = "0x6001948")]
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
		///   <paramref name="era" /> is outside the range supported by the calendar.  
		/// -or-  
		/// <paramref name="year" /> is outside the range supported by the calendar.</exception>
		// Token: 0x06001949 RID: 6473 RVA: 0x00010D58 File Offset: 0x0000EF58
		[Token(Token = "0x6001949")]
		[Address(RVA = "0xA7F610", Offset = "0xA7EA10", VA = "0x10A7F610", Slot = "21")]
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
		///   <paramref name="era" /> is outside the range supported by the calendar.  
		/// -or-  
		/// <paramref name="year" /> is outside the range supported by the calendar.  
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
		/// <paramref name="millisecond" /> is less than zero or greater than 999.</exception>
		// Token: 0x0600194A RID: 6474 RVA: 0x00010D70 File Offset: 0x0000EF70
		[Token(Token = "0x600194A")]
		[Address(RVA = "0xA7F840", Offset = "0xA7EC40", VA = "0x10A7F840", Slot = "22")]
		public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era)
		{
			return default(DateTime);
		}

		// Token: 0x0600194B RID: 6475 RVA: 0x00010D88 File Offset: 0x0000EF88
		[Token(Token = "0x600194B")]
		[Address(RVA = "0xA7FA10", Offset = "0xA7EE10", VA = "0x10A7FA10", Slot = "23")]
		internal override bool TryToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era, out DateTime result)
		{
			return default(bool);
		}

		/// <summary>Gets or sets the last year of a 100-year range that can be represented by a 2-digit year.</summary>
		/// <returns>The last year of a 100-year range that can be represented by a 2-digit year.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value specified in a set operation is less than 99.  
		///  -or-  
		///  The value specified in a set operation is greater than <see langword="MaxSupportedDateTime.Year" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">In a set operation, the current instance is read-only.</exception>
		// Token: 0x1700032B RID: 811
		// (get) Token: 0x0600194C RID: 6476 RVA: 0x00010DA0 File Offset: 0x0000EFA0
		[Token(Token = "0x1700032B")]
		public override int TwoDigitYearMax
		{
			[Token(Token = "0x600194C")]
			[Address(RVA = "0xA7FD60", Offset = "0xA7F160", VA = "0x10A7FD60", Slot = "27")]
			get
			{
				return 0;
			}
		}

		/// <summary>Converts the specified year to a four-digit year by using the <see cref="P:System.Globalization.GregorianCalendar.TwoDigitYearMax" /> property to determine the appropriate century.</summary>
		/// <param name="year">A two-digit or four-digit integer that represents the year to convert.</param>
		/// <returns>An integer that contains the four-digit representation of <paramref name="year" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" /> is outside the range supported by the calendar.</exception>
		// Token: 0x0600194D RID: 6477 RVA: 0x00010DB8 File Offset: 0x0000EFB8
		[Token(Token = "0x600194D")]
		[Address(RVA = "0xA7F8F0", Offset = "0xA7ECF0", VA = "0x10A7F8F0", Slot = "28")]
		public override int ToFourDigitYear(int year)
		{
			return 0;
		}

		// Token: 0x0600194E RID: 6478 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600194E")]
		[Address(RVA = "0xA7FAC0", Offset = "0xA7EEC0", VA = "0x10A7FAC0")]
		static GregorianCalendar()
		{
		}

		// Token: 0x04000DBB RID: 3515
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000DBB")]
		internal GregorianCalendarTypes m_type;

		// Token: 0x04000DBC RID: 3516
		[Token(Token = "0x4000DBC")]
		internal static readonly int[] DaysToMonth365;

		// Token: 0x04000DBD RID: 3517
		[Token(Token = "0x4000DBD")]
		internal static readonly int[] DaysToMonth366;

		// Token: 0x04000DBE RID: 3518
		[Token(Token = "0x4000DBE")]
		private static Calendar s_defaultInstance;
	}
}
