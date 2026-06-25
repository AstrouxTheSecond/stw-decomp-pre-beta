using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Globalization
{
	/// <summary>Represents time in divisions, such as weeks, months, and years.</summary>
	// Token: 0x020002B4 RID: 692
	[Token(Token = "0x20002B4")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public abstract class Calendar : ICloneable
	{
		/// <summary>Gets the earliest date and time supported by this <see cref="T:System.Globalization.Calendar" /> object.</summary>
		/// <returns>The earliest date and time supported by this calendar. The default is <see cref="F:System.DateTime.MinValue" />.</returns>
		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06001874 RID: 6260 RVA: 0x00010698 File Offset: 0x0000E898
		[Token(Token = "0x170002E5")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public virtual DateTime MinSupportedDateTime
		{
			[Token(Token = "0x6001874")]
			[Address(RVA = "0x3D5DA0", Offset = "0x3D51A0", VA = "0x103D5DA0", Slot = "5")]
			get
			{
				return default(DateTime);
			}
		}

		/// <summary>Gets the latest date and time supported by this <see cref="T:System.Globalization.Calendar" /> object.</summary>
		/// <returns>The latest date and time supported by this calendar. The default is <see cref="F:System.DateTime.MaxValue" />.</returns>
		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06001875 RID: 6261 RVA: 0x000106B0 File Offset: 0x0000E8B0
		[Token(Token = "0x170002E6")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public virtual DateTime MaxSupportedDateTime
		{
			[Token(Token = "0x6001875")]
			[Address(RVA = "0x3D5D50", Offset = "0x3D5150", VA = "0x103D5D50", Slot = "6")]
			get
			{
				return default(DateTime);
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Globalization.Calendar" /> class.</summary>
		// Token: 0x06001876 RID: 6262 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001876")]
		[Address(RVA = "0x3D5B60", Offset = "0x3D4F60", VA = "0x103D5B60")]
		protected Calendar()
		{
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06001877 RID: 6263 RVA: 0x000106C8 File Offset: 0x0000E8C8
		[Token(Token = "0x170002E7")]
		internal virtual int ID
		{
			[Token(Token = "0x6001877")]
			[Address(RVA = "0x3D55D0", Offset = "0x3D49D0", VA = "0x103D55D0", Slot = "7")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06001878 RID: 6264 RVA: 0x000106E0 File Offset: 0x0000E8E0
		[Token(Token = "0x170002E8")]
		internal virtual int BaseCalendarID
		{
			[Token(Token = "0x6001878")]
			[Address(RVA = "0x37D6F0", Offset = "0x37CAF0", VA = "0x1037D6F0", Slot = "8")]
			get
			{
				return 0;
			}
		}

		/// <summary>Creates a new object that is a copy of the current <see cref="T:System.Globalization.Calendar" /> object.</summary>
		/// <returns>A new instance of <see cref="T:System.Object" /> that is the memberwise clone of the current <see cref="T:System.Globalization.Calendar" /> object.</returns>
		// Token: 0x06001879 RID: 6265 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001879")]
		[Address(RVA = "0x3D55E0", Offset = "0x3D49E0", VA = "0x103D55E0", Slot = "9")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public virtual object Clone()
		{
			return null;
		}

		// Token: 0x0600187A RID: 6266 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600187A")]
		[Address(RVA = "0x31F9B0", Offset = "0x31EDB0", VA = "0x1031F9B0")]
		internal void SetReadOnlyState(bool readOnly)
		{
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x0600187B RID: 6267 RVA: 0x000106F8 File Offset: 0x0000E8F8
		[Token(Token = "0x170002E9")]
		internal virtual int CurrentEraValue
		{
			[Token(Token = "0x600187B")]
			[Address(RVA = "0x3D5B90", Offset = "0x3D4F90", VA = "0x103D5B90", Slot = "10")]
			get
			{
				return 0;
			}
		}

		/// <summary>When overridden in a derived class, returns the day of the month in the specified <see cref="T:System.DateTime" />.</summary>
		/// <param name="time">The <see cref="T:System.DateTime" /> to read.</param>
		/// <returns>A positive integer that represents the day of the month in the <paramref name="time" /> parameter.</returns>
		// Token: 0x0600187C RID: 6268
		[Token(Token = "0x600187C")]
		[Address(Slot = "11")]
		public abstract int GetDayOfMonth(DateTime time);

		/// <summary>When overridden in a derived class, returns the day of the week in the specified <see cref="T:System.DateTime" />.</summary>
		/// <param name="time">The <see cref="T:System.DateTime" /> to read.</param>
		/// <returns>A <see cref="T:System.DayOfWeek" /> value that represents the day of the week in the <paramref name="time" /> parameter.</returns>
		// Token: 0x0600187D RID: 6269
		[Token(Token = "0x600187D")]
		[Address(Slot = "12")]
		public abstract DayOfWeek GetDayOfWeek(DateTime time);

		/// <summary>When overridden in a derived class, returns the number of days in the specified month, year, and era.</summary>
		/// <param name="year">An integer that represents the year.</param>
		/// <param name="month">A positive integer that represents the month.</param>
		/// <param name="era">An integer that represents the era.</param>
		/// <returns>The number of days in the specified month in the specified year in the specified era.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" /> is outside the range supported by the calendar.  
		/// -or-  
		/// <paramref name="month" /> is outside the range supported by the calendar.  
		/// -or-  
		/// <paramref name="era" /> is outside the range supported by the calendar.</exception>
		// Token: 0x0600187E RID: 6270
		[Token(Token = "0x600187E")]
		[Address(Slot = "13")]
		public abstract int GetDaysInMonth(int year, int month, int era);

		/// <summary>When overridden in a derived class, returns the number of days in the specified year and era.</summary>
		/// <param name="year">An integer that represents the year.</param>
		/// <param name="era">An integer that represents the era.</param>
		/// <returns>The number of days in the specified year in the specified era.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" /> is outside the range supported by the calendar.  
		/// -or-  
		/// <paramref name="era" /> is outside the range supported by the calendar.</exception>
		// Token: 0x0600187F RID: 6271
		[Token(Token = "0x600187F")]
		[Address(Slot = "14")]
		public abstract int GetDaysInYear(int year, int era);

		/// <summary>When overridden in a derived class, returns the era in the specified <see cref="T:System.DateTime" />.</summary>
		/// <param name="time">The <see cref="T:System.DateTime" /> to read.</param>
		/// <returns>An integer that represents the era in <paramref name="time" />.</returns>
		// Token: 0x06001880 RID: 6272
		[Token(Token = "0x6001880")]
		[Address(Slot = "15")]
		public abstract int GetEra(DateTime time);

		/// <summary>When overridden in a derived class, gets the list of eras in the current calendar.</summary>
		/// <returns>An array of integers that represents the eras in the current calendar.</returns>
		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06001881 RID: 6273
		[Token(Token = "0x170002EA")]
		public abstract int[] Eras { [Token(Token = "0x6001881")] [Address(Slot = "16")] get; }

		/// <summary>When overridden in a derived class, returns the month in the specified <see cref="T:System.DateTime" />.</summary>
		/// <param name="time">The <see cref="T:System.DateTime" /> to read.</param>
		/// <returns>A positive integer that represents the month in <paramref name="time" />.</returns>
		// Token: 0x06001882 RID: 6274
		[Token(Token = "0x6001882")]
		[Address(Slot = "17")]
		public abstract int GetMonth(DateTime time);

		/// <summary>When overridden in a derived class, returns the number of months in the specified year in the specified era.</summary>
		/// <param name="year">An integer that represents the year.</param>
		/// <param name="era">An integer that represents the era.</param>
		/// <returns>The number of months in the specified year in the specified era.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" /> is outside the range supported by the calendar.  
		/// -or-  
		/// <paramref name="era" /> is outside the range supported by the calendar.</exception>
		// Token: 0x06001883 RID: 6275
		[Token(Token = "0x6001883")]
		[Address(Slot = "18")]
		public abstract int GetMonthsInYear(int year, int era);

		/// <summary>When overridden in a derived class, returns the year in the specified <see cref="T:System.DateTime" />.</summary>
		/// <param name="time">The <see cref="T:System.DateTime" /> to read.</param>
		/// <returns>An integer that represents the year in <paramref name="time" />.</returns>
		// Token: 0x06001884 RID: 6276
		[Token(Token = "0x6001884")]
		[Address(Slot = "19")]
		public abstract int GetYear(DateTime time);

		/// <summary>Determines whether the specified year in the current era is a leap year.</summary>
		/// <param name="year">An integer that represents the year.</param>
		/// <returns>
		///   <see langword="true" /> if the specified year is a leap year; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" /> is outside the range supported by the calendar.</exception>
		// Token: 0x06001885 RID: 6277 RVA: 0x00010710 File Offset: 0x0000E910
		[Token(Token = "0x6001885")]
		[Address(RVA = "0x3D56A0", Offset = "0x3D4AA0", VA = "0x103D56A0", Slot = "20")]
		public virtual bool IsLeapYear(int year)
		{
			return default(bool);
		}

		/// <summary>When overridden in a derived class, determines whether the specified year in the specified era is a leap year.</summary>
		/// <param name="year">An integer that represents the year.</param>
		/// <param name="era">An integer that represents the era.</param>
		/// <returns>
		///   <see langword="true" /> if the specified year is a leap year; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" /> is outside the range supported by the calendar.  
		/// -or-  
		/// <paramref name="era" /> is outside the range supported by the calendar.</exception>
		// Token: 0x06001886 RID: 6278
		[Token(Token = "0x6001886")]
		[Address(Slot = "21")]
		public abstract bool IsLeapYear(int year, int era);

		/// <summary>When overridden in a derived class, returns a <see cref="T:System.DateTime" /> that is set to the specified date and time in the specified era.</summary>
		/// <param name="year">An integer that represents the year.</param>
		/// <param name="month">A positive integer that represents the month.</param>
		/// <param name="day">A positive integer that represents the day.</param>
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
		// Token: 0x06001887 RID: 6279
		[Token(Token = "0x6001887")]
		[Address(Slot = "22")]
		public abstract DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era);

		// Token: 0x06001888 RID: 6280 RVA: 0x00010728 File Offset: 0x0000E928
		[Token(Token = "0x6001888")]
		[Address(RVA = "0x3D5A40", Offset = "0x3D4E40", VA = "0x103D5A40", Slot = "23")]
		internal virtual bool TryToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era, out DateTime result)
		{
			return default(bool);
		}

		// Token: 0x06001889 RID: 6281 RVA: 0x00010740 File Offset: 0x0000E940
		[Token(Token = "0x6001889")]
		[Address(RVA = "0x3D5790", Offset = "0x3D4B90", VA = "0x103D5790", Slot = "24")]
		internal virtual bool IsValidYear(int year, int era)
		{
			return default(bool);
		}

		// Token: 0x0600188A RID: 6282 RVA: 0x00010758 File Offset: 0x0000E958
		[Token(Token = "0x600188A")]
		[Address(RVA = "0x3D5730", Offset = "0x3D4B30", VA = "0x103D5730", Slot = "25")]
		internal virtual bool IsValidMonth(int year, int month, int era)
		{
			return default(bool);
		}

		// Token: 0x0600188B RID: 6283 RVA: 0x00010770 File Offset: 0x0000E970
		[Token(Token = "0x600188B")]
		[Address(RVA = "0x3D56D0", Offset = "0x3D4AD0", VA = "0x103D56D0", Slot = "26")]
		internal virtual bool IsValidDay(int year, int month, int day, int era)
		{
			return default(bool);
		}

		/// <summary>Gets or sets the last year of a 100-year range that can be represented by a 2-digit year.</summary>
		/// <returns>The last year of a 100-year range that can be represented by a 2-digit year.</returns>
		/// <exception cref="T:System.InvalidOperationException">The current <see cref="T:System.Globalization.Calendar" /> object is read-only.</exception>
		// Token: 0x170002EB RID: 747
		// (get) Token: 0x0600188C RID: 6284 RVA: 0x00010788 File Offset: 0x0000E988
		[Token(Token = "0x170002EB")]
		public virtual int TwoDigitYearMax
		{
			[Token(Token = "0x600188C")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "27")]
			get
			{
				return 0;
			}
		}

		/// <summary>Converts the specified year to a four-digit year by using the <see cref="P:System.Globalization.Calendar.TwoDigitYearMax" /> property to determine the appropriate century.</summary>
		/// <param name="year">A two-digit or four-digit integer that represents the year to convert.</param>
		/// <returns>An integer that contains the four-digit representation of <paramref name="year" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" /> is outside the range supported by the calendar.</exception>
		// Token: 0x0600188D RID: 6285 RVA: 0x000107A0 File Offset: 0x0000E9A0
		[Token(Token = "0x600188D")]
		[Address(RVA = "0x3D5960", Offset = "0x3D4D60", VA = "0x103D5960", Slot = "28")]
		public virtual int ToFourDigitYear(int year)
		{
			return 0;
		}

		// Token: 0x0600188E RID: 6286 RVA: 0x000107B8 File Offset: 0x0000E9B8
		[Token(Token = "0x600188E")]
		[Address(RVA = "0x3D5800", Offset = "0x3D4C00", VA = "0x103D5800")]
		internal static long TimeToTicks(int hour, int minute, int second, int millisecond)
		{
			return 0L;
		}

		// Token: 0x0600188F RID: 6287 RVA: 0x000107D0 File Offset: 0x0000E9D0
		[Token(Token = "0x600188F")]
		[Address(RVA = "0x3D5650", Offset = "0x3D4A50", VA = "0x103D5650")]
		internal static int GetSystemTwoDigitYearSetting(int CalID, int defaultYearValue)
		{
			return 0;
		}

		// Token: 0x04000CB5 RID: 3253
		[Token(Token = "0x4000CB5")]
		internal const long TicksPerMillisecond = 10000L;

		// Token: 0x04000CB6 RID: 3254
		[Token(Token = "0x4000CB6")]
		internal const long TicksPerSecond = 10000000L;

		// Token: 0x04000CB7 RID: 3255
		[Token(Token = "0x4000CB7")]
		internal const long TicksPerMinute = 600000000L;

		// Token: 0x04000CB8 RID: 3256
		[Token(Token = "0x4000CB8")]
		internal const long TicksPerHour = 36000000000L;

		// Token: 0x04000CB9 RID: 3257
		[Token(Token = "0x4000CB9")]
		internal const long TicksPerDay = 864000000000L;

		// Token: 0x04000CBA RID: 3258
		[Token(Token = "0x4000CBA")]
		internal const int MillisPerSecond = 1000;

		// Token: 0x04000CBB RID: 3259
		[Token(Token = "0x4000CBB")]
		internal const int MillisPerMinute = 60000;

		// Token: 0x04000CBC RID: 3260
		[Token(Token = "0x4000CBC")]
		internal const int MillisPerHour = 3600000;

		// Token: 0x04000CBD RID: 3261
		[Token(Token = "0x4000CBD")]
		internal const int MillisPerDay = 86400000;

		// Token: 0x04000CBE RID: 3262
		[Token(Token = "0x4000CBE")]
		internal const int DaysPerYear = 365;

		// Token: 0x04000CBF RID: 3263
		[Token(Token = "0x4000CBF")]
		internal const int DaysPer4Years = 1461;

		// Token: 0x04000CC0 RID: 3264
		[Token(Token = "0x4000CC0")]
		internal const int DaysPer100Years = 36524;

		// Token: 0x04000CC1 RID: 3265
		[Token(Token = "0x4000CC1")]
		internal const int DaysPer400Years = 146097;

		// Token: 0x04000CC2 RID: 3266
		[Token(Token = "0x4000CC2")]
		internal const int DaysTo10000 = 3652059;

		// Token: 0x04000CC3 RID: 3267
		[Token(Token = "0x4000CC3")]
		internal const long MaxMillis = 315537897600000L;

		// Token: 0x04000CC4 RID: 3268
		[Token(Token = "0x4000CC4")]
		internal const int CAL_GREGORIAN = 1;

		// Token: 0x04000CC5 RID: 3269
		[Token(Token = "0x4000CC5")]
		internal const int CAL_GREGORIAN_US = 2;

		// Token: 0x04000CC6 RID: 3270
		[Token(Token = "0x4000CC6")]
		internal const int CAL_JAPAN = 3;

		// Token: 0x04000CC7 RID: 3271
		[Token(Token = "0x4000CC7")]
		internal const int CAL_TAIWAN = 4;

		// Token: 0x04000CC8 RID: 3272
		[Token(Token = "0x4000CC8")]
		internal const int CAL_KOREA = 5;

		// Token: 0x04000CC9 RID: 3273
		[Token(Token = "0x4000CC9")]
		internal const int CAL_HIJRI = 6;

		// Token: 0x04000CCA RID: 3274
		[Token(Token = "0x4000CCA")]
		internal const int CAL_THAI = 7;

		// Token: 0x04000CCB RID: 3275
		[Token(Token = "0x4000CCB")]
		internal const int CAL_HEBREW = 8;

		// Token: 0x04000CCC RID: 3276
		[Token(Token = "0x4000CCC")]
		internal const int CAL_GREGORIAN_ME_FRENCH = 9;

		// Token: 0x04000CCD RID: 3277
		[Token(Token = "0x4000CCD")]
		internal const int CAL_GREGORIAN_ARABIC = 10;

		// Token: 0x04000CCE RID: 3278
		[Token(Token = "0x4000CCE")]
		internal const int CAL_GREGORIAN_XLIT_ENGLISH = 11;

		// Token: 0x04000CCF RID: 3279
		[Token(Token = "0x4000CCF")]
		internal const int CAL_GREGORIAN_XLIT_FRENCH = 12;

		// Token: 0x04000CD0 RID: 3280
		[Token(Token = "0x4000CD0")]
		internal const int CAL_JULIAN = 13;

		// Token: 0x04000CD1 RID: 3281
		[Token(Token = "0x4000CD1")]
		internal const int CAL_JAPANESELUNISOLAR = 14;

		// Token: 0x04000CD2 RID: 3282
		[Token(Token = "0x4000CD2")]
		internal const int CAL_CHINESELUNISOLAR = 15;

		// Token: 0x04000CD3 RID: 3283
		[Token(Token = "0x4000CD3")]
		internal const int CAL_SAKA = 16;

		// Token: 0x04000CD4 RID: 3284
		[Token(Token = "0x4000CD4")]
		internal const int CAL_LUNAR_ETO_CHN = 17;

		// Token: 0x04000CD5 RID: 3285
		[Token(Token = "0x4000CD5")]
		internal const int CAL_LUNAR_ETO_KOR = 18;

		// Token: 0x04000CD6 RID: 3286
		[Token(Token = "0x4000CD6")]
		internal const int CAL_LUNAR_ETO_ROKUYOU = 19;

		// Token: 0x04000CD7 RID: 3287
		[Token(Token = "0x4000CD7")]
		internal const int CAL_KOREANLUNISOLAR = 20;

		// Token: 0x04000CD8 RID: 3288
		[Token(Token = "0x4000CD8")]
		internal const int CAL_TAIWANLUNISOLAR = 21;

		// Token: 0x04000CD9 RID: 3289
		[Token(Token = "0x4000CD9")]
		internal const int CAL_PERSIAN = 22;

		// Token: 0x04000CDA RID: 3290
		[Token(Token = "0x4000CDA")]
		internal const int CAL_UMALQURA = 23;

		// Token: 0x04000CDB RID: 3291
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000CDB")]
		internal int m_currentEraValue;

		// Token: 0x04000CDC RID: 3292
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000CDC")]
		[OptionalField]
		private bool m_isReadOnly;

		/// <summary>Represents the current era of the current calendar. The value of this field is 0.</summary>
		// Token: 0x04000CDD RID: 3293
		[Token(Token = "0x4000CDD")]
		public const int CurrentEra = 0;

		// Token: 0x04000CDE RID: 3294
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000CDE")]
		internal int twoDigitYearMax;
	}
}
