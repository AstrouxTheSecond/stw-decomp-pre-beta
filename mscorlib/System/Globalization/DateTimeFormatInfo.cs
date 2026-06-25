using System;
using System.Collections;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Globalization
{
	/// <summary>Provides culture-specific information about the format of date and time values.</summary>
	// Token: 0x020002BC RID: 700
	[Token(Token = "0x20002BC")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public sealed class DateTimeFormatInfo : ICloneable, IFormatProvider
	{
		// Token: 0x060018C7 RID: 6343 RVA: 0x00010A28 File Offset: 0x0000EC28
		[Token(Token = "0x60018C7")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		private static bool InitPreferExistingTokens()
		{
			return default(bool);
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x060018C8 RID: 6344 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170002F3")]
		private string CultureName
		{
			[Token(Token = "0x60018C8")]
			[Address(RVA = "0xA74A70", Offset = "0xA73E70", VA = "0x10A74A70")]
			get
			{
				return null;
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x060018C9 RID: 6345 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170002F4")]
		private CultureInfo Culture
		{
			[Token(Token = "0x60018C9")]
			[Address(RVA = "0xA74AA0", Offset = "0xA73EA0", VA = "0x10A74AA0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x060018CA RID: 6346 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170002F5")]
		private string LanguageName
		{
			[Token(Token = "0x60018CA")]
			[Address(RVA = "0xA75880", Offset = "0xA74C80", VA = "0x10A75880")]
			get
			{
				return null;
			}
		}

		// Token: 0x060018CB RID: 6347 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60018CB")]
		[Address(RVA = "0xA75E60", Offset = "0xA75260", VA = "0x10A75E60")]
		private string[] internalGetAbbreviatedDayOfWeekNames()
		{
			return null;
		}

		// Token: 0x060018CC RID: 6348 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60018CC")]
		[Address(RVA = "0xA75F20", Offset = "0xA75320", VA = "0x10A75F20")]
		private string[] internalGetDayOfWeekNames()
		{
			return null;
		}

		// Token: 0x060018CD RID: 6349 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60018CD")]
		[Address(RVA = "0xA75EC0", Offset = "0xA752C0", VA = "0x10A75EC0")]
		private string[] internalGetAbbreviatedMonthNames()
		{
			return null;
		}

		// Token: 0x060018CE RID: 6350 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60018CE")]
		[Address(RVA = "0xA76220", Offset = "0xA75620", VA = "0x10A76220")]
		private string[] internalGetMonthNames()
		{
			return null;
		}

		/// <summary>Initializes a new writable instance of the <see cref="T:System.Globalization.DateTimeFormatInfo" /> class that is culture-independent (invariant).</summary>
		// Token: 0x060018CF RID: 6351 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018CF")]
		[Address(RVA = "0xA742D0", Offset = "0xA736D0", VA = "0x10A742D0")]
		public DateTimeFormatInfo()
		{
		}

		// Token: 0x060018D0 RID: 6352 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018D0")]
		[Address(RVA = "0xA743D0", Offset = "0xA737D0", VA = "0x10A743D0")]
		internal DateTimeFormatInfo(CultureData cultureData, Calendar cal)
		{
		}

		// Token: 0x060018D1 RID: 6353 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018D1")]
		[Address(RVA = "0xA72D30", Offset = "0xA72130", VA = "0x10A72D30")]
		private void InitializeOverridableProperties(CultureData cultureData, int calendarID)
		{
		}

		// Token: 0x060018D2 RID: 6354 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018D2")]
		[Address(RVA = "0xA73460", Offset = "0xA72860", VA = "0x10A73460")]
		[OnDeserialized]
		private void OnDeserialized(StreamingContext ctx)
		{
		}

		// Token: 0x060018D3 RID: 6355 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018D3")]
		[Address(RVA = "0xA738C0", Offset = "0xA72CC0", VA = "0x10A738C0")]
		[OnSerializing]
		private void OnSerializing(StreamingContext ctx)
		{
		}

		/// <summary>Gets the default read-only <see cref="T:System.Globalization.DateTimeFormatInfo" /> object that is culture-independent (invariant).</summary>
		/// <returns>A read-only object that is culture-independent (invariant).</returns>
		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x060018D4 RID: 6356 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170002F6")]
		public static DateTimeFormatInfo InvariantInfo
		{
			[Token(Token = "0x60018D4")]
			[Address(RVA = "0xA756B0", Offset = "0xA74AB0", VA = "0x10A756B0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a read-only <see cref="T:System.Globalization.DateTimeFormatInfo" /> object that formats values based on the current culture.</summary>
		/// <returns>A read-only <see cref="T:System.Globalization.DateTimeFormatInfo" /> object based on the <see cref="T:System.Globalization.CultureInfo" /> object for the current thread.</returns>
		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x060018D5 RID: 6357 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170002F7")]
		public static DateTimeFormatInfo CurrentInfo
		{
			[Token(Token = "0x60018D5")]
			[Address(RVA = "0xA74B20", Offset = "0xA73F20", VA = "0x10A74B20")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns the <see cref="T:System.Globalization.DateTimeFormatInfo" /> object associated with the specified <see cref="T:System.IFormatProvider" />.</summary>
		/// <param name="provider">The <see cref="T:System.IFormatProvider" /> that gets the <see cref="T:System.Globalization.DateTimeFormatInfo" /> object.  
		///  -or-  
		///  <see langword="null" /> to get <see cref="P:System.Globalization.DateTimeFormatInfo.CurrentInfo" />.</param>
		/// <returns>A <see cref="T:System.Globalization.DateTimeFormatInfo" /> object associated with <see cref="T:System.IFormatProvider" />.</returns>
		// Token: 0x060018D6 RID: 6358 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60018D6")]
		[Address(RVA = "0xA72630", Offset = "0xA71A30", VA = "0x10A72630")]
		public static DateTimeFormatInfo GetInstance(IFormatProvider provider)
		{
			return null;
		}

		/// <summary>Returns an object of the specified type that provides a date and time  formatting service.</summary>
		/// <param name="formatType">The type of the required formatting service.</param>
		/// <returns>The current  object, if <paramref name="formatType" /> is the same as the type of the current <see cref="T:System.Globalization.DateTimeFormatInfo" />; otherwise, <see langword="null" />.</returns>
		// Token: 0x060018D7 RID: 6359 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60018D7")]
		[Address(RVA = "0xA725C0", Offset = "0xA719C0", VA = "0x10A725C0", Slot = "5")]
		public object GetFormat(Type formatType)
		{
			return null;
		}

		/// <summary>Creates a shallow copy of the <see cref="T:System.Globalization.DateTimeFormatInfo" />.</summary>
		/// <returns>A new <see cref="T:System.Globalization.DateTimeFormatInfo" /> object copied from the original <see cref="T:System.Globalization.DateTimeFormatInfo" />.</returns>
		// Token: 0x060018D8 RID: 6360 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60018D8")]
		[Address(RVA = "0xA70C50", Offset = "0xA70050", VA = "0x10A70C50", Slot = "4")]
		public object Clone()
		{
			return null;
		}

		/// <summary>Gets or sets the string designator for hours that are "ante meridiem" (before noon).</summary>
		/// <returns>The string designator for hours that are ante meridiem. The default for <see cref="P:System.Globalization.DateTimeFormatInfo.InvariantInfo" /> is "AM".</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is being set to <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.DateTimeFormatInfo" /> object is read-only.</exception>
		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x060018D9 RID: 6361 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170002F8")]
		public string AMDesignator
		{
			[Token(Token = "0x60018D9")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the calendar to use for the current culture.</summary>
		/// <returns>The calendar to use for the current culture. The default for <see cref="P:System.Globalization.DateTimeFormatInfo.InvariantInfo" /> is a <see cref="T:System.Globalization.GregorianCalendar" /> object.</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is being set to <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The property is being set to a <see cref="T:System.Globalization.Calendar" /> object that is not valid for the current culture.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.DateTimeFormatInfo" /> object is read-only.</exception>
		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x060018DA RID: 6362 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x060018DB RID: 6363 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002F9")]
		public Calendar Calendar
		{
			[Token(Token = "0x60018DA")]
			[Address(RVA = "0x1F1F00", Offset = "0x1F1300", VA = "0x101F1F00")]
			get
			{
				return null;
			}
			[Token(Token = "0x60018DB")]
			[Address(RVA = "0xA76280", Offset = "0xA75680", VA = "0x10A76280")]
			set
			{
			}
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x060018DC RID: 6364 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170002FA")]
		private int[] OptionalCalendars
		{
			[Token(Token = "0x60018DC")]
			[Address(RVA = "0xA75B10", Offset = "0xA74F10", VA = "0x10A75B10")]
			get
			{
				return null;
			}
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x060018DD RID: 6365 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170002FB")]
		internal string[] EraNames
		{
			[Token(Token = "0x60018DD")]
			[Address(RVA = "0xA74E50", Offset = "0xA74250", VA = "0x10A74E50")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns the string containing the name of the specified era.</summary>
		/// <param name="era">The integer representing the era.</param>
		/// <returns>A string containing the name of the era.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="era" /> does not represent a valid era in the calendar specified in the <see cref="P:System.Globalization.DateTimeFormatInfo.Calendar" /> property.</exception>
		// Token: 0x060018DE RID: 6366 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60018DE")]
		[Address(RVA = "0xA724C0", Offset = "0xA718C0", VA = "0x10A724C0")]
		public string GetEraName(int era)
		{
			return null;
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x060018DF RID: 6367 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170002FC")]
		internal string[] AbbreviatedEraNames
		{
			[Token(Token = "0x60018DF")]
			[Address(RVA = "0xA74520", Offset = "0xA73920", VA = "0x10A74520")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns the string containing the abbreviated name of the specified era, if an abbreviation exists.</summary>
		/// <param name="era">The integer representing the era.</param>
		/// <returns>A string containing the abbreviated name of the specified era, if an abbreviation exists.  
		///  -or-  
		///  A string containing the full name of the era, if an abbreviation does not exist.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="era" /> does not represent a valid era in the calendar specified in the <see cref="P:System.Globalization.DateTimeFormatInfo.Calendar" /> property.</exception>
		// Token: 0x060018E0 RID: 6368 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60018E0")]
		[Address(RVA = "0xA71C90", Offset = "0xA71090", VA = "0x10A71C90")]
		public string GetAbbreviatedEraName(int era)
		{
			return null;
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x060018E1 RID: 6369 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170002FD")]
		internal string[] AbbreviatedEnglishEraNames
		{
			[Token(Token = "0x60018E1")]
			[Address(RVA = "0xA744C0", Offset = "0xA738C0", VA = "0x10A744C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the string that separates the components of a date, that is, the year, month, and day.</summary>
		/// <returns>The string that separates the components of a date, that is, the year, month, and day. The default for <see cref="P:System.Globalization.DateTimeFormatInfo.InvariantInfo" /> is "/".</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is being set to <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.DateTimeFormatInfo" /> object is read-only.</exception>
		// Token: 0x170002FE RID: 766
		// (get) Token: 0x060018E2 RID: 6370 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170002FE")]
		public string DateSeparator
		{
			[Token(Token = "0x60018E2")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the custom format string for a long date and long time value.</summary>
		/// <returns>The custom format string for a long date and long time value.</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is being set to <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.DateTimeFormatInfo" /> object is read-only.</exception>
		// Token: 0x170002FF RID: 767
		// (get) Token: 0x060018E3 RID: 6371 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170002FF")]
		public string FullDateTimePattern
		{
			[Token(Token = "0x60018E3")]
			[Address(RVA = "0xA752E0", Offset = "0xA746E0", VA = "0x10A752E0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the custom format string for a long date value.</summary>
		/// <returns>The custom format string for a long date value.</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is being set to <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.DateTimeFormatInfo" /> object is read-only.</exception>
		// Token: 0x17000300 RID: 768
		// (get) Token: 0x060018E4 RID: 6372 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x060018E5 RID: 6373 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000300")]
		public string LongDatePattern
		{
			[Token(Token = "0x60018E4")]
			[Address(RVA = "0xA758B0", Offset = "0xA74CB0", VA = "0x10A758B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60018E5")]
			[Address(RVA = "0xA76520", Offset = "0xA75920", VA = "0x10A76520")]
			set
			{
			}
		}

		/// <summary>Gets or sets the custom format string for a long time value.</summary>
		/// <returns>The format pattern for a long time value.</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is being set to <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.DateTimeFormatInfo" /> object is read-only.</exception>
		// Token: 0x17000301 RID: 769
		// (get) Token: 0x060018E6 RID: 6374 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x060018E7 RID: 6375 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000301")]
		public string LongTimePattern
		{
			[Token(Token = "0x60018E6")]
			[Address(RVA = "0xA758F0", Offset = "0xA74CF0", VA = "0x10A758F0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60018E7")]
			[Address(RVA = "0xA765F0", Offset = "0xA759F0", VA = "0x10A765F0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the custom format string for a month and day value.</summary>
		/// <returns>The custom format string for a month and day value.</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is being set to <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.DateTimeFormatInfo" /> object is read-only.</exception>
		// Token: 0x17000302 RID: 770
		// (get) Token: 0x060018E8 RID: 6376 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000302")]
		public string MonthDayPattern
		{
			[Token(Token = "0x60018E8")]
			[Address(RVA = "0xA75950", Offset = "0xA74D50", VA = "0x10A75950")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the string designator for hours that are "post meridiem" (after noon).</summary>
		/// <returns>The string designator for hours that are "post meridiem" (after noon). The default for <see cref="P:System.Globalization.DateTimeFormatInfo.InvariantInfo" /> is "PM".</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is being set to <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.DateTimeFormatInfo" /> object is read-only.</exception>
		// Token: 0x17000303 RID: 771
		// (get) Token: 0x060018E9 RID: 6377 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000303")]
		public string PMDesignator
		{
			[Token(Token = "0x60018E9")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the custom format string for a time value that is based on the Internet Engineering Task Force (IETF) Request for Comments (RFC) 1123 specification.</summary>
		/// <returns>The custom format string for a time value that is based on the IETF RFC 1123 specification.</returns>
		// Token: 0x17000304 RID: 772
		// (get) Token: 0x060018EA RID: 6378 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000304")]
		public string RFC1123Pattern
		{
			[Token(Token = "0x60018EA")]
			[Address(RVA = "0xA75B50", Offset = "0xA74F50", VA = "0x10A75B50")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the custom format string for a short date value.</summary>
		/// <returns>The custom format string for a short date value.</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is being set to <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.DateTimeFormatInfo" /> object is read-only.</exception>
		// Token: 0x17000305 RID: 773
		// (get) Token: 0x060018EB RID: 6379 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x060018EC RID: 6380 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000305")]
		public string ShortDatePattern
		{
			[Token(Token = "0x60018EB")]
			[Address(RVA = "0xA75B80", Offset = "0xA74F80", VA = "0x10A75B80")]
			get
			{
				return null;
			}
			[Token(Token = "0x60018EC")]
			[Address(RVA = "0xA766D0", Offset = "0xA75AD0", VA = "0x10A766D0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the custom format string for a short time value.</summary>
		/// <returns>The custom format string for a short time value.</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is being set to <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.DateTimeFormatInfo" /> object is read-only.</exception>
		// Token: 0x17000306 RID: 774
		// (get) Token: 0x060018ED RID: 6381 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x060018EE RID: 6382 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000306")]
		public string ShortTimePattern
		{
			[Token(Token = "0x60018ED")]
			[Address(RVA = "0xA75BC0", Offset = "0xA74FC0", VA = "0x10A75BC0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60018EE")]
			[Address(RVA = "0xA767B0", Offset = "0xA75BB0", VA = "0x10A767B0")]
			set
			{
			}
		}

		/// <summary>Gets the custom format string for a sortable date and time value.</summary>
		/// <returns>The custom format string for a sortable date and time value.</returns>
		// Token: 0x17000307 RID: 775
		// (get) Token: 0x060018EF RID: 6383 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000307")]
		public string SortableDateTimePattern
		{
			[Token(Token = "0x60018EF")]
			[Address(RVA = "0xA75C20", Offset = "0xA75020", VA = "0x10A75C20")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x060018F0 RID: 6384 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000308")]
		internal string GeneralShortTimePattern
		{
			[Token(Token = "0x60018F0")]
			[Address(RVA = "0xA75580", Offset = "0xA74980", VA = "0x10A75580")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x060018F1 RID: 6385 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000309")]
		internal string GeneralLongTimePattern
		{
			[Token(Token = "0x60018F1")]
			[Address(RVA = "0xA754F0", Offset = "0xA748F0", VA = "0x10A754F0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x060018F2 RID: 6386 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700030A")]
		internal string DateTimeOffsetPattern
		{
			[Token(Token = "0x60018F2")]
			[Address(RVA = "0xA74BE0", Offset = "0xA73FE0", VA = "0x10A74BE0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the string that separates the components of time, that is, the hour, minutes, and seconds.</summary>
		/// <returns>The string that separates the components of time. The default for <see cref="P:System.Globalization.DateTimeFormatInfo.InvariantInfo" /> is ":".</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is being set to <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.DateTimeFormatInfo" /> object is read-only.</exception>
		// Token: 0x1700030B RID: 779
		// (get) Token: 0x060018F3 RID: 6387 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700030B")]
		public string TimeSeparator
		{
			[Token(Token = "0x60018F3")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the custom format string for a universal, sortable date and time string.</summary>
		/// <returns>The custom format string for a universal, sortable date and time string.</returns>
		// Token: 0x1700030C RID: 780
		// (get) Token: 0x060018F4 RID: 6388 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700030C")]
		public string UniversalSortableDateTimePattern
		{
			[Token(Token = "0x60018F4")]
			[Address(RVA = "0xA75DF0", Offset = "0xA751F0", VA = "0x10A75DF0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the custom format string for a year and month value.</summary>
		/// <returns>The custom format string for a year and month value.</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is being set to <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.DateTimeFormatInfo" /> object is read-only.</exception>
		// Token: 0x1700030D RID: 781
		// (get) Token: 0x060018F5 RID: 6389 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x060018F6 RID: 6390 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700030D")]
		public string YearMonthPattern
		{
			[Token(Token = "0x60018F5")]
			[Address(RVA = "0xA75E20", Offset = "0xA75220", VA = "0x10A75E20")]
			get
			{
				return null;
			}
			[Token(Token = "0x60018F6")]
			[Address(RVA = "0xA76880", Offset = "0xA75C80", VA = "0x10A76880")]
			set
			{
			}
		}

		/// <summary>Gets or sets a one-dimensional array of type <see cref="T:System.String" /> containing the culture-specific abbreviated names of the days of the week.</summary>
		/// <returns>A one-dimensional array of type <see cref="T:System.String" /> containing the culture-specific abbreviated names of the days of the week. The array for <see cref="P:System.Globalization.DateTimeFormatInfo.InvariantInfo" /> contains "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", and "Sat".</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is being set to <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The property is being set to an array that is multidimensional or that has a length that is not exactly 7.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.DateTimeFormatInfo" /> object is read-only.</exception>
		// Token: 0x1700030E RID: 782
		// (get) Token: 0x060018F7 RID: 6391 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700030E")]
		public string[] AbbreviatedDayNames
		{
			[Token(Token = "0x60018F7")]
			[Address(RVA = "0xA74410", Offset = "0xA73810", VA = "0x10A74410")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets a one-dimensional string array that contains the culture-specific full names of the days of the week.</summary>
		/// <returns>A one-dimensional string array that contains the culture-specific full names of the days of the week. The array for <see cref="P:System.Globalization.DateTimeFormatInfo.InvariantInfo" /> contains "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", and "Saturday".</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is being set to <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The property is being set to an array that is multidimensional or that has a length that is not exactly 7.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.DateTimeFormatInfo" /> object is read-only.</exception>
		// Token: 0x1700030F RID: 783
		// (get) Token: 0x060018F8 RID: 6392 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700030F")]
		public string[] DayNames
		{
			[Token(Token = "0x60018F8")]
			[Address(RVA = "0xA74DA0", Offset = "0xA741A0", VA = "0x10A74DA0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets a one-dimensional string array that contains the culture-specific abbreviated names of the months.</summary>
		/// <returns>A one-dimensional string array with 13 elements that contains the culture-specific abbreviated names of the months. For 12-month calendars, the 13th element of the array is an empty string. The array for <see cref="P:System.Globalization.DateTimeFormatInfo.InvariantInfo" /> contains "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec", and "".</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is being set to <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The property is being set to an array that is multidimensional or that has a length that is not exactly 13.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.DateTimeFormatInfo" /> object is read-only.</exception>
		// Token: 0x17000310 RID: 784
		// (get) Token: 0x060018F9 RID: 6393 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000310")]
		public string[] AbbreviatedMonthNames
		{
			[Token(Token = "0x60018F9")]
			[Address(RVA = "0xA74580", Offset = "0xA73980", VA = "0x10A74580")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets a one-dimensional array of type <see cref="T:System.String" /> containing the culture-specific full names of the months.</summary>
		/// <returns>A one-dimensional array of type <see cref="T:System.String" /> containing the culture-specific full names of the months. In a 12-month calendar, the 13th element of the array is an empty string. The array for <see cref="P:System.Globalization.DateTimeFormatInfo.InvariantInfo" /> contains "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December", and "".</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is being set to <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The property is being set to an array that is multidimensional or that has a length that is not exactly 13.</exception>
		/// <exception cref="T:System.InvalidOperationException">The property is being set and the <see cref="T:System.Globalization.DateTimeFormatInfo" /> object is read-only.</exception>
		// Token: 0x17000311 RID: 785
		// (get) Token: 0x060018FA RID: 6394 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000311")]
		public string[] MonthNames
		{
			[Token(Token = "0x60018FA")]
			[Address(RVA = "0xA75A60", Offset = "0xA74E60", VA = "0x10A75A60")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x060018FB RID: 6395 RVA: 0x00010A40 File Offset: 0x0000EC40
		[Token(Token = "0x17000312")]
		internal bool HasSpacesInMonthNames
		{
			[Token(Token = "0x60018FB")]
			[Address(RVA = "0xA75670", Offset = "0xA74A70", VA = "0x10A75670")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x060018FC RID: 6396 RVA: 0x00010A58 File Offset: 0x0000EC58
		[Token(Token = "0x17000313")]
		internal bool HasSpacesInDayNames
		{
			[Token(Token = "0x60018FC")]
			[Address(RVA = "0xA75650", Offset = "0xA74A50", VA = "0x10A75650")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060018FD RID: 6397 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60018FD")]
		[Address(RVA = "0xA76080", Offset = "0xA75480", VA = "0x10A76080")]
		internal string internalGetMonthName(int month, MonthNameStyles style, bool abbreviated)
		{
			return null;
		}

		// Token: 0x060018FE RID: 6398 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60018FE")]
		[Address(RVA = "0xA75F80", Offset = "0xA75380", VA = "0x10A75F80")]
		private string[] internalGetGenitiveMonthNames(bool abbreviated)
		{
			return null;
		}

		// Token: 0x060018FF RID: 6399 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60018FF")]
		[Address(RVA = "0xA76020", Offset = "0xA75420", VA = "0x10A76020")]
		internal string[] internalGetLeapYearMonthNames()
		{
			return null;
		}

		/// <summary>Returns the culture-specific abbreviated name of the specified day of the week based on the culture associated with the current <see cref="T:System.Globalization.DateTimeFormatInfo" /> object.</summary>
		/// <param name="dayofweek">A <see cref="T:System.DayOfWeek" /> value.</param>
		/// <returns>The culture-specific abbreviated name of the day of the week represented by <paramref name="dayofweek" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="dayofweek" /> is not a valid <see cref="T:System.DayOfWeek" /> value.</exception>
		// Token: 0x06001900 RID: 6400 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001900")]
		[Address(RVA = "0xA71B70", Offset = "0xA70F70", VA = "0x10A71B70")]
		public string GetAbbreviatedDayName(DayOfWeek dayofweek)
		{
			return null;
		}

		// Token: 0x06001901 RID: 6401 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001901")]
		[Address(RVA = "0xA722B0", Offset = "0xA716B0", VA = "0x10A722B0")]
		private static string[] GetCombinedPatterns(string[] patterns1, string[] patterns2, string connectString)
		{
			return null;
		}

		/// <summary>Returns all the patterns in which date and time values can be formatted using the specified standard format string.</summary>
		/// <param name="format">A standard format string.</param>
		/// <returns>An array containing the standard patterns in which date and time values can be formatted using the specified format string.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="format" /> is not a valid standard format string.</exception>
		// Token: 0x06001902 RID: 6402 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001902")]
		[Address(RVA = "0xA71ED0", Offset = "0xA712D0", VA = "0x10A71ED0")]
		public string[] GetAllDateTimePatterns(char format)
		{
			return null;
		}

		/// <summary>Returns the culture-specific full name of the specified day of the week based on the culture associated with the current <see cref="T:System.Globalization.DateTimeFormatInfo" /> object.</summary>
		/// <param name="dayofweek">A <see cref="T:System.DayOfWeek" /> value.</param>
		/// <returns>The culture-specific full name of the day of the week represented by <paramref name="dayofweek" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="dayofweek" /> is not a valid <see cref="T:System.DayOfWeek" /> value.</exception>
		// Token: 0x06001903 RID: 6403 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001903")]
		[Address(RVA = "0xA723A0", Offset = "0xA717A0", VA = "0x10A723A0")]
		public string GetDayName(DayOfWeek dayofweek)
		{
			return null;
		}

		/// <summary>Returns the culture-specific abbreviated name of the specified month based on the culture associated with the current <see cref="T:System.Globalization.DateTimeFormatInfo" /> object.</summary>
		/// <param name="month">An integer from 1 through 13 representing the name of the month to retrieve.</param>
		/// <returns>The culture-specific abbreviated name of the month represented by <paramref name="month" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="month" /> is less than 1 or greater than 13.</exception>
		// Token: 0x06001904 RID: 6404 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001904")]
		[Address(RVA = "0xA71DB0", Offset = "0xA711B0", VA = "0x10A71DB0")]
		public string GetAbbreviatedMonthName(int month)
		{
			return null;
		}

		/// <summary>Returns the culture-specific full name of the specified month based on the culture associated with the current <see cref="T:System.Globalization.DateTimeFormatInfo" /> object.</summary>
		/// <param name="month">An integer from 1 through 13 representing the name of the month to retrieve.</param>
		/// <returns>The culture-specific full name of the month represented by <paramref name="month" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="month" /> is less than 1 or greater than 13.</exception>
		// Token: 0x06001905 RID: 6405 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001905")]
		[Address(RVA = "0xA72B10", Offset = "0xA71F10", VA = "0x10A72B10")]
		public string GetMonthName(int month)
		{
			return null;
		}

		// Token: 0x06001906 RID: 6406 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001906")]
		[Address(RVA = "0xA72930", Offset = "0xA71D30", VA = "0x10A72930")]
		private static string[] GetMergedPatterns(string[] patterns, string defaultPattern)
		{
			return null;
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06001907 RID: 6407 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000314")]
		private string[] AllYearMonthPatterns
		{
			[Token(Token = "0x6001907")]
			[Address(RVA = "0xA74950", Offset = "0xA73D50", VA = "0x10A74950")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06001908 RID: 6408 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000315")]
		private string[] AllShortDatePatterns
		{
			[Token(Token = "0x6001908")]
			[Address(RVA = "0xA747C0", Offset = "0xA73BC0", VA = "0x10A747C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06001909 RID: 6409 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000316")]
		private string[] AllShortTimePatterns
		{
			[Token(Token = "0x6001909")]
			[Address(RVA = "0xA74890", Offset = "0xA73C90", VA = "0x10A74890")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x0600190A RID: 6410 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000317")]
		private string[] AllLongDatePatterns
		{
			[Token(Token = "0x600190A")]
			[Address(RVA = "0xA74630", Offset = "0xA73A30", VA = "0x10A74630")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x0600190B RID: 6411 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000318")]
		private string[] AllLongTimePatterns
		{
			[Token(Token = "0x600190B")]
			[Address(RVA = "0xA74700", Offset = "0xA73B00", VA = "0x10A74700")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x0600190C RID: 6412 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000319")]
		private string[] UnclonedYearMonthPatterns
		{
			[Token(Token = "0x600190C")]
			[Address(RVA = "0xA75D90", Offset = "0xA75190", VA = "0x10A75D90")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x0600190D RID: 6413 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700031A")]
		private string[] UnclonedShortDatePatterns
		{
			[Token(Token = "0x600190D")]
			[Address(RVA = "0xA75CF0", Offset = "0xA750F0", VA = "0x10A75CF0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x0600190E RID: 6414 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700031B")]
		private string[] UnclonedLongDatePatterns
		{
			[Token(Token = "0x600190E")]
			[Address(RVA = "0xA75C50", Offset = "0xA75050", VA = "0x10A75C50")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x0600190F RID: 6415 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700031C")]
		private string[] UnclonedShortTimePatterns
		{
			[Token(Token = "0x600190F")]
			[Address(RVA = "0xA75D50", Offset = "0xA75150", VA = "0x10A75D50")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06001910 RID: 6416 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700031D")]
		private string[] UnclonedLongTimePatterns
		{
			[Token(Token = "0x6001910")]
			[Address(RVA = "0xA75CB0", Offset = "0xA750B0", VA = "0x10A75CB0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Globalization.DateTimeFormatInfo" /> object is read-only.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Globalization.DateTimeFormatInfo" /> object is read-only; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06001911 RID: 6417 RVA: 0x00010A70 File Offset: 0x0000EC70
		[Token(Token = "0x1700031E")]
		public bool IsReadOnly
		{
			[Token(Token = "0x6001911")]
			[Address(RVA = "0x8EDA50", Offset = "0x8ECE50", VA = "0x108EDA50")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets or sets a string array of month names associated with the current <see cref="T:System.Globalization.DateTimeFormatInfo" /> object.</summary>
		/// <returns>A string array of month names.</returns>
		/// <exception cref="T:System.ArgumentException">In a set operation, the array is multidimensional or has a length that is not exactly 13.</exception>
		/// <exception cref="T:System.ArgumentNullException">In a set operation, the array or one of its elements is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">In a set operation, the current <see cref="T:System.Globalization.DateTimeFormatInfo" /> object is read-only.</exception>
		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06001912 RID: 6418 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700031F")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public string[] MonthGenitiveNames
		{
			[Token(Token = "0x6001912")]
			[Address(RVA = "0xA759B0", Offset = "0xA74DB0", VA = "0x10A759B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06001913 RID: 6419 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000320")]
		internal string FullTimeSpanPositivePattern
		{
			[Token(Token = "0x6001913")]
			[Address(RVA = "0xA75450", Offset = "0xA74850", VA = "0x10A75450")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06001914 RID: 6420 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000321")]
		internal string FullTimeSpanNegativePattern
		{
			[Token(Token = "0x6001914")]
			[Address(RVA = "0xA75370", Offset = "0xA74770", VA = "0x10A75370")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06001915 RID: 6421 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000322")]
		internal CompareInfo CompareInfo
		{
			[Token(Token = "0x6001915")]
			[Address(RVA = "0xA74A20", Offset = "0xA73E20", VA = "0x10A74A20")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001916 RID: 6422 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001916")]
		[Address(RVA = "0xA740B0", Offset = "0xA734B0", VA = "0x10A740B0")]
		internal static void ValidateStyles(DateTimeStyles style, string parameterName)
		{
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06001917 RID: 6423 RVA: 0x00010A88 File Offset: 0x0000EC88
		[Token(Token = "0x17000323")]
		internal DateTimeFormatFlags FormatFlags
		{
			[Token(Token = "0x6001917")]
			[Address(RVA = "0xA74EB0", Offset = "0xA742B0", VA = "0x10A74EB0")]
			get
			{
				return DateTimeFormatFlags.None;
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06001918 RID: 6424 RVA: 0x00010AA0 File Offset: 0x0000ECA0
		[Token(Token = "0x17000324")]
		internal bool HasForceTwoDigitYears
		{
			[Token(Token = "0x6001918")]
			[Address(RVA = "0xA75610", Offset = "0xA74A10", VA = "0x10A75610")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06001919 RID: 6425 RVA: 0x00010AB8 File Offset: 0x0000ECB8
		[Token(Token = "0x17000325")]
		internal bool HasYearMonthAdjustment
		{
			[Token(Token = "0x6001919")]
			[Address(RVA = "0xA75690", Offset = "0xA74A90", VA = "0x10A75690")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600191A RID: 6426 RVA: 0x00010AD0 File Offset: 0x0000ECD0
		[Token(Token = "0x600191A")]
		[Address(RVA = "0xA741A0", Offset = "0xA735A0", VA = "0x10A741A0")]
		internal bool YearMonthAdjustment(ref int year, ref int month, bool parsedMonthName)
		{
			return default(bool);
		}

		// Token: 0x0600191B RID: 6427 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600191B")]
		[Address(RVA = "0xA72830", Offset = "0xA71C30", VA = "0x10A72830")]
		internal static DateTimeFormatInfo GetJapaneseCalendarDTFI()
		{
			return null;
		}

		// Token: 0x0600191C RID: 6428 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600191C")]
		[Address(RVA = "0xA72C30", Offset = "0xA72030", VA = "0x10A72C30")]
		internal static DateTimeFormatInfo GetTaiwanCalendarDTFI()
		{
			return null;
		}

		// Token: 0x0600191D RID: 6429 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600191D")]
		[Address(RVA = "0xA70C30", Offset = "0xA70030", VA = "0x10A70C30")]
		private void ClearTokenHashTable()
		{
		}

		// Token: 0x0600191E RID: 6430 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600191E")]
		[Address(RVA = "0xA70D30", Offset = "0xA70130", VA = "0x10A70D30")]
		internal TokenHashValue[] CreateTokenHashTable()
		{
			return null;
		}

		// Token: 0x0600191F RID: 6431 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600191F")]
		[Address(RVA = "0xA70BA0", Offset = "0xA6FFA0", VA = "0x10A70BA0")]
		private void AddMonthNames(TokenHashValue[] temp, string monthPostfix)
		{
		}

		// Token: 0x06001920 RID: 6432 RVA: 0x00010AE8 File Offset: 0x0000ECE8
		[Token(Token = "0x6001920")]
		[Address(RVA = "0xA73EC0", Offset = "0xA732C0", VA = "0x10A73EC0")]
		private static bool TryParseHebrewNumber(ref __DTString str, out bool badFormat, out int number)
		{
			return default(bool);
		}

		// Token: 0x06001921 RID: 6433 RVA: 0x00010B00 File Offset: 0x0000ED00
		[Token(Token = "0x6001921")]
		[Address(RVA = "0xA73430", Offset = "0xA72830", VA = "0x10A73430")]
		private static bool IsHebrewChar(char ch)
		{
			return default(bool);
		}

		// Token: 0x06001922 RID: 6434 RVA: 0x00010B18 File Offset: 0x0000ED18
		[Token(Token = "0x6001922")]
		[Address(RVA = "0xA73AF0", Offset = "0xA72EF0", VA = "0x10A73AF0")]
		internal bool Tokenize(TokenType TokenMask, out TokenType tokenType, out int tokenValue, ref __DTString str)
		{
			return default(bool);
		}

		// Token: 0x06001923 RID: 6435 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001923")]
		[Address(RVA = "0xA72F60", Offset = "0xA72360", VA = "0x10A72F60")]
		private void InsertAtCurrentHashNode(TokenHashValue[] hashTable, string str, char ch, TokenType tokenType, int tokenValue, int pos, int hashcode, int hashProbe)
		{
		}

		// Token: 0x06001924 RID: 6436 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001924")]
		[Address(RVA = "0xA73100", Offset = "0xA72500", VA = "0x10A73100")]
		private void InsertHash(TokenHashValue[] hashTable, string str, TokenType tokenType, int tokenValue)
		{
		}

		// Token: 0x06001925 RID: 6437 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001925")]
		[Address(RVA = "0xA742A0", Offset = "0xA736A0", VA = "0x10A742A0")]
		static DateTimeFormatInfo()
		{
		}

		// Token: 0x04000D2F RID: 3375
		[Token(Token = "0x4000D2F")]
		private static DateTimeFormatInfo invariantInfo;

		// Token: 0x04000D30 RID: 3376
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000D30")]
		[NonSerialized]
		private CultureData m_cultureData;

		// Token: 0x04000D31 RID: 3377
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000D31")]
		[OptionalField]
		internal string m_name;

		// Token: 0x04000D32 RID: 3378
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000D32")]
		[NonSerialized]
		private string m_langName;

		// Token: 0x04000D33 RID: 3379
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000D33")]
		[NonSerialized]
		private CompareInfo m_compareInfo;

		// Token: 0x04000D34 RID: 3380
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000D34")]
		[NonSerialized]
		private CultureInfo m_cultureInfo;

		// Token: 0x04000D35 RID: 3381
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000D35")]
		internal string amDesignator;

		// Token: 0x04000D36 RID: 3382
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000D36")]
		internal string pmDesignator;

		// Token: 0x04000D37 RID: 3383
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000D37")]
		[OptionalField]
		internal string dateSeparator;

		// Token: 0x04000D38 RID: 3384
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000D38")]
		[OptionalField]
		internal string generalShortTimePattern;

		// Token: 0x04000D39 RID: 3385
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000D39")]
		[OptionalField]
		internal string generalLongTimePattern;

		// Token: 0x04000D3A RID: 3386
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000D3A")]
		[OptionalField]
		internal string timeSeparator;

		// Token: 0x04000D3B RID: 3387
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000D3B")]
		internal string monthDayPattern;

		// Token: 0x04000D3C RID: 3388
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000D3C")]
		[OptionalField]
		internal string dateTimeOffsetPattern;

		// Token: 0x04000D3D RID: 3389
		[Token(Token = "0x4000D3D")]
		internal const string rfc1123Pattern = "ddd, dd MMM yyyy HH':'mm':'ss 'GMT'";

		// Token: 0x04000D3E RID: 3390
		[Token(Token = "0x4000D3E")]
		internal const string sortableDateTimePattern = "yyyy'-'MM'-'dd'T'HH':'mm':'ss";

		// Token: 0x04000D3F RID: 3391
		[Token(Token = "0x4000D3F")]
		internal const string universalSortableDateTimePattern = "yyyy'-'MM'-'dd HH':'mm':'ss'Z'";

		// Token: 0x04000D40 RID: 3392
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000D40")]
		internal Calendar calendar;

		// Token: 0x04000D41 RID: 3393
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000D41")]
		internal int firstDayOfWeek;

		// Token: 0x04000D42 RID: 3394
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000D42")]
		internal int calendarWeekRule;

		// Token: 0x04000D43 RID: 3395
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000D43")]
		[OptionalField]
		[NonSerialized]
		internal string fullDateTimePattern;

		// Token: 0x04000D44 RID: 3396
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000D44")]
		internal string[] abbreviatedDayNames;

		// Token: 0x04000D45 RID: 3397
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000D45")]
		[OptionalField]
		internal string[] m_superShortDayNames;

		// Token: 0x04000D46 RID: 3398
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000D46")]
		internal string[] dayNames;

		// Token: 0x04000D47 RID: 3399
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000D47")]
		internal string[] abbreviatedMonthNames;

		// Token: 0x04000D48 RID: 3400
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000D48")]
		internal string[] monthNames;

		// Token: 0x04000D49 RID: 3401
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000D49")]
		[OptionalField]
		internal string[] genitiveMonthNames;

		// Token: 0x04000D4A RID: 3402
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x4000D4A")]
		[OptionalField]
		internal string[] m_genitiveAbbreviatedMonthNames;

		// Token: 0x04000D4B RID: 3403
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000D4B")]
		[OptionalField]
		internal string[] leapYearMonthNames;

		// Token: 0x04000D4C RID: 3404
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x4000D4C")]
		internal string longDatePattern;

		// Token: 0x04000D4D RID: 3405
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000D4D")]
		internal string shortDatePattern;

		// Token: 0x04000D4E RID: 3406
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x4000D4E")]
		internal string yearMonthPattern;

		// Token: 0x04000D4F RID: 3407
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000D4F")]
		internal string longTimePattern;

		// Token: 0x04000D50 RID: 3408
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x4000D50")]
		internal string shortTimePattern;

		// Token: 0x04000D51 RID: 3409
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x4000D51")]
		[OptionalField]
		private string[] allYearMonthPatterns;

		// Token: 0x04000D52 RID: 3410
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x4000D52")]
		internal string[] allShortDatePatterns;

		// Token: 0x04000D53 RID: 3411
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000D53")]
		internal string[] allLongDatePatterns;

		// Token: 0x04000D54 RID: 3412
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x4000D54")]
		internal string[] allShortTimePatterns;

		// Token: 0x04000D55 RID: 3413
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x4000D55")]
		internal string[] allLongTimePatterns;

		// Token: 0x04000D56 RID: 3414
		[FieldOffset(Offset = "0x94")]
		[Token(Token = "0x4000D56")]
		internal string[] m_eraNames;

		// Token: 0x04000D57 RID: 3415
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x4000D57")]
		internal string[] m_abbrevEraNames;

		// Token: 0x04000D58 RID: 3416
		[FieldOffset(Offset = "0x9C")]
		[Token(Token = "0x4000D58")]
		internal string[] m_abbrevEnglishEraNames;

		// Token: 0x04000D59 RID: 3417
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x4000D59")]
		internal int[] optionalCalendars;

		// Token: 0x04000D5A RID: 3418
		[Token(Token = "0x4000D5A")]
		private const int DEFAULT_ALL_DATETIMES_SIZE = 132;

		// Token: 0x04000D5B RID: 3419
		[FieldOffset(Offset = "0xA4")]
		[Token(Token = "0x4000D5B")]
		internal bool m_isReadOnly;

		// Token: 0x04000D5C RID: 3420
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x4000D5C")]
		[OptionalField]
		internal DateTimeFormatFlags formatFlags;

		// Token: 0x04000D5D RID: 3421
		[Token(Token = "0x4000D5D")]
		internal static bool preferExistingTokens;

		// Token: 0x04000D5E RID: 3422
		[FieldOffset(Offset = "0xAC")]
		[Token(Token = "0x4000D5E")]
		[OptionalField]
		private int CultureID;

		// Token: 0x04000D5F RID: 3423
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x4000D5F")]
		[OptionalField]
		private bool m_useUserOverride;

		// Token: 0x04000D60 RID: 3424
		[FieldOffset(Offset = "0xB1")]
		[Token(Token = "0x4000D60")]
		[OptionalField]
		private bool bUseCalendarInfo;

		// Token: 0x04000D61 RID: 3425
		[FieldOffset(Offset = "0xB4")]
		[Token(Token = "0x4000D61")]
		[OptionalField]
		private int nDataItem;

		// Token: 0x04000D62 RID: 3426
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x4000D62")]
		[OptionalField]
		internal bool m_isDefaultCalendar;

		// Token: 0x04000D63 RID: 3427
		[Token(Token = "0x4000D63")]
		[OptionalField]
		private static Hashtable s_calendarNativeNames;

		// Token: 0x04000D64 RID: 3428
		[FieldOffset(Offset = "0xBC")]
		[Token(Token = "0x4000D64")]
		[OptionalField]
		internal string[] m_dateWords;

		// Token: 0x04000D65 RID: 3429
		[FieldOffset(Offset = "0xC0")]
		[Token(Token = "0x4000D65")]
		[NonSerialized]
		private string m_fullTimeSpanPositivePattern;

		// Token: 0x04000D66 RID: 3430
		[FieldOffset(Offset = "0xC4")]
		[Token(Token = "0x4000D66")]
		[NonSerialized]
		private string m_fullTimeSpanNegativePattern;

		// Token: 0x04000D67 RID: 3431
		[Token(Token = "0x4000D67")]
		internal const DateTimeStyles InvalidDateTimeStyles = ~(DateTimeStyles.AllowLeadingWhite | DateTimeStyles.AllowTrailingWhite | DateTimeStyles.AllowInnerWhite | DateTimeStyles.NoCurrentDateDefault | DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeLocal | DateTimeStyles.AssumeUniversal | DateTimeStyles.RoundtripKind);

		// Token: 0x04000D68 RID: 3432
		[FieldOffset(Offset = "0xC8")]
		[Token(Token = "0x4000D68")]
		[NonSerialized]
		private TokenHashValue[] m_dtfiTokenHash;

		// Token: 0x04000D69 RID: 3433
		[Token(Token = "0x4000D69")]
		private const int TOKEN_HASH_SIZE = 199;

		// Token: 0x04000D6A RID: 3434
		[Token(Token = "0x4000D6A")]
		private const int SECOND_PRIME = 197;

		// Token: 0x04000D6B RID: 3435
		[Token(Token = "0x4000D6B")]
		private const string dateSeparatorOrTimeZoneOffset = "-";

		// Token: 0x04000D6C RID: 3436
		[Token(Token = "0x4000D6C")]
		private const string invariantDateSeparator = "/";

		// Token: 0x04000D6D RID: 3437
		[Token(Token = "0x4000D6D")]
		private const string invariantTimeSeparator = ":";

		// Token: 0x04000D6E RID: 3438
		[Token(Token = "0x4000D6E")]
		internal const string IgnorablePeriod = ".";

		// Token: 0x04000D6F RID: 3439
		[Token(Token = "0x4000D6F")]
		internal const string IgnorableComma = ",";

		// Token: 0x04000D70 RID: 3440
		[Token(Token = "0x4000D70")]
		internal const string CJKYearSuff = "�";

		// Token: 0x04000D71 RID: 3441
		[Token(Token = "0x4000D71")]
		internal const string CJKMonthSuff = "�";

		// Token: 0x04000D72 RID: 3442
		[Token(Token = "0x4000D72")]
		internal const string CJKDaySuff = "�";

		// Token: 0x04000D73 RID: 3443
		[Token(Token = "0x4000D73")]
		internal const string KoreanYearSuff = "�";

		// Token: 0x04000D74 RID: 3444
		[Token(Token = "0x4000D74")]
		internal const string KoreanMonthSuff = "�";

		// Token: 0x04000D75 RID: 3445
		[Token(Token = "0x4000D75")]
		internal const string KoreanDaySuff = "�";

		// Token: 0x04000D76 RID: 3446
		[Token(Token = "0x4000D76")]
		internal const string KoreanHourSuff = "�";

		// Token: 0x04000D77 RID: 3447
		[Token(Token = "0x4000D77")]
		internal const string KoreanMinuteSuff = "�";

		// Token: 0x04000D78 RID: 3448
		[Token(Token = "0x4000D78")]
		internal const string KoreanSecondSuff = "�";

		// Token: 0x04000D79 RID: 3449
		[Token(Token = "0x4000D79")]
		internal const string CJKHourSuff = "�";

		// Token: 0x04000D7A RID: 3450
		[Token(Token = "0x4000D7A")]
		internal const string ChineseHourSuff = "�";

		// Token: 0x04000D7B RID: 3451
		[Token(Token = "0x4000D7B")]
		internal const string CJKMinuteSuff = "�";

		// Token: 0x04000D7C RID: 3452
		[Token(Token = "0x4000D7C")]
		internal const string CJKSecondSuff = "�";

		// Token: 0x04000D7D RID: 3453
		[Token(Token = "0x4000D7D")]
		internal const string LocalTimeMark = "T";

		// Token: 0x04000D7E RID: 3454
		[Token(Token = "0x4000D7E")]
		internal const string KoreanLangName = "ko";

		// Token: 0x04000D7F RID: 3455
		[Token(Token = "0x4000D7F")]
		internal const string JapaneseLangName = "ja";

		// Token: 0x04000D80 RID: 3456
		[Token(Token = "0x4000D80")]
		internal const string EnglishLangName = "en";

		// Token: 0x04000D81 RID: 3457
		[Token(Token = "0x4000D81")]
		private static DateTimeFormatInfo s_jajpDTFI;

		// Token: 0x04000D82 RID: 3458
		[Token(Token = "0x4000D82")]
		private static DateTimeFormatInfo s_zhtwDTFI;
	}
}
