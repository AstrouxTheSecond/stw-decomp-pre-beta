using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents a point in time, typically expressed as a date and time of day, relative to Coordinated Universal Time (UTC).</summary>
	// Token: 0x020000CC RID: 204
	[Token(Token = "0x20000CC")]
	[Serializable]
	[StructLayout(3)]
	public struct DateTimeOffset : IComparable, IFormattable, ISerializable, IDeserializationCallback, IComparable<DateTimeOffset>, IEquatable<DateTimeOffset>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.DateTimeOffset" /> structure using the specified number of ticks and offset.</summary>
		/// <param name="ticks">A date and time expressed as the number of 100-nanosecond intervals that have elapsed since 12:00:00 midnight on January 1, 0001.</param>
		/// <param name="offset">The time's offset from Coordinated Universal Time (UTC).</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="offset" /> is not specified in whole minutes.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <see cref="P:System.DateTimeOffset.UtcDateTime" /> property is earlier than <see cref="F:System.DateTimeOffset.MinValue" /> or later than <see cref="F:System.DateTimeOffset.MaxValue" />.  
		///  -or-  
		///  <paramref name="ticks" /> is less than <see langword="DateTimeOffset.MinValue.Ticks" /> or greater than <see langword="DateTimeOffset.MaxValue.Ticks" />.  
		///  -or-  
		///  <paramref name="Offset" /> s less than -14 hours or greater than 14 hours.</exception>
		// Token: 0x060006D2 RID: 1746 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006D2")]
		[Address(RVA = "0xB2C100", Offset = "0xB2B500", VA = "0x10B2C100")]
		public DateTimeOffset(long ticks, TimeSpan offset)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.DateTimeOffset" /> structure using the specified <see cref="T:System.DateTime" /> value.</summary>
		/// <param name="dateTime">A date and time.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The Coordinated Universal Time (UTC) date and time that results from applying the offset is earlier than <see cref="F:System.DateTimeOffset.MinValue" />.  
		///  -or-  
		///  The UTC date and time that results from applying the offset is later than <see cref="F:System.DateTimeOffset.MaxValue" />.</exception>
		// Token: 0x060006D3 RID: 1747 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006D3")]
		[Address(RVA = "0xB2C450", Offset = "0xB2B850", VA = "0x10B2C450")]
		public DateTimeOffset(DateTime dateTime)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.DateTimeOffset" /> structure using the specified <see cref="T:System.DateTime" /> value and offset.</summary>
		/// <param name="dateTime">A date and time.</param>
		/// <param name="offset">The time's offset from Coordinated Universal Time (UTC).</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="dateTime.Kind" /> equals <see cref="F:System.DateTimeKind.Utc" /> and <paramref name="offset" /> does not equal zero.  
		/// -or-  
		/// <paramref name="dateTime.Kind" /> equals <see cref="F:System.DateTimeKind.Local" /> and <paramref name="offset" /> does not equal the offset of the system's local time zone.  
		/// -or-  
		/// <paramref name="offset" /> is not specified in whole minutes.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> is less than -14 hours or greater than 14 hours.  
		/// -or-  
		/// <see cref="P:System.DateTimeOffset.UtcDateTime" /> is less than <see cref="F:System.DateTimeOffset.MinValue" /> or greater than <see cref="F:System.DateTimeOffset.MaxValue" />.</exception>
		// Token: 0x060006D4 RID: 1748 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006D4")]
		[Address(RVA = "0xB2C2B0", Offset = "0xB2B6B0", VA = "0x10B2C2B0")]
		public DateTimeOffset(DateTime dateTime, TimeSpan offset)
		{
		}

		/// <summary>Gets a <see cref="T:System.DateTimeOffset" /> object that is set to the current date and time on the current computer, with the offset set to the local time's offset from Coordinated Universal Time (UTC).</summary>
		/// <returns>A <see cref="T:System.DateTimeOffset" /> object whose date and time is the current local time and whose offset is the local time zone's offset from Coordinated Universal Time (UTC).</returns>
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060006D5 RID: 1749 RVA: 0x00006678 File Offset: 0x00004878
		[Token(Token = "0x170000A6")]
		public static DateTimeOffset Now
		{
			[Token(Token = "0x60006D5")]
			[Address(RVA = "0xB2C6F0", Offset = "0xB2BAF0", VA = "0x10B2C6F0")]
			get
			{
				return default(DateTimeOffset);
			}
		}

		/// <summary>Gets a <see cref="T:System.DateTime" /> value that represents the date and time of the current <see cref="T:System.DateTimeOffset" /> object.</summary>
		/// <returns>The date and time of the current <see cref="T:System.DateTimeOffset" /> object.</returns>
		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060006D6 RID: 1750 RVA: 0x00006690 File Offset: 0x00004890
		[Token(Token = "0x170000A7")]
		public DateTime DateTime
		{
			[Token(Token = "0x60006D6")]
			[Address(RVA = "0xB2C5B0", Offset = "0xB2B9B0", VA = "0x10B2C5B0")]
			get
			{
				return default(DateTime);
			}
		}

		/// <summary>Gets a <see cref="T:System.DateTime" /> value that represents the Coordinated Universal Time (UTC) date and time of the current <see cref="T:System.DateTimeOffset" /> object.</summary>
		/// <returns>The Coordinated Universal Time (UTC) date and time of the current <see cref="T:System.DateTimeOffset" /> object.</returns>
		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060006D7 RID: 1751 RVA: 0x000066A8 File Offset: 0x000048A8
		[Token(Token = "0x170000A8")]
		public DateTime UtcDateTime
		{
			[Token(Token = "0x60006D7")]
			[Address(RVA = "0xB2C800", Offset = "0xB2BC00", VA = "0x10B2C800")]
			get
			{
				return default(DateTime);
			}
		}

		/// <summary>Gets a <see cref="T:System.DateTime" /> value that represents the local date and time of the current <see cref="T:System.DateTimeOffset" /> object.</summary>
		/// <returns>The local date and time of the current <see cref="T:System.DateTimeOffset" /> object.</returns>
		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060006D8 RID: 1752 RVA: 0x000066C0 File Offset: 0x000048C0
		[Token(Token = "0x170000A9")]
		public DateTime LocalDateTime
		{
			[Token(Token = "0x60006D8")]
			[Address(RVA = "0xB2C620", Offset = "0xB2BA20", VA = "0x10B2C620")]
			get
			{
				return default(DateTime);
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060006D9 RID: 1753 RVA: 0x000066D8 File Offset: 0x000048D8
		[Token(Token = "0x170000AA")]
		private DateTime ClockDateTime
		{
			[Token(Token = "0x60006D9")]
			[Address(RVA = "0xB2C500", Offset = "0xB2B900", VA = "0x10B2C500")]
			get
			{
				return default(DateTime);
			}
		}

		/// <summary>Gets the day of the month represented by the current <see cref="T:System.DateTimeOffset" /> object.</summary>
		/// <returns>The day component of the current <see cref="T:System.DateTimeOffset" /> object, expressed as a value between 1 and 31.</returns>
		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060006DA RID: 1754 RVA: 0x000066F0 File Offset: 0x000048F0
		[Token(Token = "0x170000AB")]
		public int Day
		{
			[Token(Token = "0x60006DA")]
			[Address(RVA = "0xB2C5C0", Offset = "0xB2B9C0", VA = "0x10B2C5C0")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the hour component of the time represented by the current <see cref="T:System.DateTimeOffset" /> object.</summary>
		/// <returns>The hour component of the current <see cref="T:System.DateTimeOffset" /> object. This property uses a 24-hour clock; the value ranges from 0 to 23.</returns>
		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060006DB RID: 1755 RVA: 0x00006708 File Offset: 0x00004908
		[Token(Token = "0x170000AC")]
		public int Hour
		{
			[Token(Token = "0x60006DB")]
			[Address(RVA = "0xB2C5F0", Offset = "0xB2B9F0", VA = "0x10B2C5F0")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the minute component of the time represented by the current <see cref="T:System.DateTimeOffset" /> object.</summary>
		/// <returns>The minute component of the current <see cref="T:System.DateTimeOffset" /> object, expressed as an integer between 0 and 59.</returns>
		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060006DC RID: 1756 RVA: 0x00006720 File Offset: 0x00004920
		[Token(Token = "0x170000AD")]
		public int Minute
		{
			[Token(Token = "0x60006DC")]
			[Address(RVA = "0xB2C690", Offset = "0xB2BA90", VA = "0x10B2C690")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the month component of the date represented by the current <see cref="T:System.DateTimeOffset" /> object.</summary>
		/// <returns>The month component of the current <see cref="T:System.DateTimeOffset" /> object, expressed as an integer between 1 and 12.</returns>
		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060006DD RID: 1757 RVA: 0x00006738 File Offset: 0x00004938
		[Token(Token = "0x170000AE")]
		public int Month
		{
			[Token(Token = "0x60006DD")]
			[Address(RVA = "0xB2C6C0", Offset = "0xB2BAC0", VA = "0x10B2C6C0")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the time's offset from Coordinated Universal Time (UTC).</summary>
		/// <returns>The difference between the current <see cref="T:System.DateTimeOffset" /> object's time value and Coordinated Universal Time (UTC).</returns>
		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060006DE RID: 1758 RVA: 0x00006750 File Offset: 0x00004950
		[Token(Token = "0x170000AF")]
		public TimeSpan Offset
		{
			[Token(Token = "0x60006DE")]
			[Address(RVA = "0xB2C760", Offset = "0xB2BB60", VA = "0x10B2C760")]
			get
			{
				return default(TimeSpan);
			}
		}

		/// <summary>Gets the second component of the clock time represented by the current <see cref="T:System.DateTimeOffset" /> object.</summary>
		/// <returns>The second component of the <see cref="T:System.DateTimeOffset" /> object, expressed as an integer value between 0 and 59.</returns>
		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060006DF RID: 1759 RVA: 0x00006768 File Offset: 0x00004968
		[Token(Token = "0x170000B0")]
		public int Second
		{
			[Token(Token = "0x60006DF")]
			[Address(RVA = "0xB2C7A0", Offset = "0xB2BBA0", VA = "0x10B2C7A0")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the number of ticks that represents the date and time of the current <see cref="T:System.DateTimeOffset" /> object in clock time.</summary>
		/// <returns>The number of ticks in the <see cref="T:System.DateTimeOffset" /> object's clock time.</returns>
		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060006E0 RID: 1760 RVA: 0x00006780 File Offset: 0x00004980
		[Token(Token = "0x170000B1")]
		public long Ticks
		{
			[Token(Token = "0x60006E0")]
			[Address(RVA = "0xB2C7D0", Offset = "0xB2BBD0", VA = "0x10B2C7D0")]
			get
			{
				return 0L;
			}
		}

		/// <summary>Gets the year component of the date represented by the current <see cref="T:System.DateTimeOffset" /> object.</summary>
		/// <returns>The year component of the current <see cref="T:System.DateTimeOffset" /> object, expressed as an integer value between 0 and 9999.</returns>
		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060006E1 RID: 1761 RVA: 0x00006798 File Offset: 0x00004998
		[Token(Token = "0x170000B2")]
		public int Year
		{
			[Token(Token = "0x60006E1")]
			[Address(RVA = "0xB2C860", Offset = "0xB2BC60", VA = "0x10B2C860")]
			get
			{
				return 0;
			}
		}

		/// <summary>Compares two <see cref="T:System.DateTimeOffset" /> objects and indicates whether the first is earlier than the second, equal to the second, or later than the second.</summary>
		/// <param name="first">The first object to compare.</param>
		/// <param name="second">The second object to compare.</param>
		/// <returns>A signed integer that indicates whether the value of the <paramref name="first" /> parameter is earlier than, later than, or the same time as the value of the <paramref name="second" /> parameter, as the following table shows.  
		///   Return value  
		///
		///   Meaning  
		///
		///   Less than zero  
		///
		///  <paramref name="first" /> is earlier than <paramref name="second" />.  
		///
		///   Zero  
		///
		///  <paramref name="first" /> is equal to <paramref name="second" />.  
		///
		///   Greater than zero  
		///
		///  <paramref name="first" /> is later than <paramref name="second" />.</returns>
		// Token: 0x060006E2 RID: 1762 RVA: 0x000067B0 File Offset: 0x000049B0
		[Token(Token = "0x60006E2")]
		[Address(RVA = "0xB2B230", Offset = "0xB2A630", VA = "0x10B2B230")]
		public static int Compare(DateTimeOffset first, DateTimeOffset second)
		{
			return 0;
		}

		/// <summary>Compares the value of the current <see cref="T:System.DateTimeOffset" /> object with another object of the same type.</summary>
		/// <param name="obj">The object to compare with the current <see cref="T:System.DateTimeOffset" /> object.</param>
		/// <returns>A 32-bit signed integer that indicates whether the current <see cref="T:System.DateTimeOffset" /> object is less than, equal to, or greater than <paramref name="obj" />. The return values of the method are interpreted as follows:  
		///   Return Value  
		///
		///   Description  
		///
		///   Less than zero  
		///
		///   The current <see cref="T:System.DateTimeOffset" /> object is less than (earlier than) <paramref name="obj" />.  
		///
		///   Zero  
		///
		///   The current <see cref="T:System.DateTimeOffset" /> object is equal to (the same point in time as) <paramref name="obj" />.  
		///
		///   Greater than zero  
		///
		///   The current <see cref="T:System.DateTimeOffset" /> object is greater than (later than) <paramref name="obj" />.</returns>
		// Token: 0x060006E3 RID: 1763 RVA: 0x000067C8 File Offset: 0x000049C8
		[Token(Token = "0x60006E3")]
		[Address(RVA = "0xB2B820", Offset = "0xB2AC20", VA = "0x10B2B820", Slot = "4")]
		int IComparable.CompareTo(object obj)
		{
			return 0;
		}

		/// <summary>Compares the current <see cref="T:System.DateTimeOffset" /> object to a specified <see cref="T:System.DateTimeOffset" /> object and indicates whether the current object is earlier than, the same as, or later than the second <see cref="T:System.DateTimeOffset" /> object.</summary>
		/// <param name="other">An object to compare with the current <see cref="T:System.DateTimeOffset" /> object.</param>
		/// <returns>A signed integer that indicates the relationship between the current <see cref="T:System.DateTimeOffset" /> object and <paramref name="other" />, as the following table shows.  
		///   Return Value  
		///
		///   Description  
		///
		///   Less than zero  
		///
		///   The current <see cref="T:System.DateTimeOffset" /> object is earlier than <paramref name="other" />.  
		///
		///   Zero  
		///
		///   The current <see cref="T:System.DateTimeOffset" /> object is the same as <paramref name="other" />.  
		///
		///   Greater than zero.  
		///
		///   The current <see cref="T:System.DateTimeOffset" /> object is later than <paramref name="other" />.</returns>
		// Token: 0x060006E4 RID: 1764 RVA: 0x000067E0 File Offset: 0x000049E0
		[Token(Token = "0x60006E4")]
		[Address(RVA = "0xB2B0E0", Offset = "0xB2A4E0", VA = "0x10B2B0E0", Slot = "8")]
		public int CompareTo(DateTimeOffset other)
		{
			return 0;
		}

		/// <summary>Determines whether a <see cref="T:System.DateTimeOffset" /> object represents the same point in time as a specified object.</summary>
		/// <param name="obj">The object to compare to the current <see cref="T:System.DateTimeOffset" /> object.</param>
		/// <returns>
		///   <see langword="true" /> if the <paramref name="obj" /> parameter is a <see cref="T:System.DateTimeOffset" /> object and represents the same point in time as the current <see cref="T:System.DateTimeOffset" /> object; otherwise, <see langword="false" />.</returns>
		// Token: 0x060006E5 RID: 1765 RVA: 0x000067F8 File Offset: 0x000049F8
		[Token(Token = "0x60006E5")]
		[Address(RVA = "0xB2B3F0", Offset = "0xB2A7F0", VA = "0x10B2B3F0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Determines whether the current <see cref="T:System.DateTimeOffset" /> object represents the same point in time as a specified <see cref="T:System.DateTimeOffset" /> object.</summary>
		/// <param name="other">An object to compare to the current <see cref="T:System.DateTimeOffset" /> object.</param>
		/// <returns>
		///   <see langword="true" /> if both <see cref="T:System.DateTimeOffset" /> objects have the same <see cref="P:System.DateTimeOffset.UtcDateTime" /> value; otherwise, <see langword="false" />.</returns>
		// Token: 0x060006E6 RID: 1766 RVA: 0x00006810 File Offset: 0x00004A10
		[Token(Token = "0x60006E6")]
		[Address(RVA = "0xB2B330", Offset = "0xB2A730", VA = "0x10B2B330", Slot = "9")]
		public bool Equals(DateTimeOffset other)
		{
			return default(bool);
		}

		/// <summary>Runs when the deserialization of an object has been completed.</summary>
		/// <param name="sender">The object that initiated the callback. The functionality for this parameter is not currently implemented.</param>
		// Token: 0x060006E7 RID: 1767 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006E7")]
		[Address(RVA = "0xB2B960", Offset = "0xB2AD60", VA = "0x10B2B960", Slot = "7")]
		void IDeserializationCallback.OnDeserialization(object sender)
		{
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with the data required to serialize the current <see cref="T:System.DateTimeOffset" /> object.</summary>
		/// <param name="info">The object to populate with data.</param>
		/// <param name="context">The destination for this serialization (see <see cref="T:System.Runtime.Serialization.StreamingContext" />).</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> parameter is <see langword="null" />.</exception>
		// Token: 0x060006E8 RID: 1768 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006E8")]
		[Address(RVA = "0xB2BAE0", Offset = "0xB2AEE0", VA = "0x10B2BAE0", Slot = "6")]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006E9")]
		[Address(RVA = "0xB2C190", Offset = "0xB2B590", VA = "0x10B2C190")]
		private DateTimeOffset(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Returns the hash code for the current <see cref="T:System.DateTimeOffset" /> object.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x060006EA RID: 1770 RVA: 0x00006828 File Offset: 0x00004A28
		[Token(Token = "0x60006EA")]
		[Address(RVA = "0xB2B490", Offset = "0xB2A890", VA = "0x10B2B490", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Converts the specified string representation of a date and time to its <see cref="T:System.DateTimeOffset" /> equivalent using the specified culture-specific format information.</summary>
		/// <param name="input">A string that contains a date and time to convert.</param>
		/// <param name="formatProvider">An object that provides culture-specific format information about <paramref name="input" />.</param>
		/// <returns>An object that is equivalent to the date and time that is contained in <paramref name="input" />, as specified by <paramref name="formatProvider" />.</returns>
		/// <exception cref="T:System.ArgumentException">The offset is greater than 14 hours or less than -14 hours.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="input" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="input" /> does not contain a valid string representation of a date and time.  
		/// -or-  
		/// <paramref name="input" /> contains the string representation of an offset value without a date or time.</exception>
		// Token: 0x060006EB RID: 1771 RVA: 0x00006840 File Offset: 0x00004A40
		[Token(Token = "0x60006EB")]
		[Address(RVA = "0xB2B500", Offset = "0xB2A900", VA = "0x10B2B500")]
		public static DateTimeOffset Parse(string input, IFormatProvider formatProvider)
		{
			return default(DateTimeOffset);
		}

		/// <summary>Converts the specified string representation of a date and time to its <see cref="T:System.DateTimeOffset" /> equivalent using the specified culture-specific format information and formatting style.</summary>
		/// <param name="input">A string that contains a date and time to convert.</param>
		/// <param name="formatProvider">An object that provides culture-specific format information about <paramref name="input" />.</param>
		/// <param name="styles">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="input" />. A typical value to specify is <see cref="F:System.Globalization.DateTimeStyles.None" />.</param>
		/// <returns>An object that is equivalent to the date and time that is contained in <paramref name="input" /> as specified by <paramref name="formatProvider" /> and <paramref name="styles" />.</returns>
		/// <exception cref="T:System.ArgumentException">The offset is greater than 14 hours or less than -14 hours.  
		///  -or-  
		///  <paramref name="styles" /> is not a valid <see cref="T:System.Globalization.DateTimeStyles" /> value.  
		///  -or-  
		///  <paramref name="styles" /> includes an unsupported <see cref="T:System.Globalization.DateTimeStyles" /> value.  
		///  -or-  
		///  <paramref name="styles" /> includes <see cref="T:System.Globalization.DateTimeStyles" /> values that cannot be used together.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="input" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="input" /> does not contain a valid string representation of a date and time.  
		/// -or-  
		/// <paramref name="input" /> contains the string representation of an offset value without a date or time.</exception>
		// Token: 0x060006EC RID: 1772 RVA: 0x00006858 File Offset: 0x00004A58
		[Token(Token = "0x60006EC")]
		[Address(RVA = "0xB2B570", Offset = "0xB2A970", VA = "0x10B2B570")]
		public static DateTimeOffset Parse(string input, IFormatProvider formatProvider, DateTimeStyles styles)
		{
			return default(DateTimeOffset);
		}

		/// <summary>Converts the value of the current <see cref="T:System.DateTimeOffset" /> object to its equivalent string representation.</summary>
		/// <returns>A string representation of a <see cref="T:System.DateTimeOffset" /> object that includes the offset appended at the end of the string.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The date and time is outside the range of dates supported by the calendar used by the current culture.</exception>
		// Token: 0x060006ED RID: 1773 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60006ED")]
		[Address(RVA = "0xB2BC30", Offset = "0xB2B030", VA = "0x10B2BC30", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Converts the value of the current <see cref="T:System.DateTimeOffset" /> object to its equivalent string representation using the specified culture-specific formatting information.</summary>
		/// <param name="formatProvider">An object that supplies culture-specific formatting information.</param>
		/// <returns>A string representation of the value of the current <see cref="T:System.DateTimeOffset" /> object, as specified by <paramref name="formatProvider" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The date and time is outside the range of dates supported by the calendar used by <paramref name="formatProvider" />.</exception>
		// Token: 0x060006EE RID: 1774 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60006EE")]
		[Address(RVA = "0xB2BB70", Offset = "0xB2AF70", VA = "0x10B2BB70")]
		public string ToString(IFormatProvider formatProvider)
		{
			return null;
		}

		/// <summary>Converts the value of the current <see cref="T:System.DateTimeOffset" /> object to its equivalent string representation using the specified format and culture-specific format information.</summary>
		/// <param name="format">A format string.</param>
		/// <param name="formatProvider">An object that supplies culture-specific formatting information.</param>
		/// <returns>A string representation of the value of the current <see cref="T:System.DateTimeOffset" /> object, as specified by <paramref name="format" /> and <paramref name="provider" />.</returns>
		/// <exception cref="T:System.FormatException">The length of <paramref name="format" /> is one, and it is not one of the standard format specifier characters defined for <see cref="T:System.Globalization.DateTimeFormatInfo" />.  
		///  -or-  
		///  <paramref name="format" /> does not contain a valid custom format pattern.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The date and time is outside the range of dates supported by the calendar used by <paramref name="formatProvider" />.</exception>
		// Token: 0x060006EF RID: 1775 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60006EF")]
		[Address(RVA = "0xB2BCF0", Offset = "0xB2B0F0", VA = "0x10B2BCF0", Slot = "5")]
		public string ToString(string format, IFormatProvider formatProvider)
		{
			return null;
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x00006870 File Offset: 0x00004A70
		[Token(Token = "0x60006F0")]
		[Address(RVA = "0xB2BE60", Offset = "0xB2B260", VA = "0x10B2BE60")]
		private static short ValidateOffset(TimeSpan offset)
		{
			return 0;
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x00006888 File Offset: 0x00004A88
		[Token(Token = "0x60006F1")]
		[Address(RVA = "0xB2BDB0", Offset = "0xB2B1B0", VA = "0x10B2BDB0")]
		private static DateTime ValidateDate(DateTime dateTime, TimeSpan offset)
		{
			return default(DateTime);
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x000068A0 File Offset: 0x00004AA0
		[Token(Token = "0x60006F2")]
		[Address(RVA = "0xB2BF50", Offset = "0xB2B350", VA = "0x10B2BF50")]
		private static DateTimeStyles ValidateStyles(DateTimeStyles style, string parameterName)
		{
			return DateTimeStyles.None;
		}

		/// <summary>Defines an implicit conversion of a <see cref="T:System.DateTime" /> object to a <see cref="T:System.DateTimeOffset" /> object.</summary>
		/// <param name="dateTime">The object to convert.</param>
		/// <returns>The converted object.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The Coordinated Universal Time (UTC) date and time that results from applying the offset is earlier than <see cref="F:System.DateTimeOffset.MinValue" />.  
		///  -or-  
		///  The UTC date and time that results from applying the offset is later than <see cref="F:System.DateTimeOffset.MaxValue" />.</exception>
		// Token: 0x060006F3 RID: 1779 RVA: 0x000068B8 File Offset: 0x00004AB8
		[Token(Token = "0x60006F3")]
		[Address(RVA = "0xB2C990", Offset = "0xB2BD90", VA = "0x10B2C990")]
		public static implicit operator DateTimeOffset(DateTime dateTime)
		{
			return default(DateTimeOffset);
		}

		/// <summary>Determines whether two specified <see cref="T:System.DateTimeOffset" /> objects represent the same point in time.</summary>
		/// <param name="left">The first object to compare.</param>
		/// <param name="right">The second object to compare.</param>
		/// <returns>
		///   <see langword="true" /> if both <see cref="T:System.DateTimeOffset" /> objects have the same <see cref="P:System.DateTimeOffset.UtcDateTime" /> value; otherwise, <see langword="false" />.</returns>
		// Token: 0x060006F4 RID: 1780 RVA: 0x000068D0 File Offset: 0x00004AD0
		[Token(Token = "0x60006F4")]
		[Address(RVA = "0xB2C890", Offset = "0xB2BC90", VA = "0x10B2C890")]
		public static bool operator ==(DateTimeOffset left, DateTimeOffset right)
		{
			return default(bool);
		}

		/// <summary>Determines whether two specified <see cref="T:System.DateTimeOffset" /> objects refer to different points in time.</summary>
		/// <param name="left">The first object to compare.</param>
		/// <param name="right">The second object to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="left" /> and <paramref name="right" /> do not have the same <see cref="P:System.DateTimeOffset.UtcDateTime" /> value; otherwise, <see langword="false" />.</returns>
		// Token: 0x060006F5 RID: 1781 RVA: 0x000068E8 File Offset: 0x00004AE8
		[Token(Token = "0x60006F5")]
		[Address(RVA = "0xB2C9C0", Offset = "0xB2BDC0", VA = "0x10B2C9C0")]
		public static bool operator !=(DateTimeOffset left, DateTimeOffset right)
		{
			return default(bool);
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60006F6")]
		[Address(RVA = "0xB2C040", Offset = "0xB2B440", VA = "0x10B2C040")]
		static DateTimeOffset()
		{
		}

		/// <summary>Represents the earliest possible <see cref="T:System.DateTimeOffset" /> value. This field is read-only.</summary>
		// Token: 0x04000306 RID: 774
		[Token(Token = "0x4000306")]
		public static readonly DateTimeOffset MinValue;

		/// <summary>Represents the greatest possible value of <see cref="T:System.DateTimeOffset" />. This field is read-only.</summary>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <see cref="F:System.DateTime.MaxValue" /> is outside the range of the current or specified culture's default calendar.</exception>
		// Token: 0x04000307 RID: 775
		[Token(Token = "0x4000307")]
		public static readonly DateTimeOffset MaxValue;

		// Token: 0x04000308 RID: 776
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000308")]
		private DateTime m_dateTime;

		// Token: 0x04000309 RID: 777
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000309")]
		private short m_offsetMinutes;
	}
}
