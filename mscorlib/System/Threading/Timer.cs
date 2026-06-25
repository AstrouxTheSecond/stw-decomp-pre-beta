using System;
using System.Collections;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>Provides a mechanism for executing a method on a thread pool thread at specified intervals. This class cannot be inherited.</summary>
	// Token: 0x02000341 RID: 833
	[Token(Token = "0x2000341")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public sealed class Timer : MarshalByRefObject, IDisposable
	{
		/// <summary>Initializes a new instance of the <see langword="Timer" /> class, using a 32-bit signed integer to specify the time interval.</summary>
		/// <param name="callback">A <see cref="T:System.Threading.TimerCallback" /> delegate representing a method to be executed.</param>
		/// <param name="state">An object containing information to be used by the callback method, or <see langword="null" />.</param>
		/// <param name="dueTime">The amount of time to delay before <paramref name="callback" /> is invoked, in milliseconds. Specify <see cref="F:System.Threading.Timeout.Infinite" /> to prevent the timer from starting. Specify zero (0) to start the timer immediately.</param>
		/// <param name="period">The time interval between invocations of <paramref name="callback" />, in milliseconds. Specify <see cref="F:System.Threading.Timeout.Infinite" /> to disable periodic signaling.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="dueTime" /> or <paramref name="period" /> parameter is negative and is not equal to <see cref="F:System.Threading.Timeout.Infinite" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="callback" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06001CEB RID: 7403 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001CEB")]
		[Address(RVA = "0x9E45E0", Offset = "0x9E39E0", VA = "0x109E45E0")]
		public Timer(TimerCallback callback, object state, int dueTime, int period)
		{
		}

		/// <summary>Initializes a new instance of the <see langword="Timer" /> class, using <see cref="T:System.TimeSpan" /> values to measure time intervals.</summary>
		/// <param name="callback">A delegate representing a method to be executed.</param>
		/// <param name="state">An object containing information to be used by the callback method, or <see langword="null" />.</param>
		/// <param name="dueTime">The amount of time to delay before the <paramref name="callback" /> parameter invokes its methods. Specify negative one (-1) milliseconds to prevent the timer from starting. Specify zero (0) to start the timer immediately.</param>
		/// <param name="period">The time interval between invocations of the methods referenced by <paramref name="callback" />. Specify negative one (-1) milliseconds to disable periodic signaling.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The number of milliseconds in the value of <paramref name="dueTime" /> or <paramref name="period" /> is negative and not equal to <see cref="F:System.Threading.Timeout.Infinite" />, or is greater than <see cref="F:System.Int32.MaxValue" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="callback" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06001CEC RID: 7404 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001CEC")]
		[Address(RVA = "0x9E4670", Offset = "0x9E3A70", VA = "0x109E4670")]
		public Timer(TimerCallback callback, object state, TimeSpan dueTime, TimeSpan period)
		{
		}

		// Token: 0x06001CED RID: 7405 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001CED")]
		[Address(RVA = "0x9E44C0", Offset = "0x9E38C0", VA = "0x109E44C0")]
		private void Init(TimerCallback callback, object state, long dueTime, long period)
		{
		}

		/// <summary>Changes the start time and the interval between method invocations for a timer, using <see cref="T:System.TimeSpan" /> values to measure time intervals.</summary>
		/// <param name="dueTime">A <see cref="T:System.TimeSpan" /> representing the amount of time to delay before invoking the callback method specified when the <see cref="T:System.Threading.Timer" /> was constructed. Specify negative one (-1) milliseconds to prevent the timer from restarting. Specify zero (0) to restart the timer immediately.</param>
		/// <param name="period">The time interval between invocations of the callback method specified when the <see cref="T:System.Threading.Timer" /> was constructed. Specify negative one (-1) milliseconds to disable periodic signaling.</param>
		/// <returns>
		///   <see langword="true" /> if the timer was successfully updated; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Threading.Timer" /> has already been disposed.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="dueTime" /> or <paramref name="period" /> parameter, in milliseconds, is less than -1.</exception>
		/// <exception cref="T:System.NotSupportedException">The <paramref name="dueTime" /> or <paramref name="period" /> parameter, in milliseconds, is greater than 4294967294.</exception>
		// Token: 0x06001CEE RID: 7406 RVA: 0x00012DB0 File Offset: 0x00010FB0
		[Token(Token = "0x6001CEE")]
		[Address(RVA = "0x9E43B0", Offset = "0x9E37B0", VA = "0x109E43B0")]
		public bool Change(TimeSpan dueTime, TimeSpan period)
		{
			return default(bool);
		}

		/// <summary>Releases all resources used by the current instance of <see cref="T:System.Threading.Timer" />.</summary>
		// Token: 0x06001CEF RID: 7407 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001CEF")]
		[Address(RVA = "0x9E4450", Offset = "0x9E3850", VA = "0x109E4450", Slot = "6")]
		public void Dispose()
		{
		}

		// Token: 0x06001CF0 RID: 7408 RVA: 0x00012DC8 File Offset: 0x00010FC8
		[Token(Token = "0x6001CF0")]
		[Address(RVA = "0x9E4180", Offset = "0x9E3580", VA = "0x109E4180")]
		private bool Change(long dueTime, long period, bool first)
		{
			return default(bool);
		}

		// Token: 0x06001CF1 RID: 7409 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001CF1")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		internal void KeepRootedWhileScheduled()
		{
		}

		// Token: 0x06001CF2 RID: 7410 RVA: 0x00012DE0 File Offset: 0x00010FE0
		[Token(Token = "0x6001CF2")]
		[Address(RVA = "0x84E780", Offset = "0x84DB80", VA = "0x1084E780")]
		private static long GetTimeMonotonic()
		{
			return 0L;
		}

		// Token: 0x06001CF3 RID: 7411 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001CF3")]
		[Address(RVA = "0x9E4540", Offset = "0x9E3940", VA = "0x109E4540")]
		static Timer()
		{
		}

		// Token: 0x0400103D RID: 4157
		[Token(Token = "0x400103D")]
		private static readonly Timer.Scheduler scheduler;

		// Token: 0x0400103E RID: 4158
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400103E")]
		private TimerCallback callback;

		// Token: 0x0400103F RID: 4159
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400103F")]
		private object state;

		// Token: 0x04001040 RID: 4160
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001040")]
		private long due_time_ms;

		// Token: 0x04001041 RID: 4161
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001041")]
		private long period_ms;

		// Token: 0x04001042 RID: 4162
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001042")]
		private long next_run;

		// Token: 0x04001043 RID: 4163
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4001043")]
		private bool disposed;

		// Token: 0x04001044 RID: 4164
		[Token(Token = "0x4001044")]
		private const long MaxValue = 4294967294L;

		// Token: 0x02000342 RID: 834
		[Token(Token = "0x2000342")]
		private sealed class TimerComparer : IComparer
		{
			// Token: 0x06001CF4 RID: 7412 RVA: 0x00012DF8 File Offset: 0x00010FF8
			[Token(Token = "0x6001CF4")]
			[Address(RVA = "0x9E40F0", Offset = "0x9E34F0", VA = "0x109E40F0", Slot = "4")]
			public int Compare(object x, object y)
			{
				return 0;
			}

			// Token: 0x06001CF5 RID: 7413 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001CF5")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public TimerComparer()
			{
			}
		}

		// Token: 0x02000343 RID: 835
		[Token(Token = "0x2000343")]
		private sealed class Scheduler
		{
			// Token: 0x06001CF6 RID: 7414 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001CF6")]
			[Address(RVA = "0x9D5060", Offset = "0x9D4460", VA = "0x109D5060")]
			static Scheduler()
			{
			}

			// Token: 0x170003EB RID: 1003
			// (get) Token: 0x06001CF7 RID: 7415 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170003EB")]
			public static Timer.Scheduler Instance
			{
				[Token(Token = "0x6001CF7")]
				[Address(RVA = "0x9D52B0", Offset = "0x9D46B0", VA = "0x109D52B0")]
				get
				{
					return null;
				}
			}

			// Token: 0x06001CF8 RID: 7416 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001CF8")]
			[Address(RVA = "0x9D51A0", Offset = "0x9D45A0", VA = "0x109D51A0")]
			private Scheduler()
			{
			}

			// Token: 0x06001CF9 RID: 7417 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001CF9")]
			[Address(RVA = "0x9D48F0", Offset = "0x9D3CF0", VA = "0x109D48F0")]
			public void Remove(Timer timer)
			{
			}

			// Token: 0x06001CFA RID: 7418 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001CFA")]
			[Address(RVA = "0x9D4570", Offset = "0x9D3970", VA = "0x109D4570")]
			public void Change(Timer timer, long new_next_run)
			{
			}

			// Token: 0x06001CFB RID: 7419 RVA: 0x00012E10 File Offset: 0x00011010
			[Token(Token = "0x6001CFB")]
			[Address(RVA = "0x9D4730", Offset = "0x9D3B30", VA = "0x109D4730")]
			private int FindByDueTime(long nr)
			{
				return 0;
			}

			// Token: 0x06001CFC RID: 7420 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001CFC")]
			[Address(RVA = "0x9D42E0", Offset = "0x9D36E0", VA = "0x109D42E0")]
			private void Add(Timer timer)
			{
			}

			// Token: 0x06001CFD RID: 7421 RVA: 0x00012E28 File Offset: 0x00011028
			[Token(Token = "0x6001CFD")]
			[Address(RVA = "0x9D4890", Offset = "0x9D3C90", VA = "0x109D4890")]
			private int InternalRemove(Timer timer)
			{
				return 0;
			}

			// Token: 0x06001CFE RID: 7422 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001CFE")]
			[Address(RVA = "0x9D5000", Offset = "0x9D4400", VA = "0x109D5000")]
			private static void TimerCB(object o)
			{
			}

			// Token: 0x06001CFF RID: 7423 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001CFF")]
			[Address(RVA = "0x9D49D0", Offset = "0x9D3DD0", VA = "0x109D49D0")]
			private void SchedulerThread()
			{
			}

			// Token: 0x06001D00 RID: 7424 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001D00")]
			[Address(RVA = "0x9D4F80", Offset = "0x9D4380", VA = "0x109D4F80")]
			private void ShrinkIfNeeded(List<Timer> list, int initial)
			{
			}

			// Token: 0x04001045 RID: 4165
			[Token(Token = "0x4001045")]
			private static Timer.Scheduler instance;

			// Token: 0x04001046 RID: 4166
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4001046")]
			private SortedList list;

			// Token: 0x04001047 RID: 4167
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4001047")]
			private ManualResetEvent changed;
		}
	}
}
