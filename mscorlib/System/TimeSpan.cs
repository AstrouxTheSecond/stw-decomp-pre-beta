using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents a time interval.</summary>
	// Token: 0x0200013C RID: 316
	[Token(Token = "0x200013C")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public struct TimeSpan : IComparable, IComparable<TimeSpan>, IEquatable<TimeSpan>, IFormattable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.TimeSpan" /> structure to the specified number of ticks.</summary>
		/// <param name="ticks">A time period expressed in 100-nanosecond units.</param>
		// Token: 0x06000BD3 RID: 3027 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BD3")]
		[Address(RVA = "0x649B60", Offset = "0x648F60", VA = "0x10649B60")]
		public TimeSpan(long ticks)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.TimeSpan" /> structure to a specified number of hours, minutes, and seconds.</summary>
		/// <param name="hours">Number of hours.</param>
		/// <param name="minutes">Number of minutes.</param>
		/// <param name="seconds">Number of seconds.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The parameters specify a <see cref="T:System.TimeSpan" /> value less than <see cref="F:System.TimeSpan.MinValue" /> or greater than <see cref="F:System.TimeSpan.MaxValue" />.</exception>
		// Token: 0x06000BD4 RID: 3028 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BD4")]
		[Address(RVA = "0x9D9B00", Offset = "0x9D8F00", VA = "0x109D9B00")]
		public TimeSpan(int hours, int minutes, int seconds)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.TimeSpan" /> structure to a specified number of days, hours, minutes, seconds, and milliseconds.</summary>
		/// <param name="days">Number of days.</param>
		/// <param name="hours">Number of hours.</param>
		/// <param name="minutes">Number of minutes.</param>
		/// <param name="seconds">Number of seconds.</param>
		/// <param name="milliseconds">Number of milliseconds.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The parameters specify a <see cref="T:System.TimeSpan" /> value less than <see cref="F:System.TimeSpan.MinValue" /> or greater than <see cref="F:System.TimeSpan.MaxValue" />.</exception>
		// Token: 0x06000BD5 RID: 3029 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BD5")]
		[Address(RVA = "0x9D9A00", Offset = "0x9D8E00", VA = "0x109D9A00")]
		public TimeSpan(int days, int hours, int minutes, int seconds, int milliseconds)
		{
		}

		/// <summary>Gets the number of ticks that represent the value of the current <see cref="T:System.TimeSpan" /> structure.</summary>
		/// <returns>The number of ticks contained in this instance.</returns>
		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000BD6 RID: 3030 RVA: 0x0000A548 File Offset: 0x00008748
		[Token(Token = "0x170000E9")]
		public long Ticks
		{
			[Token(Token = "0x6000BD6")]
			[Address(RVA = "0x72FA00", Offset = "0x72EE00", VA = "0x1072FA00")]
			get
			{
				return 0L;
			}
		}

		/// <summary>Gets the days component of the time interval represented by the current <see cref="T:System.TimeSpan" /> structure.</summary>
		/// <returns>The day component of this instance. The return value can be positive or negative.</returns>
		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000BD7 RID: 3031 RVA: 0x0000A560 File Offset: 0x00008760
		[Token(Token = "0x170000EA")]
		public int Days
		{
			[Token(Token = "0x6000BD7")]
			[Address(RVA = "0x9D9C00", Offset = "0x9D9000", VA = "0x109D9C00")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the hours component of the time interval represented by the current <see cref="T:System.TimeSpan" /> structure.</summary>
		/// <returns>The hour component of the current <see cref="T:System.TimeSpan" /> structure. The return value ranges from -23 through 23.</returns>
		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000BD8 RID: 3032 RVA: 0x0000A578 File Offset: 0x00008778
		[Token(Token = "0x170000EB")]
		public int Hours
		{
			[Token(Token = "0x6000BD8")]
			[Address(RVA = "0x9D9C20", Offset = "0x9D9020", VA = "0x109D9C20")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the milliseconds component of the time interval represented by the current <see cref="T:System.TimeSpan" /> structure.</summary>
		/// <returns>The millisecond component of the current <see cref="T:System.TimeSpan" /> structure. The return value ranges from -999 through 999.</returns>
		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000BD9 RID: 3033 RVA: 0x0000A590 File Offset: 0x00008790
		[Token(Token = "0x170000EC")]
		public int Milliseconds
		{
			[Token(Token = "0x6000BD9")]
			[Address(RVA = "0x9D9D40", Offset = "0x9D9140", VA = "0x109D9D40")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the minutes component of the time interval represented by the current <see cref="T:System.TimeSpan" /> structure.</summary>
		/// <returns>The minute component of the current <see cref="T:System.TimeSpan" /> structure. The return value ranges from -59 through 59.</returns>
		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000BDA RID: 3034 RVA: 0x0000A5A8 File Offset: 0x000087A8
		[Token(Token = "0x170000ED")]
		public int Minutes
		{
			[Token(Token = "0x6000BDA")]
			[Address(RVA = "0x9D9D70", Offset = "0x9D9170", VA = "0x109D9D70")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the seconds component of the time interval represented by the current <see cref="T:System.TimeSpan" /> structure.</summary>
		/// <returns>The second component of the current <see cref="T:System.TimeSpan" /> structure. The return value ranges from -59 through 59.</returns>
		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000BDB RID: 3035 RVA: 0x0000A5C0 File Offset: 0x000087C0
		[Token(Token = "0x170000EE")]
		public int Seconds
		{
			[Token(Token = "0x6000BDB")]
			[Address(RVA = "0x9D9DA0", Offset = "0x9D91A0", VA = "0x109D9DA0")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the value of the current <see cref="T:System.TimeSpan" /> structure expressed in whole and fractional days.</summary>
		/// <returns>The total number of days represented by this instance.</returns>
		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000BDC RID: 3036 RVA: 0x0000A5D8 File Offset: 0x000087D8
		[Token(Token = "0x170000EF")]
		public double TotalDays
		{
			[Token(Token = "0x6000BDC")]
			[Address(RVA = "0x9D9DD0", Offset = "0x9D91D0", VA = "0x109D9DD0")]
			get
			{
				return 0.0;
			}
		}

		/// <summary>Gets the value of the current <see cref="T:System.TimeSpan" /> structure expressed in whole and fractional hours.</summary>
		/// <returns>The total number of hours represented by this instance.</returns>
		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000BDD RID: 3037 RVA: 0x0000A5F0 File Offset: 0x000087F0
		[Token(Token = "0x170000F0")]
		public double TotalHours
		{
			[Token(Token = "0x6000BDD")]
			[Address(RVA = "0x9D9E00", Offset = "0x9D9200", VA = "0x109D9E00")]
			get
			{
				return 0.0;
			}
		}

		/// <summary>Gets the value of the current <see cref="T:System.TimeSpan" /> structure expressed in whole and fractional milliseconds.</summary>
		/// <returns>The total number of milliseconds represented by this instance.</returns>
		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000BDE RID: 3038 RVA: 0x0000A608 File Offset: 0x00008808
		[Token(Token = "0x170000F1")]
		public double TotalMilliseconds
		{
			[Token(Token = "0x6000BDE")]
			[Address(RVA = "0x9D9E30", Offset = "0x9D9230", VA = "0x109D9E30")]
			get
			{
				return 0.0;
			}
		}

		/// <summary>Gets the value of the current <see cref="T:System.TimeSpan" /> structure expressed in whole and fractional minutes.</summary>
		/// <returns>The total number of minutes represented by this instance.</returns>
		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000BDF RID: 3039 RVA: 0x0000A620 File Offset: 0x00008820
		[Token(Token = "0x170000F2")]
		public double TotalMinutes
		{
			[Token(Token = "0x6000BDF")]
			[Address(RVA = "0x9D9E90", Offset = "0x9D9290", VA = "0x109D9E90")]
			get
			{
				return 0.0;
			}
		}

		/// <summary>Gets the value of the current <see cref="T:System.TimeSpan" /> structure expressed in whole and fractional seconds.</summary>
		/// <returns>The total number of seconds represented by this instance.</returns>
		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000BE0 RID: 3040 RVA: 0x0000A638 File Offset: 0x00008838
		[Token(Token = "0x170000F3")]
		public double TotalSeconds
		{
			[Token(Token = "0x6000BE0")]
			[Address(RVA = "0x9D9EC0", Offset = "0x9D92C0", VA = "0x109D9EC0")]
			get
			{
				return 0.0;
			}
		}

		/// <summary>Returns a new <see cref="T:System.TimeSpan" /> object whose value is the sum of the specified <see cref="T:System.TimeSpan" /> object and this instance.</summary>
		/// <param name="ts">The time interval to add.</param>
		/// <returns>A new object that represents the value of this instance plus the value of <paramref name="ts" />.</returns>
		/// <exception cref="T:System.OverflowException">The resulting <see cref="T:System.TimeSpan" /> is less than <see cref="F:System.TimeSpan.MinValue" /> or greater than <see cref="F:System.TimeSpan.MaxValue" />.</exception>
		// Token: 0x06000BE1 RID: 3041 RVA: 0x0000A650 File Offset: 0x00008850
		[Token(Token = "0x6000BE1")]
		[Address(RVA = "0x9D8EF0", Offset = "0x9D82F0", VA = "0x109D8EF0")]
		public TimeSpan Add(TimeSpan ts)
		{
			return default(TimeSpan);
		}

		/// <summary>Compares two <see cref="T:System.TimeSpan" /> values and returns an integer that indicates whether the first value is shorter than, equal to, or longer than the second value.</summary>
		/// <param name="t1">The first time interval to compare.</param>
		/// <param name="t2">The second time interval to compare.</param>
		/// <returns>One of the following values.  
		///   Value  
		///
		///   Description  
		///
		///   -1  
		///
		///  <paramref name="t1" /> is shorter than <paramref name="t2" />.  
		///
		///   0  
		///
		///  <paramref name="t1" /> is equal to <paramref name="t2" />.  
		///
		///   1  
		///
		///  <paramref name="t1" /> is longer than <paramref name="t2" />.</returns>
		// Token: 0x06000BE2 RID: 3042 RVA: 0x0000A668 File Offset: 0x00008868
		[Token(Token = "0x6000BE2")]
		[Address(RVA = "0x9D90A0", Offset = "0x9D84A0", VA = "0x109D90A0")]
		public static int Compare(TimeSpan t1, TimeSpan t2)
		{
			return 0;
		}

		/// <summary>Compares this instance to a specified object and returns an integer that indicates whether this instance is shorter than, equal to, or longer than the specified object.</summary>
		/// <param name="value">An object to compare, or <see langword="null" />.</param>
		/// <returns>One of the following values.  
		///   Value  
		///
		///   Description  
		///
		///   -1  
		///
		///   This instance is shorter than <paramref name="value" />.  
		///
		///   0  
		///
		///   This instance is equal to <paramref name="value" />.  
		///
		///   1  
		///
		///   This instance is longer than <paramref name="value" />.  
		///
		///  -or-  
		///
		///  <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="value" /> is not a <see cref="T:System.TimeSpan" />.</exception>
		// Token: 0x06000BE3 RID: 3043 RVA: 0x0000A680 File Offset: 0x00008880
		[Token(Token = "0x6000BE3")]
		[Address(RVA = "0x9D8FD0", Offset = "0x9D83D0", VA = "0x109D8FD0", Slot = "4")]
		public int CompareTo(object value)
		{
			return 0;
		}

		/// <summary>Compares this instance to a specified <see cref="T:System.TimeSpan" /> object and returns an integer that indicates whether this instance is shorter than, equal to, or longer than the <see cref="T:System.TimeSpan" /> object.</summary>
		/// <param name="value">An object to compare to this instance.</param>
		/// <returns>A signed number indicating the relative values of this instance and <paramref name="value" />.  
		///   Value  
		///
		///   Description  
		///
		///   A negative integer  
		///
		///   This instance is shorter than <paramref name="value" />.  
		///
		///   Zero  
		///
		///   This instance is equal to <paramref name="value" />.  
		///
		///   A positive integer  
		///
		///   This instance is longer than <paramref name="value" />.</returns>
		// Token: 0x06000BE4 RID: 3044 RVA: 0x0000A698 File Offset: 0x00008898
		[Token(Token = "0x6000BE4")]
		[Address(RVA = "0x9D8F90", Offset = "0x9D8390", VA = "0x109D8F90", Slot = "5")]
		public int CompareTo(TimeSpan value)
		{
			return 0;
		}

		/// <summary>Returns a <see cref="T:System.TimeSpan" /> that represents a specified number of days, where the specification is accurate to the nearest millisecond.</summary>
		/// <param name="value">A number of days, accurate to the nearest millisecond.</param>
		/// <returns>An object that represents <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than <see cref="F:System.TimeSpan.MinValue" /> or greater than <see cref="F:System.TimeSpan.MaxValue" />.  
		/// -or-  
		/// <paramref name="value" /> is <see cref="F:System.Double.PositiveInfinity" />.  
		/// -or-  
		/// <paramref name="value" /> is <see cref="F:System.Double.NegativeInfinity" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="value" /> is equal to <see cref="F:System.Double.NaN" />.</exception>
		// Token: 0x06000BE5 RID: 3045 RVA: 0x0000A6B0 File Offset: 0x000088B0
		[Token(Token = "0x6000BE5")]
		[Address(RVA = "0x9D9160", Offset = "0x9D8560", VA = "0x109D9160")]
		public static TimeSpan FromDays(double value)
		{
			return default(TimeSpan);
		}

		/// <summary>Returns a value indicating whether this instance is equal to a specified object.</summary>
		/// <param name="value">An object to compare with this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> is a <see cref="T:System.TimeSpan" /> object that represents the same time interval as the current <see cref="T:System.TimeSpan" /> structure; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000BE6 RID: 3046 RVA: 0x0000A6C8 File Offset: 0x000088C8
		[Token(Token = "0x6000BE6")]
		[Address(RVA = "0x9D90E0", Offset = "0x9D84E0", VA = "0x109D90E0", Slot = "0")]
		public override bool Equals(object value)
		{
			return default(bool);
		}

		/// <summary>Returns a value indicating whether this instance is equal to a specified <see cref="T:System.TimeSpan" /> object.</summary>
		/// <param name="obj">An object to compare with this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> represents the same time interval as this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000BE7 RID: 3047 RVA: 0x0000A6E0 File Offset: 0x000088E0
		[Token(Token = "0x6000BE7")]
		[Address(RVA = "0x82F2D0", Offset = "0x82E6D0", VA = "0x1082F2D0", Slot = "6")]
		public bool Equals(TimeSpan obj)
		{
			return default(bool);
		}

		/// <summary>Returns a hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06000BE8 RID: 3048 RVA: 0x0000A6F8 File Offset: 0x000088F8
		[Token(Token = "0x6000BE8")]
		[Address(RVA = "0x82F2F0", Offset = "0x82E6F0", VA = "0x1082F2F0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Returns a <see cref="T:System.TimeSpan" /> that represents a specified number of hours, where the specification is accurate to the nearest millisecond.</summary>
		/// <param name="value">A number of hours accurate to the nearest millisecond.</param>
		/// <returns>An object that represents <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than <see cref="F:System.TimeSpan.MinValue" /> or greater than <see cref="F:System.TimeSpan.MaxValue" />.  
		/// -or-  
		/// <paramref name="value" /> is <see cref="F:System.Double.PositiveInfinity" />.  
		/// -or-  
		/// <paramref name="value" /> is <see cref="F:System.Double.NegativeInfinity" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="value" /> is equal to <see cref="F:System.Double.NaN" />.</exception>
		// Token: 0x06000BE9 RID: 3049 RVA: 0x0000A710 File Offset: 0x00008910
		[Token(Token = "0x6000BE9")]
		[Address(RVA = "0x9D91C0", Offset = "0x9D85C0", VA = "0x109D91C0")]
		public static TimeSpan FromHours(double value)
		{
			return default(TimeSpan);
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x0000A728 File Offset: 0x00008928
		[Token(Token = "0x6000BEA")]
		[Address(RVA = "0x9D9370", Offset = "0x9D8770", VA = "0x109D9370")]
		private static TimeSpan Interval(double value, int scale)
		{
			return default(TimeSpan);
		}

		/// <summary>Returns a <see cref="T:System.TimeSpan" /> that represents a specified number of milliseconds.</summary>
		/// <param name="value">A number of milliseconds.</param>
		/// <returns>An object that represents <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than <see cref="F:System.TimeSpan.MinValue" /> or greater than <see cref="F:System.TimeSpan.MaxValue" />.  
		/// -or-  
		/// <paramref name="value" /> is <see cref="F:System.Double.PositiveInfinity" />.  
		/// -or-  
		/// <paramref name="value" /> is <see cref="F:System.Double.NegativeInfinity" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="value" /> is equal to <see cref="F:System.Double.NaN" />.</exception>
		// Token: 0x06000BEB RID: 3051 RVA: 0x0000A740 File Offset: 0x00008940
		[Token(Token = "0x6000BEB")]
		[Address(RVA = "0x9D9220", Offset = "0x9D8620", VA = "0x109D9220")]
		public static TimeSpan FromMilliseconds(double value)
		{
			return default(TimeSpan);
		}

		/// <summary>Returns a <see cref="T:System.TimeSpan" /> that represents a specified number of minutes, where the specification is accurate to the nearest millisecond.</summary>
		/// <param name="value">A number of minutes, accurate to the nearest millisecond.</param>
		/// <returns>An object that represents <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than <see cref="F:System.TimeSpan.MinValue" /> or greater than <see cref="F:System.TimeSpan.MaxValue" />.  
		/// -or-  
		/// <paramref name="value" /> is <see cref="F:System.Double.PositiveInfinity" />.  
		/// -or-  
		/// <paramref name="value" /> is <see cref="F:System.Double.NegativeInfinity" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="value" /> is equal to <see cref="F:System.Double.NaN" />.</exception>
		// Token: 0x06000BEC RID: 3052 RVA: 0x0000A758 File Offset: 0x00008958
		[Token(Token = "0x6000BEC")]
		[Address(RVA = "0x9D9280", Offset = "0x9D8680", VA = "0x109D9280")]
		public static TimeSpan FromMinutes(double value)
		{
			return default(TimeSpan);
		}

		/// <summary>Returns a new <see cref="T:System.TimeSpan" /> object whose value is the negated value of this instance.</summary>
		/// <returns>A new object with the same numeric value as this instance, but with the opposite sign.</returns>
		/// <exception cref="T:System.OverflowException">The negated value of this instance cannot be represented by a <see cref="T:System.TimeSpan" />; that is, the value of this instance is <see cref="F:System.TimeSpan.MinValue" />.</exception>
		// Token: 0x06000BED RID: 3053 RVA: 0x0000A770 File Offset: 0x00008970
		[Token(Token = "0x6000BED")]
		[Address(RVA = "0x9D94A0", Offset = "0x9D88A0", VA = "0x109D94A0")]
		public TimeSpan Negate()
		{
			return default(TimeSpan);
		}

		/// <summary>Returns a <see cref="T:System.TimeSpan" /> that represents a specified number of seconds, where the specification is accurate to the nearest millisecond.</summary>
		/// <param name="value">A number of seconds, accurate to the nearest millisecond.</param>
		/// <returns>An object that represents <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than <see cref="F:System.TimeSpan.MinValue" /> or greater than <see cref="F:System.TimeSpan.MaxValue" />.  
		/// -or-  
		/// <paramref name="value" /> is <see cref="F:System.Double.PositiveInfinity" />.  
		/// -or-  
		/// <paramref name="value" /> is <see cref="F:System.Double.NegativeInfinity" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="value" /> is equal to <see cref="F:System.Double.NaN" />.</exception>
		// Token: 0x06000BEE RID: 3054 RVA: 0x0000A788 File Offset: 0x00008988
		[Token(Token = "0x6000BEE")]
		[Address(RVA = "0x9D92E0", Offset = "0x9D86E0", VA = "0x109D92E0")]
		public static TimeSpan FromSeconds(double value)
		{
			return default(TimeSpan);
		}

		/// <summary>Returns a new <see cref="T:System.TimeSpan" /> object whose value is the difference between the specified <see cref="T:System.TimeSpan" /> object and this instance.</summary>
		/// <param name="ts">The time interval to be subtracted.</param>
		/// <returns>A new time interval whose value is the result of the value of this instance minus the value of <paramref name="ts" />.</returns>
		/// <exception cref="T:System.OverflowException">The return value is less than <see cref="F:System.TimeSpan.MinValue" /> or greater than <see cref="F:System.TimeSpan.MaxValue" />.</exception>
		// Token: 0x06000BEF RID: 3055 RVA: 0x0000A7A0 File Offset: 0x000089A0
		[Token(Token = "0x6000BEF")]
		[Address(RVA = "0x9D95F0", Offset = "0x9D89F0", VA = "0x109D95F0")]
		public TimeSpan Subtract(TimeSpan ts)
		{
			return default(TimeSpan);
		}

		/// <summary>Returns a <see cref="T:System.TimeSpan" /> that represents a specified time, where the specification is in units of ticks.</summary>
		/// <param name="value">A number of ticks that represent a time.</param>
		/// <returns>An object that represents <paramref name="value" />.</returns>
		// Token: 0x06000BF0 RID: 3056 RVA: 0x0000A7B8 File Offset: 0x000089B8
		[Token(Token = "0x6000BF0")]
		[Address(RVA = "0x387AC0", Offset = "0x386EC0", VA = "0x10387AC0")]
		public static TimeSpan FromTicks(long value)
		{
			return default(TimeSpan);
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x0000A7D0 File Offset: 0x000089D0
		[Token(Token = "0x6000BF1")]
		[Address(RVA = "0x9D9690", Offset = "0x9D8A90", VA = "0x109D9690")]
		internal static long TimeToTicks(int hour, int minute, int second)
		{
			return 0L;
		}

		/// <summary>Converts the string representation of a time interval to its <see cref="T:System.TimeSpan" /> equivalent.</summary>
		/// <param name="s">A string that specifies the time interval to convert.</param>
		/// <returns>A time interval that corresponds to <paramref name="s" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="s" /> has an invalid format.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="s" /> represents a number that is less than <see cref="F:System.TimeSpan.MinValue" /> or greater than <see cref="F:System.TimeSpan.MaxValue" />.  
		/// -or-  
		/// At least one of the days, hours, minutes, or seconds components is outside its valid range.</exception>
		// Token: 0x06000BF2 RID: 3058 RVA: 0x0000A7E8 File Offset: 0x000089E8
		[Token(Token = "0x6000BF2")]
		[Address(RVA = "0x9D95A0", Offset = "0x9D89A0", VA = "0x109D95A0")]
		public static TimeSpan Parse(string s)
		{
			return default(TimeSpan);
		}

		/// <summary>Converts the string representation of a time interval to its <see cref="T:System.TimeSpan" /> equivalent by using the specified culture-specific format information.</summary>
		/// <param name="input">A string that specifies the time interval to convert.</param>
		/// <param name="formatProvider">An object that supplies culture-specific formatting information.</param>
		/// <returns>A time interval that corresponds to <paramref name="input" />, as specified by <paramref name="formatProvider" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="input" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="input" /> has an invalid format.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="input" /> represents a number that is less than <see cref="F:System.TimeSpan.MinValue" /> or greater than <see cref="F:System.TimeSpan.MaxValue" />.  
		/// -or-  
		/// At least one of the days, hours, minutes, or seconds components in <paramref name="input" /> is outside its valid range.</exception>
		// Token: 0x06000BF3 RID: 3059 RVA: 0x0000A800 File Offset: 0x00008A00
		[Token(Token = "0x6000BF3")]
		[Address(RVA = "0x9D9550", Offset = "0x9D8950", VA = "0x109D9550")]
		public static TimeSpan Parse(string input, IFormatProvider formatProvider)
		{
			return default(TimeSpan);
		}

		/// <summary>Converts the value of the current <see cref="T:System.TimeSpan" /> object to its equivalent string representation.</summary>
		/// <returns>The string representation of the current <see cref="T:System.TimeSpan" /> value.</returns>
		// Token: 0x06000BF4 RID: 3060 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000BF4")]
		[Address(RVA = "0x9D9740", Offset = "0x9D8B40", VA = "0x109D9740", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Converts the value of the current <see cref="T:System.TimeSpan" /> object to its equivalent string representation by using the specified format.</summary>
		/// <param name="format">A standard or custom <see cref="T:System.TimeSpan" /> format string.</param>
		/// <returns>The string representation of the current <see cref="T:System.TimeSpan" /> value in the format specified by the <paramref name="format" /> parameter.</returns>
		/// <exception cref="T:System.FormatException">The <paramref name="format" /> parameter is not recognized or is not supported.</exception>
		// Token: 0x06000BF5 RID: 3061 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000BF5")]
		[Address(RVA = "0x9D97A0", Offset = "0x9D8BA0", VA = "0x109D97A0")]
		public string ToString(string format)
		{
			return null;
		}

		/// <summary>Converts the value of the current <see cref="T:System.TimeSpan" /> object to its equivalent string representation by using the specified format and culture-specific formatting information.</summary>
		/// <param name="format">A standard or custom <see cref="T:System.TimeSpan" /> format string.</param>
		/// <param name="formatProvider">An object that supplies culture-specific formatting information.</param>
		/// <returns>The string representation of the current <see cref="T:System.TimeSpan" /> value, as specified by <paramref name="format" /> and <paramref name="formatProvider" />.</returns>
		/// <exception cref="T:System.FormatException">The <paramref name="format" /> parameter is not recognized or is not supported.</exception>
		// Token: 0x06000BF6 RID: 3062 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000BF6")]
		[Address(RVA = "0x9D9800", Offset = "0x9D8C00", VA = "0x109D9800", Slot = "7")]
		public string ToString(string format, IFormatProvider formatProvider)
		{
			return null;
		}

		/// <summary>Subtracts a specified <see cref="T:System.TimeSpan" /> from another specified <see cref="T:System.TimeSpan" />.</summary>
		/// <param name="t1">The minuend.</param>
		/// <param name="t2">The subtrahend.</param>
		/// <returns>An object whose value is the result of the value of <paramref name="t1" /> minus the value of <paramref name="t2" />.</returns>
		/// <exception cref="T:System.OverflowException">The return value is less than <see cref="F:System.TimeSpan.MinValue" /> or greater than <see cref="F:System.TimeSpan.MaxValue" />.</exception>
		// Token: 0x06000BF7 RID: 3063 RVA: 0x0000A818 File Offset: 0x00008A18
		[Token(Token = "0x6000BF7")]
		[Address(RVA = "0x9D9FD0", Offset = "0x9D93D0", VA = "0x109D9FD0")]
		public static TimeSpan operator -(TimeSpan t1, TimeSpan t2)
		{
			return default(TimeSpan);
		}

		/// <summary>Adds two specified <see cref="T:System.TimeSpan" /> instances.</summary>
		/// <param name="t1">The first time interval to add.</param>
		/// <param name="t2">The second time interval to add.</param>
		/// <returns>An object whose value is the sum of the values of <paramref name="t1" /> and <paramref name="t2" />.</returns>
		/// <exception cref="T:System.OverflowException">The resulting <see cref="T:System.TimeSpan" /> is less than <see cref="F:System.TimeSpan.MinValue" /> or greater than <see cref="F:System.TimeSpan.MaxValue" />.</exception>
		// Token: 0x06000BF8 RID: 3064 RVA: 0x0000A830 File Offset: 0x00008A30
		[Token(Token = "0x6000BF8")]
		[Address(RVA = "0x9D9EF0", Offset = "0x9D92F0", VA = "0x109D9EF0")]
		public static TimeSpan operator +(TimeSpan t1, TimeSpan t2)
		{
			return default(TimeSpan);
		}

		/// <summary>Indicates whether two <see cref="T:System.TimeSpan" /> instances are equal.</summary>
		/// <param name="t1">The first time interval to compare.</param>
		/// <param name="t2">The second time interval to compare.</param>
		/// <returns>
		///   <see langword="true" /> if the values of <paramref name="t1" /> and <paramref name="t2" /> are equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000BF9 RID: 3065 RVA: 0x0000A848 File Offset: 0x00008A48
		[Token(Token = "0x6000BF9")]
		[Address(RVA = "0x9D9F10", Offset = "0x9D9310", VA = "0x109D9F10")]
		public static bool operator ==(TimeSpan t1, TimeSpan t2)
		{
			return default(bool);
		}

		/// <summary>Indicates whether two <see cref="T:System.TimeSpan" /> instances are not equal.</summary>
		/// <param name="t1">The first time interval to compare.</param>
		/// <param name="t2">The second time interval to compare.</param>
		/// <returns>
		///   <see langword="true" /> if the values of <paramref name="t1" /> and <paramref name="t2" /> are not equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000BFA RID: 3066 RVA: 0x0000A860 File Offset: 0x00008A60
		[Token(Token = "0x6000BFA")]
		[Address(RVA = "0x9D9F70", Offset = "0x9D9370", VA = "0x109D9F70")]
		public static bool operator !=(TimeSpan t1, TimeSpan t2)
		{
			return default(bool);
		}

		/// <summary>Indicates whether a specified <see cref="T:System.TimeSpan" /> is less than another specified <see cref="T:System.TimeSpan" />.</summary>
		/// <param name="t1">The first time interval to compare.</param>
		/// <param name="t2">The second time interval to compare.</param>
		/// <returns>
		///   <see langword="true" /> if the value of <paramref name="t1" /> is less than the value of <paramref name="t2" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000BFB RID: 3067 RVA: 0x0000A878 File Offset: 0x00008A78
		[Token(Token = "0x6000BFB")]
		[Address(RVA = "0x9D9FB0", Offset = "0x9D93B0", VA = "0x109D9FB0")]
		public static bool operator <(TimeSpan t1, TimeSpan t2)
		{
			return default(bool);
		}

		/// <summary>Indicates whether a specified <see cref="T:System.TimeSpan" /> is less than or equal to another specified <see cref="T:System.TimeSpan" />.</summary>
		/// <param name="t1">The first time interval to compare.</param>
		/// <param name="t2">The second time interval to compare.</param>
		/// <returns>
		///   <see langword="true" /> if the value of <paramref name="t1" /> is less than or equal to the value of <paramref name="t2" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000BFC RID: 3068 RVA: 0x0000A890 File Offset: 0x00008A90
		[Token(Token = "0x6000BFC")]
		[Address(RVA = "0x9D9F90", Offset = "0x9D9390", VA = "0x109D9F90")]
		public static bool operator <=(TimeSpan t1, TimeSpan t2)
		{
			return default(bool);
		}

		/// <summary>Indicates whether a specified <see cref="T:System.TimeSpan" /> is greater than another specified <see cref="T:System.TimeSpan" />.</summary>
		/// <param name="t1">The first time interval to compare.</param>
		/// <param name="t2">The second time interval to compare.</param>
		/// <returns>
		///   <see langword="true" /> if the value of <paramref name="t1" /> is greater than the value of <paramref name="t2" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000BFD RID: 3069 RVA: 0x0000A8A8 File Offset: 0x00008AA8
		[Token(Token = "0x6000BFD")]
		[Address(RVA = "0x9D9F50", Offset = "0x9D9350", VA = "0x109D9F50")]
		public static bool operator >(TimeSpan t1, TimeSpan t2)
		{
			return default(bool);
		}

		/// <summary>Indicates whether a specified <see cref="T:System.TimeSpan" /> is greater than or equal to another specified <see cref="T:System.TimeSpan" />.</summary>
		/// <param name="t1">The first time interval to compare.</param>
		/// <param name="t2">The second time interval to compare.</param>
		/// <returns>
		///   <see langword="true" /> if the value of <paramref name="t1" /> is greater than or equal to the value of <paramref name="t2" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000BFE RID: 3070 RVA: 0x0000A8C0 File Offset: 0x00008AC0
		[Token(Token = "0x6000BFE")]
		[Address(RVA = "0x9D9F30", Offset = "0x9D9330", VA = "0x109D9F30")]
		public static bool operator >=(TimeSpan t1, TimeSpan t2)
		{
			return default(bool);
		}

		// Token: 0x06000BFF RID: 3071 RVA: 0x0000A8D8 File Offset: 0x00008AD8
		[Token(Token = "0x6000BFF")]
		[Address(RVA = "0x9D9340", Offset = "0x9D8740", VA = "0x109D9340")]
		private static bool GetLegacyFormatMode()
		{
			return default(bool);
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000C00 RID: 3072 RVA: 0x0000A8F0 File Offset: 0x00008AF0
		[Token(Token = "0x170000F4")]
		private static bool LegacyMode
		{
			[Token(Token = "0x6000C00")]
			[Address(RVA = "0x9D9C50", Offset = "0x9D9050", VA = "0x109D9C50")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000C01")]
		[Address(RVA = "0x9D99A0", Offset = "0x9D8DA0", VA = "0x109D99A0")]
		static TimeSpan()
		{
		}

		/// <summary>Represents the zero <see cref="T:System.TimeSpan" /> value. This field is read-only.</summary>
		// Token: 0x04000502 RID: 1282
		[Token(Token = "0x4000502")]
		public static readonly TimeSpan Zero;

		/// <summary>Represents the maximum <see cref="T:System.TimeSpan" /> value. This field is read-only.</summary>
		// Token: 0x04000503 RID: 1283
		[Token(Token = "0x4000503")]
		public static readonly TimeSpan MaxValue;

		/// <summary>Represents the minimum <see cref="T:System.TimeSpan" /> value. This field is read-only.</summary>
		// Token: 0x04000504 RID: 1284
		[Token(Token = "0x4000504")]
		public static readonly TimeSpan MinValue;

		// Token: 0x04000505 RID: 1285
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000505")]
		internal long _ticks;

		// Token: 0x04000506 RID: 1286
		[Token(Token = "0x4000506")]
		private static bool _legacyConfigChecked;

		// Token: 0x04000507 RID: 1287
		[Token(Token = "0x4000507")]
		private static bool _legacyMode;
	}
}
