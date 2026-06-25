using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x02000190 RID: 400
	[Token(Token = "0x2000190")]
	internal static class TimerThread
	{
		// Token: 0x06000898 RID: 2200 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000898")]
		[Address(RVA = "0x54A0C0", Offset = "0x5494C0", VA = "0x1054A0C0")]
		static TimerThread()
		{
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000899")]
		[Address(RVA = "0x549CA0", Offset = "0x5490A0", VA = "0x10549CA0")]
		internal static TimerThread.Queue CreateQueue(int durationMilliseconds)
		{
			return null;
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600089A")]
		[Address(RVA = "0x54A040", Offset = "0x549440", VA = "0x1054A040")]
		private static void StopTimerThread()
		{
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600089B")]
		[Address(RVA = "0x549EF0", Offset = "0x5492F0", VA = "0x10549EF0")]
		private static void OnDomainUnload(object sender, EventArgs e)
		{
		}

		// Token: 0x040005EE RID: 1518
		[Token(Token = "0x40005EE")]
		private static LinkedList<WeakReference> s_Queues;

		// Token: 0x040005EF RID: 1519
		[Token(Token = "0x40005EF")]
		private static LinkedList<WeakReference> s_NewQueues;

		// Token: 0x040005F0 RID: 1520
		[Token(Token = "0x40005F0")]
		private static int s_ThreadState;

		// Token: 0x040005F1 RID: 1521
		[Token(Token = "0x40005F1")]
		private static AutoResetEvent s_ThreadReadyEvent;

		// Token: 0x040005F2 RID: 1522
		[Token(Token = "0x40005F2")]
		private static ManualResetEvent s_ThreadShutdownEvent;

		// Token: 0x040005F3 RID: 1523
		[Token(Token = "0x40005F3")]
		private static WaitHandle[] s_ThreadEvents;

		// Token: 0x040005F4 RID: 1524
		[Token(Token = "0x40005F4")]
		private static Hashtable s_QueuesCache;

		// Token: 0x02000191 RID: 401
		[Token(Token = "0x2000191")]
		internal abstract class Queue
		{
			// Token: 0x0600089C RID: 2204 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600089C")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			internal Queue(int durationMilliseconds)
			{
			}

			// Token: 0x040005F5 RID: 1525
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40005F5")]
			private readonly int m_DurationMilliseconds;
		}

		// Token: 0x02000192 RID: 402
		[Token(Token = "0x2000192")]
		internal abstract class Timer : IDisposable
		{
			// Token: 0x0600089D RID: 2205 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600089D")]
			[Address(RVA = "0x54A2A0", Offset = "0x5496A0", VA = "0x1054A2A0")]
			internal Timer(int durationMilliseconds)
			{
			}

			// Token: 0x0600089E RID: 2206
			[Token(Token = "0x600089E")]
			[Address(Slot = "5")]
			internal abstract bool Cancel();

			// Token: 0x0600089F RID: 2207 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600089F")]
			[Address(RVA = "0x37F3E0", Offset = "0x37E7E0", VA = "0x1037F3E0", Slot = "4")]
			public void Dispose()
			{
			}

			// Token: 0x040005F6 RID: 1526
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40005F6")]
			private readonly int m_StartTimeMilliseconds;

			// Token: 0x040005F7 RID: 1527
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40005F7")]
			private readonly int m_DurationMilliseconds;
		}

		// Token: 0x02000193 RID: 403
		// (Invoke) Token: 0x060008A1 RID: 2209
		[Token(Token = "0x2000193")]
		internal delegate void Callback(TimerThread.Timer timer, int timeNoticed, object context);

		// Token: 0x02000194 RID: 404
		[Token(Token = "0x2000194")]
		private class TimerQueue : TimerThread.Queue
		{
			// Token: 0x060008A4 RID: 2212 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60008A4")]
			[Address(RVA = "0x549C20", Offset = "0x549020", VA = "0x10549C20")]
			internal TimerQueue(int durationMilliseconds)
			{
			}

			// Token: 0x040005F8 RID: 1528
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40005F8")]
			private readonly TimerThread.TimerNode m_Timers;
		}

		// Token: 0x02000195 RID: 405
		[Token(Token = "0x2000195")]
		private class InfiniteTimerQueue : TimerThread.Queue
		{
			// Token: 0x060008A5 RID: 2213 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60008A5")]
			[Address(RVA = "0x547DB0", Offset = "0x5471B0", VA = "0x10547DB0")]
			internal InfiniteTimerQueue()
			{
			}
		}

		// Token: 0x02000196 RID: 406
		[Token(Token = "0x2000196")]
		private class TimerNode : TimerThread.Timer
		{
			// Token: 0x060008A6 RID: 2214 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60008A6")]
			[Address(RVA = "0x549BF0", Offset = "0x548FF0", VA = "0x10549BF0")]
			internal TimerNode()
			{
			}

			// Token: 0x17000175 RID: 373
			// (get) Token: 0x060008A7 RID: 2215 RVA: 0x00002050 File Offset: 0x00000250
			// (set) Token: 0x060008A8 RID: 2216 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x17000175")]
			internal TimerThread.TimerNode Next
			{
				[Token(Token = "0x60008A7")]
				[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
				get
				{
					return null;
				}
				[Token(Token = "0x60008A8")]
				[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420")]
				set
				{
				}
			}

			// Token: 0x17000176 RID: 374
			// (get) Token: 0x060008A9 RID: 2217 RVA: 0x00002050 File Offset: 0x00000250
			// (set) Token: 0x060008AA RID: 2218 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x17000176")]
			internal TimerThread.TimerNode Prev
			{
				[Token(Token = "0x60008A9")]
				[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
				get
				{
					return null;
				}
				[Token(Token = "0x60008AA")]
				[Address(RVA = "0x1A9160", Offset = "0x1A8560", VA = "0x101A9160")]
				set
				{
				}
			}

			// Token: 0x060008AB RID: 2219 RVA: 0x00005040 File Offset: 0x00003240
			[Token(Token = "0x60008AB")]
			[Address(RVA = "0x549A80", Offset = "0x548E80", VA = "0x10549A80", Slot = "5")]
			internal override bool Cancel()
			{
				return default(bool);
			}

			// Token: 0x040005F9 RID: 1529
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40005F9")]
			private TimerThread.TimerNode.TimerState m_TimerState;

			// Token: 0x040005FA RID: 1530
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40005FA")]
			private TimerThread.Callback m_Callback;

			// Token: 0x040005FB RID: 1531
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x40005FB")]
			private object m_Context;

			// Token: 0x040005FC RID: 1532
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x40005FC")]
			private object m_QueueLock;

			// Token: 0x040005FD RID: 1533
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x40005FD")]
			private TimerThread.TimerNode next;

			// Token: 0x040005FE RID: 1534
			[FieldOffset(Offset = "0x24")]
			[Token(Token = "0x40005FE")]
			private TimerThread.TimerNode prev;

			// Token: 0x02000197 RID: 407
			[Token(Token = "0x2000197")]
			private enum TimerState
			{
				// Token: 0x04000600 RID: 1536
				[Token(Token = "0x4000600")]
				Ready,
				// Token: 0x04000601 RID: 1537
				[Token(Token = "0x4000601")]
				Fired,
				// Token: 0x04000602 RID: 1538
				[Token(Token = "0x4000602")]
				Cancelled,
				// Token: 0x04000603 RID: 1539
				[Token(Token = "0x4000603")]
				Sentinel
			}
		}
	}
}
