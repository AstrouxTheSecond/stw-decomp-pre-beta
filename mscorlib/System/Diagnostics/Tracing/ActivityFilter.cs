using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000637 RID: 1591
	[Token(Token = "0x2000637")]
	internal sealed class ActivityFilter : IDisposable
	{
		// Token: 0x06002D7A RID: 11642 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D7A")]
		[Address(RVA = "0x41FC80", Offset = "0x41F080", VA = "0x1041FC80")]
		public static void DisableFilter(ref ActivityFilter filterList, EventSource source)
		{
		}

		// Token: 0x06002D7B RID: 11643 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D7B")]
		[Address(RVA = "0x420AC0", Offset = "0x41FEC0", VA = "0x10420AC0")]
		public static void UpdateFilter(ref ActivityFilter filterList, EventSource source, int perEventSourceSessionId, string startEvents)
		{
		}

		// Token: 0x06002D7C RID: 11644 RVA: 0x00017BB0 File Offset: 0x00015DB0
		[Token(Token = "0x6002D7C")]
		[Address(RVA = "0x420590", Offset = "0x41F990", VA = "0x10420590")]
		public unsafe static bool PassesActivityFilter(ActivityFilter filterList, Guid* childActivityID, bool triggeringEvent, EventSource source, int eventId)
		{
			return default(bool);
		}

		// Token: 0x06002D7D RID: 11645 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D7D")]
		[Address(RVA = "0x420240", Offset = "0x41F640", VA = "0x10420240")]
		public unsafe static void FlowActivityIfNeeded(ActivityFilter filterList, Guid* currentActivityId, Guid* childActivityID)
		{
		}

		// Token: 0x06002D7E RID: 11646 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D7E")]
		[Address(RVA = "0x420D50", Offset = "0x420150", VA = "0x10420D50")]
		public static void UpdateKwdTriggers(ActivityFilter activityFilter, Guid sourceGuid, EventSource source, EventKeywords sessKeywords)
		{
		}

		// Token: 0x06002D7F RID: 11647 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002D7F")]
		[Address(RVA = "0x420530", Offset = "0x41F930", VA = "0x10420530")]
		public IEnumerable<Tuple<int, int>> GetFilterAsTuple(Guid sourceGuid)
		{
			return null;
		}

		// Token: 0x06002D80 RID: 11648 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D80")]
		[Address(RVA = "0x41FF20", Offset = "0x41F320", VA = "0x1041FF20", Slot = "4")]
		public void Dispose()
		{
		}

		// Token: 0x06002D81 RID: 11649 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D81")]
		[Address(RVA = "0x420E70", Offset = "0x420270", VA = "0x10420E70")]
		private ActivityFilter(EventSource source, int perEventSourceSessionId, int eventId, int samplingFreq, [Optional] ActivityFilter existingFilter)
		{
		}

		// Token: 0x06002D82 RID: 11650 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D82")]
		[Address(RVA = "0x420190", Offset = "0x41F590", VA = "0x10420190")]
		private static void EnsureActivityCleanupDelegate(ActivityFilter filterList)
		{
		}

		// Token: 0x06002D83 RID: 11651 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002D83")]
		[Address(RVA = "0x4204B0", Offset = "0x41F8B0", VA = "0x104204B0")]
		private static Action<Guid> GetActivityDyingDelegate(ActivityFilter filterList)
		{
			return null;
		}

		// Token: 0x06002D84 RID: 11652 RVA: 0x00017BC8 File Offset: 0x00015DC8
		[Token(Token = "0x6002D84")]
		[Address(RVA = "0x41FFD0", Offset = "0x41F3D0", VA = "0x1041FFD0")]
		private static bool EnableFilter(ref ActivityFilter filterList, EventSource source, int perEventSourceSessionId, int eventId, int samplingFreq)
		{
			return default(bool);
		}

		// Token: 0x06002D85 RID: 11653 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D85")]
		[Address(RVA = "0x420990", Offset = "0x41FD90", VA = "0x10420990")]
		private static void TrimActiveActivityStore(ConcurrentDictionary<Guid, int> activities)
		{
		}

		// Token: 0x06002D86 RID: 11654 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002D86")]
		[Address(RVA = "0x420480", Offset = "0x41F880", VA = "0x10420480")]
		private static ConcurrentDictionary<Guid, int> GetActiveActivities(ActivityFilter filterList)
		{
			return null;
		}

		// Token: 0x04001988 RID: 6536
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001988")]
		private ConcurrentDictionary<Guid, int> m_activeActivities;

		// Token: 0x04001989 RID: 6537
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001989")]
		private ConcurrentDictionary<Guid, Tuple<Guid, int>> m_rootActiveActivities;

		// Token: 0x0400198A RID: 6538
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400198A")]
		private Guid m_providerGuid;

		// Token: 0x0400198B RID: 6539
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400198B")]
		private int m_eventId;

		// Token: 0x0400198C RID: 6540
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400198C")]
		private int m_samplingFreq;

		// Token: 0x0400198D RID: 6541
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400198D")]
		private int m_curSampleCount;

		// Token: 0x0400198E RID: 6542
		[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400198E")]
		private int m_perEventSourceSessionId;

		// Token: 0x0400198F RID: 6543
		[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400198F")]
		private ActivityFilter m_next;

		// Token: 0x04001990 RID: 6544
		[Cpp2IlInjected.FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4001990")]
		private Action<Guid> m_myActivityDelegate;

		// Token: 0x02000638 RID: 1592
		[Token(Token = "0x2000638")]
		[CompilerGenerated]
		private sealed class <GetFilterAsTuple>d__7 : IEnumerable<Tuple<int, int>>, IEnumerable, IEnumerator<Tuple<int, int>>, IDisposable, IEnumerator
		{
			// Token: 0x06002D87 RID: 11655 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002D87")]
			[Address(RVA = "0x436EC0", Offset = "0x4362C0", VA = "0x10436EC0")]
			[DebuggerHidden]
			public <GetFilterAsTuple>d__7(int <>1__state)
			{
			}

			// Token: 0x06002D88 RID: 11656 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002D88")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "7")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06002D89 RID: 11657 RVA: 0x00017BE0 File Offset: 0x00015DE0
			[Token(Token = "0x6002D89")]
			[Address(RVA = "0x436CE0", Offset = "0x4360E0", VA = "0x10436CE0", Slot = "8")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x170006ED RID: 1773
			// (get) Token: 0x06002D8A RID: 11658 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170006ED")]
			Tuple<int, int> IEnumerator<Tuple<int, int>>.Current
			{
				[Token(Token = "0x6002D8A")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "6")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x06002D8B RID: 11659 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002D8B")]
			[Address(RVA = "0x436E70", Offset = "0x436270", VA = "0x10436E70", Slot = "10")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x170006EE RID: 1774
			// (get) Token: 0x06002D8C RID: 11660 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170006EE")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6002D8C")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "9")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x06002D8D RID: 11661 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6002D8D")]
			[Address(RVA = "0x436DE0", Offset = "0x4361E0", VA = "0x10436DE0", Slot = "4")]
			[DebuggerHidden]
			IEnumerator<Tuple<int, int>> IEnumerable<Tuple<int, int>>.GetEnumerator()
			{
				return null;
			}

			// Token: 0x06002D8E RID: 11662 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6002D8E")]
			[Address(RVA = "0x436DE0", Offset = "0x4361E0", VA = "0x10436DE0", Slot = "5")]
			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}

			// Token: 0x04001991 RID: 6545
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4001991")]
			private int <>1__state;

			// Token: 0x04001992 RID: 6546
			[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4001992")]
			private Tuple<int, int> <>2__current;

			// Token: 0x04001993 RID: 6547
			[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4001993")]
			private int <>l__initialThreadId;

			// Token: 0x04001994 RID: 6548
			[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4001994")]
			public ActivityFilter <>4__this;

			// Token: 0x04001995 RID: 6549
			[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4001995")]
			private Guid sourceGuid;

			// Token: 0x04001996 RID: 6550
			[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
			[Token(Token = "0x4001996")]
			public Guid <>3__sourceGuid;

			// Token: 0x04001997 RID: 6551
			[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
			[Token(Token = "0x4001997")]
			private ActivityFilter <af>5__1;
		}

		// Token: 0x02000639 RID: 1593
		[Token(Token = "0x2000639")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass11_0
		{
			// Token: 0x06002D8F RID: 11663 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002D8F")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass11_0()
			{
			}

			// Token: 0x06002D90 RID: 11664 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002D90")]
			[Address(RVA = "0x436FA0", Offset = "0x4363A0", VA = "0x10436FA0")]
			internal void <GetActivityDyingDelegate>b__0(Guid oldActivity)
			{
			}

			// Token: 0x04001998 RID: 6552
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4001998")]
			public ActivityFilter filterList;
		}

		// Token: 0x0200063A RID: 1594
		[Token(Token = "0x200063A")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass13_0
		{
			// Token: 0x06002D91 RID: 11665 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002D91")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass13_0()
			{
			}

			// Token: 0x06002D92 RID: 11666 RVA: 0x00017BF8 File Offset: 0x00015DF8
			[Token(Token = "0x6002D92")]
			[Address(RVA = "0x437040", Offset = "0x436440", VA = "0x10437040")]
			internal int <TrimActiveActivityStore>b__0(KeyValuePair<Guid, int> x, KeyValuePair<Guid, int> y)
			{
				return 0;
			}

			// Token: 0x04001999 RID: 6553
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4001999")]
			public int tickNow;
		}
	}
}
