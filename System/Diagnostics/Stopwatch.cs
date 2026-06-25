using System;
using Cpp2IlInjected;

namespace System.Diagnostics
{
	/// <summary>Provides a set of methods and properties that you can use to accurately measure elapsed time.</summary>
	// Token: 0x020000B7 RID: 183
	[Token(Token = "0x20000B7")]
	public class Stopwatch
	{
		/// <summary>Gets the current number of ticks in the timer mechanism.</summary>
		/// <returns>A long integer representing the tick counter value of the underlying timer mechanism.</returns>
		// Token: 0x06000439 RID: 1081 RVA: 0x00003B58 File Offset: 0x00001D58
		[Token(Token = "0x6000439")]
		[Address(RVA = "0x84E780", Offset = "0x84DB80", VA = "0x1084E780")]
		public static long GetTimestamp()
		{
			return 0L;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.Stopwatch" /> class.</summary>
		// Token: 0x0600043A RID: 1082 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600043A")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public Stopwatch()
		{
		}

		/// <summary>Gets the total elapsed time measured by the current instance.</summary>
		/// <returns>A read-only <see cref="T:System.TimeSpan" /> representing the total elapsed time measured by the current instance.</returns>
		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x00003B70 File Offset: 0x00001D70
		[Token(Token = "0x1700008A")]
		public TimeSpan Elapsed
		{
			[Token(Token = "0x600043B")]
			[Address(RVA = "0x84EAF0", Offset = "0x84DEF0", VA = "0x1084EAF0")]
			get
			{
				return default(TimeSpan);
			}
		}

		/// <summary>Gets the total elapsed time measured by the current instance, in milliseconds.</summary>
		/// <returns>A read-only long integer representing the total number of milliseconds measured by the current instance.</returns>
		// Token: 0x1700008B RID: 139
		// (get) Token: 0x0600043C RID: 1084 RVA: 0x00003B88 File Offset: 0x00001D88
		[Token(Token = "0x1700008B")]
		public long ElapsedMilliseconds
		{
			[Token(Token = "0x600043C")]
			[Address(RVA = "0x84E890", Offset = "0x84DC90", VA = "0x1084E890")]
			get
			{
				return 0L;
			}
		}

		/// <summary>Gets the total elapsed time measured by the current instance, in timer ticks.</summary>
		/// <returns>A read-only long integer representing the total number of timer ticks measured by the current instance.</returns>
		// Token: 0x1700008C RID: 140
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x00003BA0 File Offset: 0x00001DA0
		[Token(Token = "0x1700008C")]
		public long ElapsedTicks
		{
			[Token(Token = "0x600043D")]
			[Address(RVA = "0x84EA80", Offset = "0x84DE80", VA = "0x1084EA80")]
			get
			{
				return 0L;
			}
		}

		/// <summary>Starts, or resumes, measuring elapsed time for an interval.</summary>
		// Token: 0x0600043E RID: 1086 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600043E")]
		[Address(RVA = "0x84E7F0", Offset = "0x84DBF0", VA = "0x1084E7F0")]
		public void Start()
		{
		}

		/// <summary>Stops time interval measurement, resets the elapsed time to zero, and starts measuring elapsed time.</summary>
		// Token: 0x0600043F RID: 1087 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600043F")]
		[Address(RVA = "0x84E790", Offset = "0x84DB90", VA = "0x1084E790")]
		public void Restart()
		{
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000440")]
		[Address(RVA = "0x84E850", Offset = "0x84DC50", VA = "0x1084E850")]
		static Stopwatch()
		{
		}

		/// <summary>Gets the frequency of the timer as the number of ticks per second. This field is read-only.</summary>
		// Token: 0x04000327 RID: 807
		[Token(Token = "0x4000327")]
		public static readonly long Frequency;

		/// <summary>Indicates whether the timer is based on a high-resolution performance counter. This field is read-only.</summary>
		// Token: 0x04000328 RID: 808
		[Token(Token = "0x4000328")]
		public static readonly bool IsHighResolution;

		// Token: 0x04000329 RID: 809
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000329")]
		private long elapsed;

		// Token: 0x0400032A RID: 810
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400032A")]
		private long started;

		// Token: 0x0400032B RID: 811
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400032B")]
		private bool is_running;
	}
}
