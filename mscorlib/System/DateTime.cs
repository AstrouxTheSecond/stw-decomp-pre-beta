using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents an instant in time, typically expressed as a date and time of day.</summary>
	// Token: 0x020000CA RID: 202
	[Token(Token = "0x20000CA")]
	[Serializable]
	[StructLayout(3)]
	public struct DateTime : IComparable, IFormattable, IConvertible, ISerializable, IComparable<DateTime>, IEquatable<DateTime>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.DateTime" /> structure to a specified number of ticks.</summary>
		/// <param name="ticks">A date and time expressed in the number of 100-nanosecond intervals that have elapsed since January 1, 0001 at 00:00:00.000 in the Gregorian calendar.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="ticks" /> is less than <see cref="F:System.DateTime.MinValue" /> or greater than <see cref="F:System.DateTime.MaxValue" />.</exception>
		// Token: 0x06000675 RID: 1653 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000675")]
		[Address(RVA = "0x730180", Offset = "0x72F580", VA = "0x10730180")]
		public DateTime(long ticks)
		{
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000676")]
		[Address(RVA = "0x649B60", Offset = "0x648F60", VA = "0x10649B60")]
		private DateTime(ulong dateData)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.DateTime" /> structure to a specified number of ticks and to Coordinated Universal Time (UTC) or local time.</summary>
		/// <param name="ticks">A date and time expressed in the number of 100-nanosecond intervals that have elapsed since January 1, 0001 at 00:00:00.000 in the Gregorian calendar.</param>
		/// <param name="kind">One of the enumeration values that indicates whether <paramref name="ticks" /> specifies a local time, Coordinated Universal Time (UTC), or neither.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="ticks" /> is less than <see cref="F:System.DateTime.MinValue" /> or greater than <see cref="F:System.DateTime.MaxValue" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="kind" /> is not one of the <see cref="T:System.DateTimeKind" /> values.</exception>
		// Token: 0x06000677 RID: 1655 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000677")]
		[Address(RVA = "0x730210", Offset = "0x72F610", VA = "0x10730210")]
		public DateTime(long ticks, DateTimeKind kind)
		{
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000678")]
		[Address(RVA = "0x730780", Offset = "0x72FB80", VA = "0x10730780")]
		internal DateTime(long ticks, DateTimeKind kind, bool isAmbiguousDst)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.DateTime" /> structure to the specified year, month, and day.</summary>
		/// <param name="year">The year (1 through 9999).</param>
		/// <param name="month">The month (1 through 12).</param>
		/// <param name="day">The day (1 through the number of days in <paramref name="month" />).</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" /> is less than 1 or greater than 9999.  
		/// -or-  
		/// <paramref name="month" /> is less than 1 or greater than 12.  
		/// -or-  
		/// <paramref name="day" /> is less than 1 or greater than the number of days in <paramref name="month" />.</exception>
		// Token: 0x06000679 RID: 1657 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000679")]
		[Address(RVA = "0x7308F0", Offset = "0x72FCF0", VA = "0x107308F0")]
		public DateTime(int year, int month, int day)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.DateTime" /> structure to the specified year, month, day, hour, minute, and second.</summary>
		/// <param name="year">The year (1 through 9999).</param>
		/// <param name="month">The month (1 through 12).</param>
		/// <param name="day">The day (1 through the number of days in <paramref name="month" />).</param>
		/// <param name="hour">The hours (0 through 23).</param>
		/// <param name="minute">The minutes (0 through 59).</param>
		/// <param name="second">The seconds (0 through 59).</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" /> is less than 1 or greater than 9999.  
		/// -or-  
		/// <paramref name="month" /> is less than 1 or greater than 12.  
		/// -or-  
		/// <paramref name="day" /> is less than 1 or greater than the number of days in <paramref name="month" />.  
		/// -or-  
		/// <paramref name="hour" /> is less than 0 or greater than 23.  
		/// -or-  
		/// <paramref name="minute" /> is less than 0 or greater than 59.  
		/// -or-  
		/// <paramref name="second" /> is less than 0 or greater than 59.</exception>
		// Token: 0x0600067A RID: 1658 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600067A")]
		[Address(RVA = "0x730560", Offset = "0x72F960", VA = "0x10730560")]
		public DateTime(int year, int month, int day, int hour, int minute, int second)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.DateTime" /> structure to the specified year, month, day, hour, minute, second, and Coordinated Universal Time (UTC) or local time.</summary>
		/// <param name="year">The year (1 through 9999).</param>
		/// <param name="month">The month (1 through 12).</param>
		/// <param name="day">The day (1 through the number of days in <paramref name="month" />).</param>
		/// <param name="hour">The hours (0 through 23).</param>
		/// <param name="minute">The minutes (0 through 59).</param>
		/// <param name="second">The seconds (0 through 59).</param>
		/// <param name="kind">One of the enumeration values that indicates whether <paramref name="year" />, <paramref name="month" />, <paramref name="day" />, <paramref name="hour" />, <paramref name="minute" /> and <paramref name="second" /> specify a local time, Coordinated Universal Time (UTC), or neither.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" /> is less than 1 or greater than 9999.  
		/// -or-  
		/// <paramref name="month" /> is less than 1 or greater than 12.  
		/// -or-  
		/// <paramref name="day" /> is less than 1 or greater than the number of days in <paramref name="month" />.  
		/// -or-  
		/// <paramref name="hour" /> is less than 0 or greater than 23.  
		/// -or-  
		/// <paramref name="minute" /> is less than 0 or greater than 59.  
		/// -or-  
		/// <paramref name="second" /> is less than 0 or greater than 59.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="kind" /> is not one of the <see cref="T:System.DateTimeKind" /> values.</exception>
		// Token: 0x0600067B RID: 1659 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600067B")]
		[Address(RVA = "0x730820", Offset = "0x72FC20", VA = "0x10730820")]
		public DateTime(int year, int month, int day, int hour, int minute, int second, DateTimeKind kind)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.DateTime" /> structure to the specified year, month, day, hour, minute, second, and millisecond.</summary>
		/// <param name="year">The year (1 through 9999).</param>
		/// <param name="month">The month (1 through 12).</param>
		/// <param name="day">The day (1 through the number of days in <paramref name="month" />).</param>
		/// <param name="hour">The hours (0 through 23).</param>
		/// <param name="minute">The minutes (0 through 59).</param>
		/// <param name="second">The seconds (0 through 59).</param>
		/// <param name="millisecond">The milliseconds (0 through 999).</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" /> is less than 1 or greater than 9999.  
		/// -or-  
		/// <paramref name="month" /> is less than 1 or greater than 12.  
		/// -or-  
		/// <paramref name="day" /> is less than 1 or greater than the number of days in <paramref name="month" />.  
		/// -or-  
		/// <paramref name="hour" /> is less than 0 or greater than 23.  
		/// -or-  
		/// <paramref name="minute" /> is less than 0 or greater than 59.  
		/// -or-  
		/// <paramref name="second" /> is less than 0 or greater than 59.  
		/// -or-  
		/// <paramref name="millisecond" /> is less than 0 or greater than 999.</exception>
		// Token: 0x0600067C RID: 1660 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600067C")]
		[Address(RVA = "0x7305E0", Offset = "0x72F9E0", VA = "0x107305E0")]
		public DateTime(int year, int month, int day, int hour, int minute, int second, int millisecond)
		{
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600067D")]
		[Address(RVA = "0x7302E0", Offset = "0x72F6E0", VA = "0x107302E0")]
		private DateTime(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600067E RID: 1662 RVA: 0x00005F28 File Offset: 0x00004128
		[Token(Token = "0x17000096")]
		internal long InternalTicks
		{
			[Token(Token = "0x600067E")]
			[Address(RVA = "0x730A40", Offset = "0x72FE40", VA = "0x10730A40")]
			get
			{
				return 0L;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600067F RID: 1663 RVA: 0x00005F40 File Offset: 0x00004140
		[Token(Token = "0x17000097")]
		private ulong InternalKind
		{
			[Token(Token = "0x600067F")]
			[Address(RVA = "0x730A20", Offset = "0x72FE20", VA = "0x10730A20")]
			get
			{
				return 0UL;
			}
		}

		/// <summary>Returns a new <see cref="T:System.DateTime" /> that adds the value of the specified <see cref="T:System.TimeSpan" /> to the value of this instance.</summary>
		/// <param name="value">A positive or negative time interval.</param>
		/// <returns>An object whose value is the sum of the date and time represented by this instance and the time interval represented by <paramref name="value" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The resulting <see cref="T:System.DateTime" /> is less than <see cref="F:System.DateTime.MinValue" /> or greater than <see cref="F:System.DateTime.MaxValue" />.</exception>
		// Token: 0x06000680 RID: 1664 RVA: 0x00005F58 File Offset: 0x00004158
		[Token(Token = "0x6000680")]
		[Address(RVA = "0x72DE90", Offset = "0x72D290", VA = "0x1072DE90")]
		public DateTime Add(TimeSpan value)
		{
			return default(DateTime);
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x00005F70 File Offset: 0x00004170
		[Token(Token = "0x6000681")]
		[Address(RVA = "0x72DEB0", Offset = "0x72D2B0", VA = "0x1072DEB0")]
		private DateTime Add(double value, int scale)
		{
			return default(DateTime);
		}

		/// <summary>Returns a new <see cref="T:System.DateTime" /> that adds the specified number of days to the value of this instance.</summary>
		/// <param name="value">A number of whole and fractional days. The <paramref name="value" /> parameter can be negative or positive.</param>
		/// <returns>An object whose value is the sum of the date and time represented by this instance and the number of days represented by <paramref name="value" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The resulting <see cref="T:System.DateTime" /> is less than <see cref="F:System.DateTime.MinValue" /> or greater than <see cref="F:System.DateTime.MaxValue" />.</exception>
		// Token: 0x06000682 RID: 1666 RVA: 0x00005F88 File Offset: 0x00004188
		[Token(Token = "0x6000682")]
		[Address(RVA = "0x72D9D0", Offset = "0x72CDD0", VA = "0x1072D9D0")]
		public DateTime AddDays(double value)
		{
			return default(DateTime);
		}

		/// <summary>Returns a new <see cref="T:System.DateTime" /> that adds the specified number of milliseconds to the value of this instance.</summary>
		/// <param name="value">A number of whole and fractional milliseconds. The <paramref name="value" /> parameter can be negative or positive. Note that this value is rounded to the nearest integer.</param>
		/// <returns>An object whose value is the sum of the date and time represented by this instance and the number of milliseconds represented by <paramref name="value" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The resulting <see cref="T:System.DateTime" /> is less than <see cref="F:System.DateTime.MinValue" /> or greater than <see cref="F:System.DateTime.MaxValue" />.</exception>
		// Token: 0x06000683 RID: 1667 RVA: 0x00005FA0 File Offset: 0x000041A0
		[Token(Token = "0x6000683")]
		[Address(RVA = "0x72DA00", Offset = "0x72CE00", VA = "0x1072DA00")]
		public DateTime AddMilliseconds(double value)
		{
			return default(DateTime);
		}

		/// <summary>Returns a new <see cref="T:System.DateTime" /> that adds the specified number of months to the value of this instance.</summary>
		/// <param name="months">A number of months. The <paramref name="months" /> parameter can be negative or positive.</param>
		/// <returns>An object whose value is the sum of the date and time represented by this instance and <paramref name="months" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The resulting <see cref="T:System.DateTime" /> is less than <see cref="F:System.DateTime.MinValue" /> or greater than <see cref="F:System.DateTime.MaxValue" />.  
		///  -or-  
		///  <paramref name="months" /> is less than -120,000 or greater than 120,000.</exception>
		// Token: 0x06000684 RID: 1668 RVA: 0x00005FB8 File Offset: 0x000041B8
		[Token(Token = "0x6000684")]
		[Address(RVA = "0x72DA30", Offset = "0x72CE30", VA = "0x1072DA30")]
		public DateTime AddMonths(int months)
		{
			return default(DateTime);
		}

		/// <summary>Returns a new <see cref="T:System.DateTime" /> that adds the specified number of seconds to the value of this instance.</summary>
		/// <param name="value">A number of whole and fractional seconds. The <paramref name="value" /> parameter can be negative or positive.</param>
		/// <returns>An object whose value is the sum of the date and time represented by this instance and the number of seconds represented by <paramref name="value" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The resulting <see cref="T:System.DateTime" /> is less than <see cref="F:System.DateTime.MinValue" /> or greater than <see cref="F:System.DateTime.MaxValue" />.</exception>
		// Token: 0x06000685 RID: 1669 RVA: 0x00005FD0 File Offset: 0x000041D0
		[Token(Token = "0x6000685")]
		[Address(RVA = "0x72DD10", Offset = "0x72D110", VA = "0x1072DD10")]
		public DateTime AddSeconds(double value)
		{
			return default(DateTime);
		}

		/// <summary>Returns a new <see cref="T:System.DateTime" /> that adds the specified number of ticks to the value of this instance.</summary>
		/// <param name="value">A number of 100-nanosecond ticks. The <paramref name="value" /> parameter can be positive or negative.</param>
		/// <returns>An object whose value is the sum of the date and time represented by this instance and the time represented by <paramref name="value" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The resulting <see cref="T:System.DateTime" /> is less than <see cref="F:System.DateTime.MinValue" /> or greater than <see cref="F:System.DateTime.MaxValue" />.</exception>
		// Token: 0x06000686 RID: 1670 RVA: 0x00005FE8 File Offset: 0x000041E8
		[Token(Token = "0x6000686")]
		[Address(RVA = "0x72DD40", Offset = "0x72D140", VA = "0x1072DD40")]
		public DateTime AddTicks(long value)
		{
			return default(DateTime);
		}

		/// <summary>Returns a new <see cref="T:System.DateTime" /> that adds the specified number of years to the value of this instance.</summary>
		/// <param name="value">A number of years. The <paramref name="value" /> parameter can be negative or positive.</param>
		/// <returns>An object whose value is the sum of the date and time represented by this instance and the number of years represented by <paramref name="value" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="value" /> or the resulting <see cref="T:System.DateTime" /> is less than <see cref="F:System.DateTime.MinValue" /> or greater than <see cref="F:System.DateTime.MaxValue" />.</exception>
		// Token: 0x06000687 RID: 1671 RVA: 0x00006000 File Offset: 0x00004200
		[Token(Token = "0x6000687")]
		[Address(RVA = "0x72DE00", Offset = "0x72D200", VA = "0x1072DE00")]
		public DateTime AddYears(int value)
		{
			return default(DateTime);
		}

		/// <summary>Compares two instances of <see cref="T:System.DateTime" /> and returns an integer that indicates whether the first instance is earlier than, the same as, or later than the second instance.</summary>
		/// <param name="t1">The first object to compare.</param>
		/// <param name="t2">The second object to compare.</param>
		/// <returns>A signed number indicating the relative values of <paramref name="t1" /> and <paramref name="t2" />.  
		///   Value Type  
		///
		///   Condition  
		///
		///   Less than zero  
		///
		///  <paramref name="t1" /> is earlier than <paramref name="t2" />.  
		///
		///   Zero  
		///
		///  <paramref name="t1" /> is the same as <paramref name="t2" />.  
		///
		///   Greater than zero  
		///
		///  <paramref name="t1" /> is later than <paramref name="t2" />.</returns>
		// Token: 0x06000688 RID: 1672 RVA: 0x00006018 File Offset: 0x00004218
		[Token(Token = "0x6000688")]
		[Address(RVA = "0x72E150", Offset = "0x72D550", VA = "0x1072E150")]
		public static int Compare(DateTime t1, DateTime t2)
		{
			return 0;
		}

		/// <summary>Compares the value of this instance to a specified object that contains a specified <see cref="T:System.DateTime" /> value, and returns an integer that indicates whether this instance is earlier than, the same as, or later than the specified <see cref="T:System.DateTime" /> value.</summary>
		/// <param name="value">A boxed object to compare, or <see langword="null" />.</param>
		/// <returns>A signed number indicating the relative values of this instance and <paramref name="value" />.  
		///   Value  
		///
		///   Description  
		///
		///   Less than zero  
		///
		///   This instance is earlier than <paramref name="value" />.  
		///
		///   Zero  
		///
		///   This instance is the same as <paramref name="value" />.  
		///
		///   Greater than zero  
		///
		///   This instance is later than <paramref name="value" />, or <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="value" /> is not a <see cref="T:System.DateTime" />.</exception>
		// Token: 0x06000689 RID: 1673 RVA: 0x00006030 File Offset: 0x00004230
		[Token(Token = "0x6000689")]
		[Address(RVA = "0x72E080", Offset = "0x72D480", VA = "0x1072E080", Slot = "4")]
		public int CompareTo(object value)
		{
			return 0;
		}

		/// <summary>Compares the value of this instance to a specified <see cref="T:System.DateTime" /> value and returns an integer that indicates whether this instance is earlier than, the same as, or later than the specified <see cref="T:System.DateTime" /> value.</summary>
		/// <param name="value">The object to compare to the current instance.</param>
		/// <returns>A signed number indicating the relative values of this instance and the <paramref name="value" /> parameter.  
		///   Value  
		///
		///   Description  
		///
		///   Less than zero  
		///
		///   This instance is earlier than <paramref name="value" />.  
		///
		///   Zero  
		///
		///   This instance is the same as <paramref name="value" />.  
		///
		///   Greater than zero  
		///
		///   This instance is later than <paramref name="value" />.</returns>
		// Token: 0x0600068A RID: 1674 RVA: 0x00006048 File Offset: 0x00004248
		[Token(Token = "0x600068A")]
		[Address(RVA = "0x72E030", Offset = "0x72D430", VA = "0x1072E030", Slot = "24")]
		public int CompareTo(DateTime value)
		{
			return 0;
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x00006060 File Offset: 0x00004260
		[Token(Token = "0x600068B")]
		[Address(RVA = "0x72E190", Offset = "0x72D590", VA = "0x1072E190")]
		private static long DateToTicks(int year, int month, int day)
		{
			return 0L;
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x00006078 File Offset: 0x00004278
		[Token(Token = "0x600068C")]
		[Address(RVA = "0x72F950", Offset = "0x72ED50", VA = "0x1072F950")]
		private static long TimeToTicks(int hour, int minute, int second)
		{
			return 0L;
		}

		/// <summary>Returns the number of days in the specified month and year.</summary>
		/// <param name="year">The year.</param>
		/// <param name="month">The month (a number ranging from 1 to 12).</param>
		/// <returns>The number of days in <paramref name="month" /> for the specified <paramref name="year" />.  
		///  For example, if <paramref name="month" /> equals 2 for February, the return value is 28 or 29 depending upon whether <paramref name="year" /> is a leap year.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="month" /> is less than 1 or greater than 12.  
		/// -or-  
		/// <paramref name="year" /> is less than 1 or greater than 9999.</exception>
		// Token: 0x0600068D RID: 1677 RVA: 0x00006090 File Offset: 0x00004290
		[Token(Token = "0x600068D")]
		[Address(RVA = "0x72E330", Offset = "0x72D730", VA = "0x1072E330")]
		public static int DaysInMonth(int year, int month)
		{
			return 0;
		}

		/// <summary>Returns a value indicating whether this instance is equal to a specified object.</summary>
		/// <param name="value">The object to compare to this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> is an instance of <see cref="T:System.DateTime" /> and equals the value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600068E RID: 1678 RVA: 0x000060A8 File Offset: 0x000042A8
		[Token(Token = "0x600068E")]
		[Address(RVA = "0x72E490", Offset = "0x72D890", VA = "0x1072E490", Slot = "0")]
		public override bool Equals(object value)
		{
			return default(bool);
		}

		/// <summary>Returns a value indicating whether the value of this instance is equal to the value of the specified <see cref="T:System.DateTime" /> instance.</summary>
		/// <param name="value">The object to compare to this instance.</param>
		/// <returns>
		///   <see langword="true" /> if the <paramref name="value" /> parameter equals the value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600068F RID: 1679 RVA: 0x000060C0 File Offset: 0x000042C0
		[Token(Token = "0x600068F")]
		[Address(RVA = "0x72E460", Offset = "0x72D860", VA = "0x1072E460", Slot = "25")]
		public bool Equals(DateTime value)
		{
			return default(bool);
		}

		/// <summary>Deserializes a 64-bit binary value and recreates an original serialized <see cref="T:System.DateTime" /> object.</summary>
		/// <param name="dateData">A 64-bit signed integer that encodes the <see cref="P:System.DateTime.Kind" /> property in a 2-bit field and the <see cref="P:System.DateTime.Ticks" /> property in a 62-bit field.</param>
		/// <returns>An object that is equivalent to the <see cref="T:System.DateTime" /> object that was serialized by the <see cref="M:System.DateTime.ToBinary" /> method.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="dateData" /> is less than <see cref="F:System.DateTime.MinValue" /> or greater than <see cref="F:System.DateTime.MaxValue" />.</exception>
		// Token: 0x06000690 RID: 1680 RVA: 0x000060D8 File Offset: 0x000042D8
		[Token(Token = "0x6000690")]
		[Address(RVA = "0x72E5A0", Offset = "0x72D9A0", VA = "0x1072E5A0")]
		public static DateTime FromBinary(long dateData)
		{
			return default(DateTime);
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x000060F0 File Offset: 0x000042F0
		[Token(Token = "0x6000691")]
		[Address(RVA = "0x72E510", Offset = "0x72D910", VA = "0x1072E510")]
		internal static DateTime FromBinaryRaw(long dateData)
		{
			return default(DateTime);
		}

		/// <summary>Converts the specified Windows file time to an equivalent local time.</summary>
		/// <param name="fileTime">A Windows file time expressed in ticks.</param>
		/// <returns>An object that represents the local time equivalent of the date and time represented by the <paramref name="fileTime" /> parameter.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="fileTime" /> is less than 0 or represents a time greater than <see cref="F:System.DateTime.MaxValue" />.</exception>
		// Token: 0x06000692 RID: 1682 RVA: 0x00006108 File Offset: 0x00004308
		[Token(Token = "0x6000692")]
		[Address(RVA = "0x72E8B0", Offset = "0x72DCB0", VA = "0x1072E8B0")]
		public static DateTime FromFileTime(long fileTime)
		{
			return default(DateTime);
		}

		/// <summary>Converts the specified Windows file time to an equivalent UTC time.</summary>
		/// <param name="fileTime">A Windows file time expressed in ticks.</param>
		/// <returns>An object that represents the UTC time equivalent of the date and time represented by the <paramref name="fileTime" /> parameter.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="fileTime" /> is less than 0 or represents a time greater than <see cref="F:System.DateTime.MaxValue" />.</exception>
		// Token: 0x06000693 RID: 1683 RVA: 0x00006120 File Offset: 0x00004320
		[Token(Token = "0x6000693")]
		[Address(RVA = "0x72E800", Offset = "0x72DC00", VA = "0x1072E800")]
		public static DateTime FromFileTimeUtc(long fileTime)
		{
			return default(DateTime);
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with the data needed to serialize the current <see cref="T:System.DateTime" /> object.</summary>
		/// <param name="info">The object to populate with data.</param>
		/// <param name="context">The destination for this serialization. (This parameter is not used; specify <see langword="null" />.)</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		// Token: 0x06000694 RID: 1684 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000694")]
		[Address(RVA = "0x72F8C0", Offset = "0x72ECC0", VA = "0x1072F8C0", Slot = "23")]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Creates a new <see cref="T:System.DateTime" /> object that has the same number of ticks as the specified <see cref="T:System.DateTime" />, but is designated as either local time, Coordinated Universal Time (UTC), or neither, as indicated by the specified <see cref="T:System.DateTimeKind" /> value.</summary>
		/// <param name="value">A date and time.</param>
		/// <param name="kind">One of the enumeration values that indicates whether the new object represents local time, UTC, or neither.</param>
		/// <returns>A new object that has the same number of ticks as the object represented by the <paramref name="value" /> parameter and the <see cref="T:System.DateTimeKind" /> value specified by the <paramref name="kind" /> parameter.</returns>
		// Token: 0x06000695 RID: 1685 RVA: 0x00006138 File Offset: 0x00004338
		[Token(Token = "0x6000695")]
		[Address(RVA = "0x72EED0", Offset = "0x72E2D0", VA = "0x1072EED0")]
		public static DateTime SpecifyKind(DateTime value, DateTimeKind kind)
		{
			return default(DateTime);
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x00006150 File Offset: 0x00004350
		[Token(Token = "0x6000696")]
		[Address(RVA = "0x72FA00", Offset = "0x72EE00", VA = "0x1072FA00")]
		internal long ToBinaryRaw()
		{
			return 0L;
		}

		/// <summary>Gets the date component of this instance.</summary>
		/// <returns>A new object with the same date as this instance, and the time value set to 12:00:00 midnight (00:00:00).</returns>
		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000697 RID: 1687 RVA: 0x00006168 File Offset: 0x00004368
		[Token(Token = "0x17000098")]
		public DateTime Date
		{
			[Token(Token = "0x6000697")]
			[Address(RVA = "0x730950", Offset = "0x72FD50", VA = "0x10730950")]
			get
			{
				return default(DateTime);
			}
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x00006180 File Offset: 0x00004380
		[Token(Token = "0x6000698")]
		[Address(RVA = "0x72E9B0", Offset = "0x72DDB0", VA = "0x1072E9B0")]
		private int GetDatePart(int part)
		{
			return 0;
		}

		/// <summary>Gets the day of the month represented by this instance.</summary>
		/// <returns>The day component, expressed as a value between 1 and 31.</returns>
		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000699 RID: 1689 RVA: 0x00006198 File Offset: 0x00004398
		[Token(Token = "0x17000099")]
		public int Day
		{
			[Token(Token = "0x6000699")]
			[Address(RVA = "0x7309D0", Offset = "0x72FDD0", VA = "0x107309D0")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the day of the week represented by this instance.</summary>
		/// <returns>An enumerated constant that indicates the day of the week of this <see cref="T:System.DateTime" /> value.</returns>
		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600069A RID: 1690 RVA: 0x000061B0 File Offset: 0x000043B0
		[Token(Token = "0x1700009A")]
		public DayOfWeek DayOfWeek
		{
			[Token(Token = "0x600069A")]
			[Address(RVA = "0x730990", Offset = "0x72FD90", VA = "0x10730990")]
			get
			{
				return DayOfWeek.Sunday;
			}
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x0600069B RID: 1691 RVA: 0x000061C8 File Offset: 0x000043C8
		[Token(Token = "0x600069B")]
		[Address(RVA = "0x72EB60", Offset = "0x72DF60", VA = "0x1072EB60", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Gets the hour component of the date represented by this instance.</summary>
		/// <returns>The hour component, expressed as a value between 0 and 23.</returns>
		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600069C RID: 1692 RVA: 0x000061E0 File Offset: 0x000043E0
		[Token(Token = "0x1700009B")]
		public int Hour
		{
			[Token(Token = "0x600069C")]
			[Address(RVA = "0x7309F0", Offset = "0x72FDF0", VA = "0x107309F0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x000061F8 File Offset: 0x000043F8
		[Token(Token = "0x600069D")]
		[Address(RVA = "0x72EB90", Offset = "0x72DF90", VA = "0x1072EB90")]
		internal bool IsAmbiguousDaylightSavingTime()
		{
			return default(bool);
		}

		/// <summary>Gets a value that indicates whether the time represented by this instance is based on local time, Coordinated Universal Time (UTC), or neither.</summary>
		/// <returns>One of the enumeration values that indicates what the current time represents. The default is <see cref="F:System.DateTimeKind.Unspecified" />.</returns>
		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600069E RID: 1694 RVA: 0x00006210 File Offset: 0x00004410
		[Token(Token = "0x1700009C")]
		public DateTimeKind Kind
		{
			[Token(Token = "0x600069E")]
			[Address(RVA = "0x730A60", Offset = "0x72FE60", VA = "0x10730A60")]
			get
			{
				return DateTimeKind.Unspecified;
			}
		}

		/// <summary>Gets the milliseconds component of the date represented by this instance.</summary>
		/// <returns>The milliseconds component, expressed as a value between 0 and 999.</returns>
		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600069F RID: 1695 RVA: 0x00006228 File Offset: 0x00004428
		[Token(Token = "0x1700009D")]
		public int Millisecond
		{
			[Token(Token = "0x600069F")]
			[Address(RVA = "0x730A90", Offset = "0x72FE90", VA = "0x10730A90")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the minute component of the date represented by this instance.</summary>
		/// <returns>The minute component, expressed as a value between 0 and 59.</returns>
		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060006A0 RID: 1696 RVA: 0x00006240 File Offset: 0x00004440
		[Token(Token = "0x1700009E")]
		public int Minute
		{
			[Token(Token = "0x60006A0")]
			[Address(RVA = "0x730B20", Offset = "0x72FF20", VA = "0x10730B20")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the month component of the date represented by this instance.</summary>
		/// <returns>The month component, expressed as a value between 1 and 12.</returns>
		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060006A1 RID: 1697 RVA: 0x00006258 File Offset: 0x00004458
		[Token(Token = "0x1700009F")]
		public int Month
		{
			[Token(Token = "0x60006A1")]
			[Address(RVA = "0x730BB0", Offset = "0x72FFB0", VA = "0x10730BB0")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets a <see cref="T:System.DateTime" /> object that is set to the current date and time on this computer, expressed as the local time.</summary>
		/// <returns>An object whose value is the current local date and time.</returns>
		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060006A2 RID: 1698 RVA: 0x00006270 File Offset: 0x00004470
		[Token(Token = "0x170000A0")]
		public static DateTime Now
		{
			[Token(Token = "0x60006A2")]
			[Address(RVA = "0x730BD0", Offset = "0x72FFD0", VA = "0x10730BD0")]
			get
			{
				return default(DateTime);
			}
		}

		/// <summary>Gets a <see cref="T:System.DateTime" /> object that is set to the current date and time on this computer, expressed as the Coordinated Universal Time (UTC).</summary>
		/// <returns>An object whose value is the current UTC date and time.</returns>
		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060006A3 RID: 1699 RVA: 0x00006288 File Offset: 0x00004488
		[Token(Token = "0x170000A1")]
		public static DateTime UtcNow
		{
			[Token(Token = "0x60006A3")]
			[Address(RVA = "0x730DD0", Offset = "0x7301D0", VA = "0x10730DD0")]
			get
			{
				return default(DateTime);
			}
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x000062A0 File Offset: 0x000044A0
		[Token(Token = "0x60006A4")]
		[Address(RVA = "0x72EB80", Offset = "0x72DF80", VA = "0x1072EB80")]
		internal static long GetSystemTimeAsFileTime()
		{
			return 0L;
		}

		/// <summary>Gets the seconds component of the date represented by this instance.</summary>
		/// <returns>The seconds component, expressed as a value between 0 and 59.</returns>
		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060006A5 RID: 1701 RVA: 0x000062B8 File Offset: 0x000044B8
		[Token(Token = "0x170000A2")]
		public int Second
		{
			[Token(Token = "0x60006A5")]
			[Address(RVA = "0x730D10", Offset = "0x730110", VA = "0x10730D10")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the number of ticks that represent the date and time of this instance.</summary>
		/// <returns>The number of ticks that represent the date and time of this instance. The value is between <see langword="DateTime.MinValue.Ticks" /> and <see langword="DateTime.MaxValue.Ticks" />.</returns>
		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060006A6 RID: 1702 RVA: 0x000062D0 File Offset: 0x000044D0
		[Token(Token = "0x170000A3")]
		public long Ticks
		{
			[Token(Token = "0x60006A6")]
			[Address(RVA = "0x730A40", Offset = "0x72FE40", VA = "0x10730A40")]
			get
			{
				return 0L;
			}
		}

		/// <summary>Gets the time of day for this instance.</summary>
		/// <returns>A time interval that represents the fraction of the day that has elapsed since midnight.</returns>
		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060006A7 RID: 1703 RVA: 0x000062E8 File Offset: 0x000044E8
		[Token(Token = "0x170000A4")]
		public TimeSpan TimeOfDay
		{
			[Token(Token = "0x60006A7")]
			[Address(RVA = "0x730DA0", Offset = "0x7301A0", VA = "0x10730DA0")]
			get
			{
				return default(TimeSpan);
			}
		}

		/// <summary>Gets the year component of the date represented by this instance.</summary>
		/// <returns>The year, between 1 and 9999.</returns>
		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060006A8 RID: 1704 RVA: 0x00006300 File Offset: 0x00004500
		[Token(Token = "0x170000A5")]
		public int Year
		{
			[Token(Token = "0x60006A8")]
			[Address(RVA = "0x730E30", Offset = "0x730230", VA = "0x10730E30")]
			get
			{
				return 0;
			}
		}

		/// <summary>Returns an indication whether the specified year is a leap year.</summary>
		/// <param name="year">A 4-digit year.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="year" /> is a leap year; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" /> is less than 1 or greater than 9999.</exception>
		// Token: 0x060006A9 RID: 1705 RVA: 0x00006318 File Offset: 0x00004518
		[Token(Token = "0x60006A9")]
		[Address(RVA = "0x72EBB0", Offset = "0x72DFB0", VA = "0x1072EBB0")]
		public static bool IsLeapYear(int year)
		{
			return default(bool);
		}

		/// <summary>Converts the string representation of a date and time to its <see cref="T:System.DateTime" /> equivalent by using culture-specific format information.</summary>
		/// <param name="s">A string that contains a date and time to convert. See The string to parse for more information.</param>
		/// <param name="provider">An object that supplies culture-specific format information about <paramref name="s" />.  See Parsing and cultural conventions</param>
		/// <returns>An object that is equivalent to the date and time contained in <paramref name="s" /> as specified by <paramref name="provider" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="s" /> does not contain a valid string representation of a date and time.</exception>
		// Token: 0x060006AA RID: 1706 RVA: 0x00006330 File Offset: 0x00004530
		[Token(Token = "0x60006AA")]
		[Address(RVA = "0x72EE50", Offset = "0x72E250", VA = "0x1072EE50")]
		public static DateTime Parse(string s, IFormatProvider provider)
		{
			return default(DateTime);
		}

		/// <summary>Converts the specified string representation of a date and time to its <see cref="T:System.DateTime" /> equivalent using the specified format and culture-specific format information. The format of the string representation must match the specified format exactly.</summary>
		/// <param name="s">A string that contains a date and time to convert.</param>
		/// <param name="format">A format specifier that defines the required format of <paramref name="s" />. For more information, see the Remarks section.</param>
		/// <param name="provider">An object that supplies culture-specific format information about <paramref name="s" />.</param>
		/// <returns>An object that is equivalent to the date and time contained in <paramref name="s" />, as specified by <paramref name="format" /> and <paramref name="provider" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> or <paramref name="format" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="s" /> or <paramref name="format" /> is an empty string.  
		/// -or-  
		/// <paramref name="s" /> does not contain a date and time that corresponds to the pattern specified in <paramref name="format" />.  
		/// -or-  
		/// The hour component and the AM/PM designator in <paramref name="s" /> do not agree.</exception>
		// Token: 0x060006AB RID: 1707 RVA: 0x00006348 File Offset: 0x00004548
		[Token(Token = "0x60006AB")]
		[Address(RVA = "0x72EC80", Offset = "0x72E080", VA = "0x1072EC80")]
		public static DateTime ParseExact(string s, string format, IFormatProvider provider)
		{
			return default(DateTime);
		}

		/// <summary>Converts the specified string representation of a date and time to its <see cref="T:System.DateTime" /> equivalent using the specified format, culture-specific format information, and style. The format of the string representation must match the specified format exactly or an exception is thrown.</summary>
		/// <param name="s">A string containing a date and time to convert.</param>
		/// <param name="format">A format specifier that defines the required format of <paramref name="s" />. For more information, see the Remarks section.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="s" />.</param>
		/// <param name="style">A bitwise combination of the enumeration values that provides additional information about <paramref name="s" />, about style elements that may be present in <paramref name="s" />, or about the conversion from <paramref name="s" /> to a <see cref="T:System.DateTime" /> value. A typical value to specify is <see cref="F:System.Globalization.DateTimeStyles.None" />.</param>
		/// <returns>An object that is equivalent to the date and time contained in <paramref name="s" />, as specified by <paramref name="format" />, <paramref name="provider" />, and <paramref name="style" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> or <paramref name="format" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="s" /> or <paramref name="format" /> is an empty string.  
		/// -or-  
		/// <paramref name="s" /> does not contain a date and time that corresponds to the pattern specified in <paramref name="format" />.  
		/// -or-  
		/// The hour component and the AM/PM designator in <paramref name="s" /> do not agree.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="style" /> contains an invalid combination of <see cref="T:System.Globalization.DateTimeStyles" /> values. For example, both <see cref="F:System.Globalization.DateTimeStyles.AssumeLocal" /> and <see cref="F:System.Globalization.DateTimeStyles.AssumeUniversal" />.</exception>
		// Token: 0x060006AC RID: 1708 RVA: 0x00006360 File Offset: 0x00004560
		[Token(Token = "0x60006AC")]
		[Address(RVA = "0x72EDB0", Offset = "0x72E1B0", VA = "0x1072EDB0")]
		public static DateTime ParseExact(string s, string format, IFormatProvider provider, DateTimeStyles style)
		{
			return default(DateTime);
		}

		/// <summary>Converts the specified string representation of a date and time to its <see cref="T:System.DateTime" /> equivalent using the specified array of formats, culture-specific format information, and style. The format of the string representation must match at least one of the specified formats exactly or an exception is thrown.</summary>
		/// <param name="s">A string that contains a date and time to convert.</param>
		/// <param name="formats">An array of allowable formats of <paramref name="s" />. For more information, see the Remarks section.</param>
		/// <param name="provider">An object that supplies culture-specific format information about <paramref name="s" />.</param>
		/// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="s" />. A typical value to specify is <see cref="F:System.Globalization.DateTimeStyles.None" />.</param>
		/// <returns>An object that is equivalent to the date and time contained in <paramref name="s" />, as specified by <paramref name="formats" />, <paramref name="provider" />, and <paramref name="style" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> or <paramref name="formats" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="s" /> is an empty string.  
		/// -or-  
		/// an element of <paramref name="formats" /> is an empty string.  
		/// -or-  
		/// <paramref name="s" /> does not contain a date and time that corresponds to any element of <paramref name="formats" />.  
		/// -or-  
		/// The hour component and the AM/PM designator in <paramref name="s" /> do not agree.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="style" /> contains an invalid combination of <see cref="T:System.Globalization.DateTimeStyles" /> values. For example, both <see cref="F:System.Globalization.DateTimeStyles.AssumeLocal" /> and <see cref="F:System.Globalization.DateTimeStyles.AssumeUniversal" />.</exception>
		// Token: 0x060006AD RID: 1709 RVA: 0x00006378 File Offset: 0x00004578
		[Token(Token = "0x60006AD")]
		[Address(RVA = "0x72ED10", Offset = "0x72E110", VA = "0x1072ED10")]
		public static DateTime ParseExact(string s, string[] formats, IFormatProvider provider, DateTimeStyles style)
		{
			return default(DateTime);
		}

		/// <summary>Subtracts the specified date and time from this instance.</summary>
		/// <param name="value">The date and time value to subtract.</param>
		/// <returns>A time interval that is equal to the date and time represented by this instance minus the date and time represented by <paramref name="value" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The result is less than <see cref="F:System.DateTime.MinValue" /> or greater than <see cref="F:System.DateTime.MaxValue" />.</exception>
		// Token: 0x060006AE RID: 1710 RVA: 0x00006390 File Offset: 0x00004590
		[Token(Token = "0x60006AE")]
		[Address(RVA = "0x72EF10", Offset = "0x72E310", VA = "0x1072EF10")]
		public TimeSpan Subtract(DateTime value)
		{
			return default(TimeSpan);
		}

		/// <summary>Converts the value of the current <see cref="T:System.DateTime" /> object to a Windows file time.</summary>
		/// <returns>The value of the current <see cref="T:System.DateTime" /> object expressed as a Windows file time.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The resulting file time would represent a date and time before 12:00 midnight January 1, 1601 C.E. UTC.</exception>
		// Token: 0x060006AF RID: 1711 RVA: 0x000063A8 File Offset: 0x000045A8
		[Token(Token = "0x60006AF")]
		[Address(RVA = "0x72FA10", Offset = "0x72EE10", VA = "0x1072FA10")]
		public long ToFileTimeUtc()
		{
			return 0L;
		}

		/// <summary>Converts the value of the current <see cref="T:System.DateTime" /> object to local time.</summary>
		/// <returns>An object whose <see cref="P:System.DateTime.Kind" /> property is <see cref="F:System.DateTimeKind.Local" />, and whose value is the local time equivalent to the value of the current <see cref="T:System.DateTime" /> object, or <see cref="F:System.DateTime.MaxValue" /> if the converted value is too large to be represented by a <see cref="T:System.DateTime" /> object, or <see cref="F:System.DateTime.MinValue" /> if the converted value is too small to be represented as a <see cref="T:System.DateTime" /> object.</returns>
		// Token: 0x060006B0 RID: 1712 RVA: 0x000063C0 File Offset: 0x000045C0
		[Token(Token = "0x60006B0")]
		[Address(RVA = "0x72FAB0", Offset = "0x72EEB0", VA = "0x1072FAB0")]
		public DateTime ToLocalTime()
		{
			return default(DateTime);
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x000063D8 File Offset: 0x000045D8
		[Token(Token = "0x60006B1")]
		[Address(RVA = "0x72FAD0", Offset = "0x72EED0", VA = "0x1072FAD0")]
		internal DateTime ToLocalTime(bool throwOnOverflow)
		{
			return default(DateTime);
		}

		/// <summary>Converts the value of the current <see cref="T:System.DateTime" /> object to its equivalent string representation using the formatting conventions of the current culture.</summary>
		/// <returns>A string representation of the value of the current <see cref="T:System.DateTime" /> object.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The date and time is outside the range of dates supported by the calendar used by the current culture.</exception>
		// Token: 0x060006B2 RID: 1714 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60006B2")]
		[Address(RVA = "0x72FD40", Offset = "0x72F140", VA = "0x1072FD40", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Converts the value of the current <see cref="T:System.DateTime" /> object to its equivalent string representation using the specified culture-specific format information.</summary>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>A string representation of value of the current <see cref="T:System.DateTime" /> object as specified by <paramref name="provider" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The date and time is outside the range of dates supported by the calendar used by <paramref name="provider" />.</exception>
		// Token: 0x060006B3 RID: 1715 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60006B3")]
		[Address(RVA = "0x72FC20", Offset = "0x72F020", VA = "0x1072FC20", Slot = "21")]
		public string ToString(IFormatProvider provider)
		{
			return null;
		}

		/// <summary>Converts the value of the current <see cref="T:System.DateTime" /> object to its equivalent string representation using the specified format and culture-specific format information.</summary>
		/// <param name="format">A standard or custom date and time format string.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>A string representation of value of the current <see cref="T:System.DateTime" /> object as specified by <paramref name="format" /> and <paramref name="provider" />.</returns>
		/// <exception cref="T:System.FormatException">The length of <paramref name="format" /> is 1, and it is not one of the format specifier characters defined for <see cref="T:System.Globalization.DateTimeFormatInfo" />.  
		///  -or-  
		///  <paramref name="format" /> does not contain a valid custom format pattern.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The date and time is outside the range of dates supported by the calendar used by <paramref name="provider" />.</exception>
		// Token: 0x060006B4 RID: 1716 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60006B4")]
		[Address(RVA = "0x72FCB0", Offset = "0x72F0B0", VA = "0x1072FCB0", Slot = "5")]
		public string ToString(string format, IFormatProvider provider)
		{
			return null;
		}

		/// <summary>Converts the value of the current <see cref="T:System.DateTime" /> object to Coordinated Universal Time (UTC).</summary>
		/// <returns>An object whose <see cref="P:System.DateTime.Kind" /> property is <see cref="F:System.DateTimeKind.Utc" />, and whose value is the UTC equivalent to the value of the current <see cref="T:System.DateTime" /> object, or <see cref="F:System.DateTime.MaxValue" /> if the converted value is too large to be represented by a <see cref="T:System.DateTime" /> object, or <see cref="F:System.DateTime.MinValue" /> if the converted value is too small to be represented by a <see cref="T:System.DateTime" /> object.</returns>
		// Token: 0x060006B5 RID: 1717 RVA: 0x000063F0 File Offset: 0x000045F0
		[Token(Token = "0x60006B5")]
		[Address(RVA = "0x72FDD0", Offset = "0x72F1D0", VA = "0x1072FDD0")]
		public DateTime ToUniversalTime()
		{
			return default(DateTime);
		}

		/// <summary>Converts the specified string representation of a date and time to its <see cref="T:System.DateTime" /> equivalent using the specified culture-specific format information and formatting style, and returns a value that indicates whether the conversion succeeded.</summary>
		/// <param name="s">A string containing a date and time to convert.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="s" />.</param>
		/// <param name="styles">A bitwise combination of enumeration values that defines how to interpret the parsed date in relation to the current time zone or the current date. A typical value to specify is <see cref="F:System.Globalization.DateTimeStyles.None" />.</param>
		/// <param name="result">When this method returns, contains the <see cref="T:System.DateTime" /> value equivalent to the date and time contained in <paramref name="s" />, if the conversion succeeded, or <see cref="F:System.DateTime.MinValue" /> if the conversion failed. The conversion fails if the <paramref name="s" /> parameter is <see langword="null" />, is an empty string (""), or does not contain a valid string representation of a date and time. This parameter is passed uninitialized.</param>
		/// <returns>
		///   <see langword="true" /> if the <paramref name="s" /> parameter was converted successfully; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="styles" /> is not a valid <see cref="T:System.Globalization.DateTimeStyles" /> value.  
		/// -or-  
		/// <paramref name="styles" /> contains an invalid combination of <see cref="T:System.Globalization.DateTimeStyles" /> values (for example, both <see cref="F:System.Globalization.DateTimeStyles.AssumeLocal" /> and <see cref="F:System.Globalization.DateTimeStyles.AssumeUniversal" />).</exception>
		/// <exception cref="T:System.NotSupportedException">
		///   <paramref name="provider" /> is a neutral culture and cannot be used in a parsing operation.</exception>
		// Token: 0x060006B6 RID: 1718 RVA: 0x00006408 File Offset: 0x00004608
		[Token(Token = "0x60006B6")]
		[Address(RVA = "0x730000", Offset = "0x72F400", VA = "0x10730000")]
		public static bool TryParse(string s, IFormatProvider provider, DateTimeStyles styles, out DateTime result)
		{
			return default(bool);
		}

		/// <summary>Adds a specified time interval to a specified date and time, yielding a new date and time.</summary>
		/// <param name="d">The date and time value to add.</param>
		/// <param name="t">The time interval to add.</param>
		/// <returns>An object that is the sum of the values of <paramref name="d" /> and <paramref name="t" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The resulting <see cref="T:System.DateTime" /> is less than <see cref="F:System.DateTime.MinValue" /> or greater than <see cref="F:System.DateTime.MaxValue" />.</exception>
		// Token: 0x060006B7 RID: 1719 RVA: 0x00006420 File Offset: 0x00004620
		[Token(Token = "0x60006B7")]
		[Address(RVA = "0x730E50", Offset = "0x730250", VA = "0x10730E50")]
		public static DateTime operator +(DateTime d, TimeSpan t)
		{
			return default(DateTime);
		}

		/// <summary>Subtracts a specified time interval from a specified date and time and returns a new date and time.</summary>
		/// <param name="d">The date and time value to subtract from.</param>
		/// <param name="t">The time interval to subtract.</param>
		/// <returns>An object whose value is the value of <paramref name="d" /> minus the value of <paramref name="t" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The resulting <see cref="T:System.DateTime" /> is less than <see cref="F:System.DateTime.MinValue" /> or greater than <see cref="F:System.DateTime.MaxValue" />.</exception>
		// Token: 0x060006B8 RID: 1720 RVA: 0x00006438 File Offset: 0x00004638
		[Token(Token = "0x60006B8")]
		[Address(RVA = "0x731010", Offset = "0x730410", VA = "0x10731010")]
		public static DateTime operator -(DateTime d, TimeSpan t)
		{
			return default(DateTime);
		}

		/// <summary>Subtracts a specified date and time from another specified date and time and returns a time interval.</summary>
		/// <param name="d1">The date and time value to subtract from (the minuend).</param>
		/// <param name="d2">The date and time value to subtract (the subtrahend).</param>
		/// <returns>The time interval between <paramref name="d1" /> and <paramref name="d2" />; that is, <paramref name="d1" /> minus <paramref name="d2" />.</returns>
		// Token: 0x060006B9 RID: 1721 RVA: 0x00006450 File Offset: 0x00004650
		[Token(Token = "0x60006B9")]
		[Address(RVA = "0x7310C0", Offset = "0x7304C0", VA = "0x107310C0")]
		public static TimeSpan operator -(DateTime d1, DateTime d2)
		{
			return default(TimeSpan);
		}

		/// <summary>Determines whether two specified instances of <see cref="T:System.DateTime" /> are equal.</summary>
		/// <param name="d1">The first object to compare.</param>
		/// <param name="d2">The second object to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="d1" /> and <paramref name="d2" /> represent the same date and time; otherwise, <see langword="false" />.</returns>
		// Token: 0x060006BA RID: 1722 RVA: 0x00006468 File Offset: 0x00004668
		[Token(Token = "0x60006BA")]
		[Address(RVA = "0x730F10", Offset = "0x730310", VA = "0x10730F10")]
		public static bool operator ==(DateTime d1, DateTime d2)
		{
			return default(bool);
		}

		/// <summary>Determines whether two specified instances of <see cref="T:System.DateTime" /> are not equal.</summary>
		/// <param name="d1">The first object to compare.</param>
		/// <param name="d2">The second object to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="d1" /> and <paramref name="d2" /> do not represent the same date and time; otherwise, <see langword="false" />.</returns>
		// Token: 0x060006BB RID: 1723 RVA: 0x00006480 File Offset: 0x00004680
		[Token(Token = "0x60006BB")]
		[Address(RVA = "0x730F90", Offset = "0x730390", VA = "0x10730F90")]
		public static bool operator !=(DateTime d1, DateTime d2)
		{
			return default(bool);
		}

		/// <summary>Determines whether one specified <see cref="T:System.DateTime" /> is earlier than another specified <see cref="T:System.DateTime" />.</summary>
		/// <param name="t1">The first object to compare.</param>
		/// <param name="t2">The second object to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="t1" /> is earlier than <paramref name="t2" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x060006BC RID: 1724 RVA: 0x00006498 File Offset: 0x00004698
		[Token(Token = "0x60006BC")]
		[Address(RVA = "0x730FE0", Offset = "0x7303E0", VA = "0x10730FE0")]
		public static bool operator <(DateTime t1, DateTime t2)
		{
			return default(bool);
		}

		/// <summary>Determines whether one specified <see cref="T:System.DateTime" /> represents a date and time that is the same as or earlier than another specified <see cref="T:System.DateTime" />.</summary>
		/// <param name="t1">The first object to compare.</param>
		/// <param name="t2">The second object to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="t1" /> is the same as or earlier than <paramref name="t2" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x060006BD RID: 1725 RVA: 0x000064B0 File Offset: 0x000046B0
		[Token(Token = "0x60006BD")]
		[Address(RVA = "0x730FB0", Offset = "0x7303B0", VA = "0x10730FB0")]
		public static bool operator <=(DateTime t1, DateTime t2)
		{
			return default(bool);
		}

		/// <summary>Determines whether one specified <see cref="T:System.DateTime" /> is later than another specified <see cref="T:System.DateTime" />.</summary>
		/// <param name="t1">The first object to compare.</param>
		/// <param name="t2">The second object to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="t1" /> is later than <paramref name="t2" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x060006BE RID: 1726 RVA: 0x000064C8 File Offset: 0x000046C8
		[Token(Token = "0x60006BE")]
		[Address(RVA = "0x730F60", Offset = "0x730360", VA = "0x10730F60")]
		public static bool operator >(DateTime t1, DateTime t2)
		{
			return default(bool);
		}

		/// <summary>Determines whether one specified <see cref="T:System.DateTime" /> represents a date and time that is the same as or later than another specified <see cref="T:System.DateTime" />.</summary>
		/// <param name="t1">The first object to compare.</param>
		/// <param name="t2">The second object to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="t1" /> is the same as or later than <paramref name="t2" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x060006BF RID: 1727 RVA: 0x000064E0 File Offset: 0x000046E0
		[Token(Token = "0x60006BF")]
		[Address(RVA = "0x730F30", Offset = "0x730330", VA = "0x10730F30")]
		public static bool operator >=(DateTime t1, DateTime t2)
		{
			return default(bool);
		}

		/// <summary>Returns the <see cref="T:System.TypeCode" /> for value type <see cref="T:System.DateTime" />.</summary>
		/// <returns>The enumerated constant, <see cref="F:System.TypeCode.DateTime" />.</returns>
		// Token: 0x060006C0 RID: 1728 RVA: 0x000064F8 File Offset: 0x000046F8
		[Token(Token = "0x60006C0")]
		[Address(RVA = "0x695FD0", Offset = "0x6953D0", VA = "0x10695FD0", Slot = "6")]
		public TypeCode GetTypeCode()
		{
			return TypeCode.Empty;
		}

		/// <summary>This conversion is not supported. Attempting to use this method throws an <see cref="T:System.InvalidCastException" />.</summary>
		/// <param name="provider">An object that implements the <see cref="T:System.IFormatProvider" /> interface. (This parameter is not used; specify <see langword="null" />.)</param>
		/// <returns>The return value for this member is not used.</returns>
		/// <exception cref="T:System.InvalidCastException">In all cases.</exception>
		// Token: 0x060006C1 RID: 1729 RVA: 0x00006510 File Offset: 0x00004710
		[Token(Token = "0x60006C1")]
		[Address(RVA = "0x72EF40", Offset = "0x72E340", VA = "0x1072EF40", Slot = "7")]
		bool IConvertible.ToBoolean(IFormatProvider provider)
		{
			return default(bool);
		}

		/// <summary>This conversion is not supported. Attempting to use this method throws an <see cref="T:System.InvalidCastException" />.</summary>
		/// <param name="provider">An object that implements the <see cref="T:System.IFormatProvider" /> interface. (This parameter is not used; specify <see langword="null" />.)</param>
		/// <returns>The return value for this member is not used.</returns>
		/// <exception cref="T:System.InvalidCastException">In all cases.</exception>
		// Token: 0x060006C2 RID: 1730 RVA: 0x00006528 File Offset: 0x00004728
		[Token(Token = "0x60006C2")]
		[Address(RVA = "0x72F0B0", Offset = "0x72E4B0", VA = "0x1072F0B0", Slot = "8")]
		char IConvertible.ToChar(IFormatProvider provider)
		{
			return '\0';
		}

		/// <summary>This conversion is not supported. Attempting to use this method throws an <see cref="T:System.InvalidCastException" />.</summary>
		/// <param name="provider">An object that implements the <see cref="T:System.IFormatProvider" /> interface. (This parameter is not used; specify <see langword="null" />.)</param>
		/// <returns>The return value for this member is not used.</returns>
		/// <exception cref="T:System.InvalidCastException">In all cases.</exception>
		// Token: 0x060006C3 RID: 1731 RVA: 0x00006540 File Offset: 0x00004740
		[Token(Token = "0x60006C3")]
		[Address(RVA = "0x72F4D0", Offset = "0x72E8D0", VA = "0x1072F4D0", Slot = "9")]
		sbyte IConvertible.ToSByte(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>This conversion is not supported. Attempting to use this method throws an <see cref="T:System.InvalidCastException" />.</summary>
		/// <param name="provider">An object that implements the <see cref="T:System.IFormatProvider" /> interface. (This parameter is not used; specify <see langword="null" />.)</param>
		/// <returns>The return value for this member is not used.</returns>
		/// <exception cref="T:System.InvalidCastException">In all cases.</exception>
		// Token: 0x060006C4 RID: 1732 RVA: 0x00006558 File Offset: 0x00004758
		[Token(Token = "0x60006C4")]
		[Address(RVA = "0x72F000", Offset = "0x72E400", VA = "0x1072F000", Slot = "10")]
		byte IConvertible.ToByte(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>This conversion is not supported. Attempting to use this method throws an <see cref="T:System.InvalidCastException" />.</summary>
		/// <param name="provider">An object that implements the <see cref="T:System.IFormatProvider" /> interface. (This parameter is not used; specify <see langword="null" />.)</param>
		/// <returns>The return value for this member is not used.</returns>
		/// <exception cref="T:System.InvalidCastException">In all cases.</exception>
		// Token: 0x060006C5 RID: 1733 RVA: 0x00006570 File Offset: 0x00004770
		[Token(Token = "0x60006C5")]
		[Address(RVA = "0x72F2C0", Offset = "0x72E6C0", VA = "0x1072F2C0", Slot = "11")]
		short IConvertible.ToInt16(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>This conversion is not supported. Attempting to use this method throws an <see cref="T:System.InvalidCastException" />.</summary>
		/// <param name="provider">An object that implements the <see cref="T:System.IFormatProvider" /> interface. (This parameter is not used; specify <see langword="null" />.)</param>
		/// <returns>The return value for this member is not used.</returns>
		/// <exception cref="T:System.InvalidCastException">In all cases.</exception>
		// Token: 0x060006C6 RID: 1734 RVA: 0x00006588 File Offset: 0x00004788
		[Token(Token = "0x60006C6")]
		[Address(RVA = "0x72F6B0", Offset = "0x72EAB0", VA = "0x1072F6B0", Slot = "12")]
		ushort IConvertible.ToUInt16(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>This conversion is not supported. Attempting to use this method throws an <see cref="T:System.InvalidCastException" />.</summary>
		/// <param name="provider">An object that implements the <see cref="T:System.IFormatProvider" /> interface. (This parameter is not used; specify <see langword="null" />.)</param>
		/// <returns>The return value for this member is not used.</returns>
		/// <exception cref="T:System.InvalidCastException">In all cases.</exception>
		// Token: 0x060006C7 RID: 1735 RVA: 0x000065A0 File Offset: 0x000047A0
		[Token(Token = "0x60006C7")]
		[Address(RVA = "0x72F370", Offset = "0x72E770", VA = "0x1072F370", Slot = "13")]
		int IConvertible.ToInt32(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>This conversion is not supported. Attempting to use this method throws an <see cref="T:System.InvalidCastException" />.</summary>
		/// <param name="provider">An object that implements the <see cref="T:System.IFormatProvider" /> interface. (This parameter is not used; specify <see langword="null" />.)</param>
		/// <returns>The return value for this member is not used.</returns>
		/// <exception cref="T:System.InvalidCastException">In all cases.</exception>
		// Token: 0x060006C8 RID: 1736 RVA: 0x000065B8 File Offset: 0x000047B8
		[Token(Token = "0x60006C8")]
		[Address(RVA = "0x72F760", Offset = "0x72EB60", VA = "0x1072F760", Slot = "14")]
		uint IConvertible.ToUInt32(IFormatProvider provider)
		{
			return 0U;
		}

		/// <summary>This conversion is not supported. Attempting to use this method throws an <see cref="T:System.InvalidCastException" />.</summary>
		/// <param name="provider">An object that implements the <see cref="T:System.IFormatProvider" /> interface. (This parameter is not used; specify <see langword="null" />.)</param>
		/// <returns>The return value for this member is not used.</returns>
		/// <exception cref="T:System.InvalidCastException">In all cases.</exception>
		// Token: 0x060006C9 RID: 1737 RVA: 0x000065D0 File Offset: 0x000047D0
		[Token(Token = "0x60006C9")]
		[Address(RVA = "0x72F420", Offset = "0x72E820", VA = "0x1072F420", Slot = "15")]
		long IConvertible.ToInt64(IFormatProvider provider)
		{
			return 0L;
		}

		/// <summary>This conversion is not supported. Attempting to use this method throws an <see cref="T:System.InvalidCastException" />.</summary>
		/// <param name="provider">An object that implements the <see cref="T:System.IFormatProvider" /> interface. (This parameter is not used; specify <see langword="null" />.)</param>
		/// <returns>The return value for this member is not used.</returns>
		/// <exception cref="T:System.InvalidCastException">In all cases.</exception>
		// Token: 0x060006CA RID: 1738 RVA: 0x000065E8 File Offset: 0x000047E8
		[Token(Token = "0x60006CA")]
		[Address(RVA = "0x72F810", Offset = "0x72EC10", VA = "0x1072F810", Slot = "16")]
		ulong IConvertible.ToUInt64(IFormatProvider provider)
		{
			return 0UL;
		}

		/// <summary>This conversion is not supported. Attempting to use this method throws an <see cref="T:System.InvalidCastException" />.</summary>
		/// <param name="provider">An object that implements the <see cref="T:System.IFormatProvider" /> interface. (This parameter is not used; specify <see langword="null" />.)</param>
		/// <returns>The return value for this member is not used.</returns>
		/// <exception cref="T:System.InvalidCastException">In all cases.</exception>
		// Token: 0x060006CB RID: 1739 RVA: 0x00006600 File Offset: 0x00004800
		[Token(Token = "0x60006CB")]
		[Address(RVA = "0x72F580", Offset = "0x72E980", VA = "0x1072F580", Slot = "17")]
		float IConvertible.ToSingle(IFormatProvider provider)
		{
			return 0f;
		}

		/// <summary>This conversion is not supported. Attempting to use this method throws an <see cref="T:System.InvalidCastException" />.</summary>
		/// <param name="provider">An object that implements the <see cref="T:System.IFormatProvider" /> interface. (This parameter is not used; specify <see langword="null" />.)</param>
		/// <returns>The return value for this member is not used.</returns>
		/// <exception cref="T:System.InvalidCastException">In all cases.</exception>
		// Token: 0x060006CC RID: 1740 RVA: 0x00006618 File Offset: 0x00004818
		[Token(Token = "0x60006CC")]
		[Address(RVA = "0x72F210", Offset = "0x72E610", VA = "0x1072F210", Slot = "18")]
		double IConvertible.ToDouble(IFormatProvider provider)
		{
			return 0.0;
		}

		/// <summary>This conversion is not supported. Attempting to use this method throws an <see cref="T:System.InvalidCastException" />.</summary>
		/// <param name="provider">An object that implements the <see cref="T:System.IFormatProvider" /> interface. (This parameter is not used; specify <see langword="null" />.)</param>
		/// <returns>The return value for this member is not used.</returns>
		/// <exception cref="T:System.InvalidCastException">In all cases.</exception>
		// Token: 0x060006CD RID: 1741 RVA: 0x00006630 File Offset: 0x00004830
		[Token(Token = "0x60006CD")]
		[Address(RVA = "0x72F160", Offset = "0x72E560", VA = "0x1072F160", Slot = "19")]
		decimal IConvertible.ToDecimal(IFormatProvider provider)
		{
			return 0m;
		}

		/// <summary>Returns the current <see cref="T:System.DateTime" /> object.</summary>
		/// <param name="provider">An object that implements the <see cref="T:System.IFormatProvider" /> interface. (This parameter is not used; specify <see langword="null" />.)</param>
		/// <returns>The current object.</returns>
		// Token: 0x060006CE RID: 1742 RVA: 0x00006648 File Offset: 0x00004848
		[Token(Token = "0x60006CE")]
		[Address(RVA = "0x690310", Offset = "0x68F710", VA = "0x10690310", Slot = "20")]
		DateTime IConvertible.ToDateTime(IFormatProvider provider)
		{
			return default(DateTime);
		}

		/// <summary>Converts the current <see cref="T:System.DateTime" /> object to an object of a specified type.</summary>
		/// <param name="type">The desired type.</param>
		/// <param name="provider">An object that implements the <see cref="T:System.IFormatProvider" /> interface. (This parameter is not used; specify <see langword="null" />.)</param>
		/// <returns>An object of the type specified by the <paramref name="type" /> parameter, with a value equivalent to the current <see cref="T:System.DateTime" /> object.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="type" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidCastException">This conversion is not supported for the <see cref="T:System.DateTime" /> type.</exception>
		// Token: 0x060006CF RID: 1743 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60006CF")]
		[Address(RVA = "0x72F630", Offset = "0x72EA30", VA = "0x1072F630", Slot = "22")]
		object IConvertible.ToType(Type type, IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x00006660 File Offset: 0x00004860
		[Token(Token = "0x60006D0")]
		[Address(RVA = "0x72FDF0", Offset = "0x72F1F0", VA = "0x1072FDF0")]
		internal static bool TryCreate(int year, int month, int day, int hour, int minute, int second, int millisecond, out DateTime result)
		{
			return default(bool);
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60006D1")]
		[Address(RVA = "0x7300A0", Offset = "0x72F4A0", VA = "0x107300A0")]
		static DateTime()
		{
		}

		// Token: 0x040002D5 RID: 725
		[Token(Token = "0x40002D5")]
		private const long TicksPerMillisecond = 10000L;

		// Token: 0x040002D6 RID: 726
		[Token(Token = "0x40002D6")]
		private const long TicksPerSecond = 10000000L;

		// Token: 0x040002D7 RID: 727
		[Token(Token = "0x40002D7")]
		private const long TicksPerMinute = 600000000L;

		// Token: 0x040002D8 RID: 728
		[Token(Token = "0x40002D8")]
		private const long TicksPerHour = 36000000000L;

		// Token: 0x040002D9 RID: 729
		[Token(Token = "0x40002D9")]
		private const long TicksPerDay = 864000000000L;

		// Token: 0x040002DA RID: 730
		[Token(Token = "0x40002DA")]
		private const int MillisPerSecond = 1000;

		// Token: 0x040002DB RID: 731
		[Token(Token = "0x40002DB")]
		private const int MillisPerMinute = 60000;

		// Token: 0x040002DC RID: 732
		[Token(Token = "0x40002DC")]
		private const int MillisPerHour = 3600000;

		// Token: 0x040002DD RID: 733
		[Token(Token = "0x40002DD")]
		private const int MillisPerDay = 86400000;

		// Token: 0x040002DE RID: 734
		[Token(Token = "0x40002DE")]
		private const int DaysPerYear = 365;

		// Token: 0x040002DF RID: 735
		[Token(Token = "0x40002DF")]
		private const int DaysPer4Years = 1461;

		// Token: 0x040002E0 RID: 736
		[Token(Token = "0x40002E0")]
		private const int DaysPer100Years = 36524;

		// Token: 0x040002E1 RID: 737
		[Token(Token = "0x40002E1")]
		private const int DaysPer400Years = 146097;

		// Token: 0x040002E2 RID: 738
		[Token(Token = "0x40002E2")]
		private const int DaysTo1601 = 584388;

		// Token: 0x040002E3 RID: 739
		[Token(Token = "0x40002E3")]
		private const int DaysTo1899 = 693593;

		// Token: 0x040002E4 RID: 740
		[Token(Token = "0x40002E4")]
		internal const int DaysTo1970 = 719162;

		// Token: 0x040002E5 RID: 741
		[Token(Token = "0x40002E5")]
		private const int DaysTo10000 = 3652059;

		// Token: 0x040002E6 RID: 742
		[Token(Token = "0x40002E6")]
		internal const long MinTicks = 0L;

		// Token: 0x040002E7 RID: 743
		[Token(Token = "0x40002E7")]
		internal const long MaxTicks = 3155378975999999999L;

		// Token: 0x040002E8 RID: 744
		[Token(Token = "0x40002E8")]
		private const long MaxMillis = 315537897600000L;

		// Token: 0x040002E9 RID: 745
		[Token(Token = "0x40002E9")]
		private const long FileTimeOffset = 504911232000000000L;

		// Token: 0x040002EA RID: 746
		[Token(Token = "0x40002EA")]
		private const long DoubleDateOffset = 599264352000000000L;

		// Token: 0x040002EB RID: 747
		[Token(Token = "0x40002EB")]
		private const long OADateMinAsTicks = 31241376000000000L;

		// Token: 0x040002EC RID: 748
		[Token(Token = "0x40002EC")]
		private const double OADateMinAsDouble = -657435.0;

		// Token: 0x040002ED RID: 749
		[Token(Token = "0x40002ED")]
		private const double OADateMaxAsDouble = 2958466.0;

		// Token: 0x040002EE RID: 750
		[Token(Token = "0x40002EE")]
		private const int DatePartYear = 0;

		// Token: 0x040002EF RID: 751
		[Token(Token = "0x40002EF")]
		private const int DatePartDayOfYear = 1;

		// Token: 0x040002F0 RID: 752
		[Token(Token = "0x40002F0")]
		private const int DatePartMonth = 2;

		// Token: 0x040002F1 RID: 753
		[Token(Token = "0x40002F1")]
		private const int DatePartDay = 3;

		// Token: 0x040002F2 RID: 754
		[Token(Token = "0x40002F2")]
		private static readonly int[] DaysToMonth365;

		// Token: 0x040002F3 RID: 755
		[Token(Token = "0x40002F3")]
		private static readonly int[] DaysToMonth366;

		/// <summary>Represents the smallest possible value of <see cref="T:System.DateTime" />. This field is read-only.</summary>
		// Token: 0x040002F4 RID: 756
		[Token(Token = "0x40002F4")]
		public static readonly DateTime MinValue;

		/// <summary>Represents the largest possible value of <see cref="T:System.DateTime" />. This field is read-only.</summary>
		// Token: 0x040002F5 RID: 757
		[Token(Token = "0x40002F5")]
		public static readonly DateTime MaxValue;

		// Token: 0x040002F6 RID: 758
		[Token(Token = "0x40002F6")]
		private const ulong TicksMask = 4611686018427387903UL;

		// Token: 0x040002F7 RID: 759
		[Token(Token = "0x40002F7")]
		private const ulong FlagsMask = 13835058055282163712UL;

		// Token: 0x040002F8 RID: 760
		[Token(Token = "0x40002F8")]
		private const ulong LocalMask = 9223372036854775808UL;

		// Token: 0x040002F9 RID: 761
		[Token(Token = "0x40002F9")]
		private const long TicksCeiling = 4611686018427387904L;

		// Token: 0x040002FA RID: 762
		[Token(Token = "0x40002FA")]
		private const ulong KindUnspecified = 0UL;

		// Token: 0x040002FB RID: 763
		[Token(Token = "0x40002FB")]
		private const ulong KindUtc = 4611686018427387904UL;

		// Token: 0x040002FC RID: 764
		[Token(Token = "0x40002FC")]
		private const ulong KindLocal = 9223372036854775808UL;

		// Token: 0x040002FD RID: 765
		[Token(Token = "0x40002FD")]
		private const ulong KindLocalAmbiguousDst = 13835058055282163712UL;

		// Token: 0x040002FE RID: 766
		[Token(Token = "0x40002FE")]
		private const int KindShift = 62;

		// Token: 0x040002FF RID: 767
		[Token(Token = "0x40002FF")]
		private const string TicksField = "ticks";

		// Token: 0x04000300 RID: 768
		[Token(Token = "0x4000300")]
		private const string DateDataField = "dateData";

		// Token: 0x04000301 RID: 769
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000301")]
		private ulong dateData;
	}
}
