using System;
using Cpp2IlInjected;

namespace System.Globalization
{
	/// <summary>Represents the Japanese calendar.</summary>
	// Token: 0x020002CE RID: 718
	[Token(Token = "0x20002CE")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class JapaneseCalendar : Calendar
	{
		/// <summary>Gets the earliest date and time supported by the current <see cref="T:System.Globalization.JapaneseCalendar" /> object.</summary>
		/// <returns>The earliest date and time supported by the <see cref="T:System.Globalization.JapaneseCalendar" /> type, which is equivalent to the first moment of September 8, 1868 C.E. in the Gregorian calendar.</returns>
		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06001988 RID: 6536 RVA: 0x00011190 File Offset: 0x0000F390
		[Token(Token = "0x17000334")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public override DateTime MinSupportedDateTime
		{
			[Token(Token = "0x6001988")]
			[Address(RVA = "0x862C00", Offset = "0x862000", VA = "0x10862C00", Slot = "5")]
			get
			{
				return default(DateTime);
			}
		}

		/// <summary>Gets the latest date and time supported by the current <see cref="T:System.Globalization.JapaneseCalendar" /> object.</summary>
		/// <returns>The latest date and time supported by the <see cref="T:System.Globalization.JapaneseCalendar" /> type, which is equivalent to the last moment of December 31, 9999 C.E. in the Gregorian calendar.</returns>
		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06001989 RID: 6537 RVA: 0x000111A8 File Offset: 0x0000F3A8
		[Token(Token = "0x17000335")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public override DateTime MaxSupportedDateTime
		{
			[Token(Token = "0x6001989")]
			[Address(RVA = "0x862BB0", Offset = "0x861FB0", VA = "0x10862BB0", Slot = "6")]
			get
			{
				return default(DateTime);
			}
		}

		// Token: 0x0600198A RID: 6538 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600198A")]
		[Address(RVA = "0x862400", Offset = "0x861800", VA = "0x10862400")]
		internal static EraInfo[] GetEraInfo()
		{
			return null;
		}

		// Token: 0x0600198B RID: 6539 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600198B")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20")]
		private static EraInfo[] GetErasFromRegistry()
		{
			return null;
		}

		// Token: 0x0600198C RID: 6540 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600198C")]
		[Address(RVA = "0x862330", Offset = "0x861730", VA = "0x10862330")]
		internal static Calendar GetDefaultInstance()
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Globalization.JapaneseCalendar" /> class.</summary>
		/// <exception cref="T:System.TypeInitializationException">Unable to initialize a <see cref="T:System.Globalization.JapaneseCalendar" /> object because of missing culture information.</exception>
		// Token: 0x0600198D RID: 6541 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600198D")]
		[Address(RVA = "0x862A10", Offset = "0x861E10", VA = "0x10862A10")]
		public JapaneseCalendar()
		{
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x0600198E RID: 6542 RVA: 0x000111C0 File Offset: 0x0000F3C0
		[Token(Token = "0x17000336")]
		internal override int ID
		{
			[Token(Token = "0x600198E")]
			[Address(RVA = "0x212720", Offset = "0x211B20", VA = "0x10212720", Slot = "7")]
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
		// Token: 0x0600198F RID: 6543 RVA: 0x000111D8 File Offset: 0x0000F3D8
		[Token(Token = "0x600198F")]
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
		// Token: 0x06001990 RID: 6544 RVA: 0x000111F0 File Offset: 0x0000F3F0
		[Token(Token = "0x6001990")]
		[Address(RVA = "0x862300", Offset = "0x861700", VA = "0x10862300", Slot = "14")]
		public override int GetDaysInYear(int year, int era)
		{
			return 0;
		}

		/// <summary>Returns the day of the month in the specified <see cref="T:System.DateTime" />.</summary>
		/// <param name="time">The <see cref="T:System.DateTime" /> to read.</param>
		/// <returns>An integer from 1 to 31 that represents the day of the month in the specified <see cref="T:System.DateTime" />.</returns>
		// Token: 0x06001991 RID: 6545 RVA: 0x00011208 File Offset: 0x0000F408
		[Token(Token = "0x6001991")]
		[Address(RVA = "0x862270", Offset = "0x861670", VA = "0x10862270", Slot = "11")]
		public override int GetDayOfMonth(DateTime time)
		{
			return 0;
		}

		/// <summary>Returns the day of the week in the specified <see cref="T:System.DateTime" />.</summary>
		/// <param name="time">The <see cref="T:System.DateTime" /> to read.</param>
		/// <returns>A <see cref="T:System.DayOfWeek" /> value that represents the day of the week in the specified <see cref="T:System.DateTime" />.</returns>
		// Token: 0x06001992 RID: 6546 RVA: 0x00011220 File Offset: 0x0000F420
		[Token(Token = "0x6001992")]
		[Address(RVA = "0x8622A0", Offset = "0x8616A0", VA = "0x108622A0", Slot = "12")]
		public override DayOfWeek GetDayOfWeek(DateTime time)
		{
			return DayOfWeek.Sunday;
		}

		/// <summary>Returns the number of months in the specified year in the specified era.</summary>
		/// <param name="year">An integer that represents the year.</param>
		/// <param name="era">An integer that represents the era.</param>
		/// <returns>The return value is always 12.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" /> is outside the range supported by the calendar.  
		/// -or-  
		/// <paramref name="era" /> is outside the range supported by the calendar.</exception>
		// Token: 0x06001993 RID: 6547 RVA: 0x00011238 File Offset: 0x0000F438
		[Token(Token = "0x6001993")]
		[Address(RVA = "0x862780", Offset = "0x861B80", VA = "0x10862780", Slot = "18")]
		public override int GetMonthsInYear(int year, int era)
		{
			return 0;
		}

		/// <summary>Returns the era in the specified <see cref="T:System.DateTime" />.</summary>
		/// <param name="time">The <see cref="T:System.DateTime" /> to read.</param>
		/// <returns>An integer that represents the era in the specified <see cref="T:System.DateTime" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The resulting <see cref="T:System.DateTime" /> is outside the supported range.</exception>
		// Token: 0x06001994 RID: 6548 RVA: 0x00011250 File Offset: 0x0000F450
		[Token(Token = "0x6001994")]
		[Address(RVA = "0x862720", Offset = "0x861B20", VA = "0x10862720", Slot = "15")]
		public override int GetEra(DateTime time)
		{
			return 0;
		}

		/// <summary>Returns the month in the specified <see cref="T:System.DateTime" />.</summary>
		/// <param name="time">The <see cref="T:System.DateTime" /> to read.</param>
		/// <returns>An integer from 1 to 12 that represents the month in the specified <see cref="T:System.DateTime" />.</returns>
		// Token: 0x06001995 RID: 6549 RVA: 0x00011268 File Offset: 0x0000F468
		[Token(Token = "0x6001995")]
		[Address(RVA = "0x862750", Offset = "0x861B50", VA = "0x10862750", Slot = "17")]
		public override int GetMonth(DateTime time)
		{
			return 0;
		}

		/// <summary>Returns the year in the specified <see cref="T:System.DateTime" />.</summary>
		/// <param name="time">The <see cref="T:System.DateTime" /> to read.</param>
		/// <returns>An integer that represents the year in the specified <see cref="T:System.DateTime" />.</returns>
		// Token: 0x06001996 RID: 6550 RVA: 0x00011280 File Offset: 0x0000F480
		[Token(Token = "0x6001996")]
		[Address(RVA = "0x8627B0", Offset = "0x861BB0", VA = "0x108627B0", Slot = "19")]
		public override int GetYear(DateTime time)
		{
			return 0;
		}

		/// <summary>Determines whether the specified year in the specified era is a leap year.</summary>
		/// <param name="year">An integer that represents the year.</param>
		/// <param name="era">An integer that represents the era.</param>
		/// <returns>
		///   <see langword="true" />, if the specified year is a leap year; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" /> is outside the range supported by the calendar.  
		/// -or-  
		/// <paramref name="era" /> is outside the range supported by the calendar.</exception>
		// Token: 0x06001997 RID: 6551 RVA: 0x00011298 File Offset: 0x0000F498
		[Token(Token = "0x6001997")]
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
		// Token: 0x06001998 RID: 6552 RVA: 0x000112B0 File Offset: 0x0000F4B0
		[Token(Token = "0x6001998")]
		[Address(RVA = "0x862840", Offset = "0x861C40", VA = "0x10862840", Slot = "22")]
		public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era)
		{
			return default(DateTime);
		}

		/// <summary>Converts the specified year to a four-digit year by using the <see cref="P:System.Globalization.JapaneseCalendar.TwoDigitYearMax" /> property to determine the appropriate century.</summary>
		/// <param name="year">An integer (usually two digits) that represents the year to convert.</param>
		/// <returns>An integer that contains the four-digit representation of <paramref name="year" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" /> is outside the range supported by the calendar.</exception>
		// Token: 0x06001999 RID: 6553 RVA: 0x000112C8 File Offset: 0x0000F4C8
		[Token(Token = "0x6001999")]
		[Address(RVA = "0x862870", Offset = "0x861C70", VA = "0x10862870", Slot = "28")]
		public override int ToFourDigitYear(int year)
		{
			return 0;
		}

		/// <summary>Gets the list of eras in the <see cref="T:System.Globalization.JapaneseCalendar" />.</summary>
		/// <returns>An array of integers that represents the eras in the <see cref="T:System.Globalization.JapaneseCalendar" />.</returns>
		// Token: 0x17000337 RID: 823
		// (get) Token: 0x0600199A RID: 6554 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000337")]
		public override int[] Eras
		{
			[Token(Token = "0x600199A")]
			[Address(RVA = "0x862B80", Offset = "0x861F80", VA = "0x10862B80", Slot = "16")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600199B RID: 6555 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600199B")]
		[Address(RVA = "0x862180", Offset = "0x861580", VA = "0x10862180")]
		internal static string[] EraNames()
		{
			return null;
		}

		// Token: 0x0600199C RID: 6556 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600199C")]
		[Address(RVA = "0x861FA0", Offset = "0x8613A0", VA = "0x10861FA0")]
		internal static string[] AbbrevEraNames()
		{
			return null;
		}

		// Token: 0x0600199D RID: 6557 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600199D")]
		[Address(RVA = "0x862090", Offset = "0x861490", VA = "0x10862090")]
		internal static string[] EnglishEraNames()
		{
			return null;
		}

		// Token: 0x0600199E RID: 6558 RVA: 0x000112E0 File Offset: 0x0000F4E0
		[Token(Token = "0x600199E")]
		[Address(RVA = "0x862810", Offset = "0x861C10", VA = "0x10862810", Slot = "24")]
		internal override bool IsValidYear(int year, int era)
		{
			return default(bool);
		}

		/// <summary>Gets or sets the last year of a 100-year range that can be represented by a 2-digit year.</summary>
		/// <returns>The last year of a 100-year range that can be represented by a 2-digit year.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value specified in a set operation is less than 99.  
		///  -or-  
		///  The value specified in a set operation is greater than 8011 (or <see langword="MaxSupportedDateTime.Year" />).</exception>
		/// <exception cref="T:System.InvalidOperationException">In a set operation, the current instance is read-only.</exception>
		// Token: 0x17000338 RID: 824
		// (get) Token: 0x0600199F RID: 6559 RVA: 0x000112F8 File Offset: 0x0000F4F8
		[Token(Token = "0x17000338")]
		public override int TwoDigitYearMax
		{
			[Token(Token = "0x600199F")]
			[Address(RVA = "0x862C50", Offset = "0x862050", VA = "0x10862C50", Slot = "27")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060019A0 RID: 6560 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60019A0")]
		[Address(RVA = "0x8629B0", Offset = "0x861DB0", VA = "0x108629B0")]
		static JapaneseCalendar()
		{
		}

		// Token: 0x04000E07 RID: 3591
		[Token(Token = "0x4000E07")]
		internal static readonly DateTime calendarMinValue;

		// Token: 0x04000E08 RID: 3592
		[Token(Token = "0x4000E08")]
		internal static EraInfo[] japaneseEraInfo;

		// Token: 0x04000E09 RID: 3593
		[Token(Token = "0x4000E09")]
		internal static Calendar s_defaultInstance;

		// Token: 0x04000E0A RID: 3594
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000E0A")]
		internal GregorianCalendarHelper helper;
	}
}
