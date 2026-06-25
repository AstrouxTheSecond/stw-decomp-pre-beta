using System;
using Cpp2IlInjected;

namespace System.Threading
{
	// Token: 0x0200032A RID: 810
	[Token(Token = "0x200032A")]
	internal sealed class ThreadPoolWorkQueue
	{
		// Token: 0x06001C6E RID: 7278 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C6E")]
		[Address(RVA = "0x9D6E20", Offset = "0x9D6220", VA = "0x109D6E20")]
		public ThreadPoolWorkQueue()
		{
		}

		// Token: 0x06001C6F RID: 7279 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001C6F")]
		[Address(RVA = "0x9D6AC0", Offset = "0x9D5EC0", VA = "0x109D6AC0")]
		public ThreadPoolWorkQueueThreadLocals EnsureCurrentThreadHasQueue()
		{
			return null;
		}

		// Token: 0x06001C70 RID: 7280 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C70")]
		[Address(RVA = "0x9D6CA0", Offset = "0x9D60A0", VA = "0x109D6CA0")]
		internal void EnsureThreadRequested()
		{
		}

		// Token: 0x06001C71 RID: 7281 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C71")]
		[Address(RVA = "0x9D6D90", Offset = "0x9D6190", VA = "0x109D6D90")]
		internal void MarkThreadRequestSatisfied()
		{
		}

		// Token: 0x06001C72 RID: 7282 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C72")]
		[Address(RVA = "0x9D68D0", Offset = "0x9D5CD0", VA = "0x109D68D0")]
		public void Enqueue(IThreadPoolWorkItem callback, bool forceGlobal)
		{
		}

		// Token: 0x06001C73 RID: 7283 RVA: 0x000128A0 File Offset: 0x00010AA0
		[Token(Token = "0x6001C73")]
		[Address(RVA = "0x9D6D30", Offset = "0x9D6130", VA = "0x109D6D30")]
		internal bool LocalFindAndPop(IThreadPoolWorkItem callback)
		{
			return default(bool);
		}

		// Token: 0x06001C74 RID: 7284 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C74")]
		[Address(RVA = "0x9D6230", Offset = "0x9D5630", VA = "0x109D6230")]
		public void Dequeue(ThreadPoolWorkQueueThreadLocals tl, out IThreadPoolWorkItem callback, out bool missedSteal)
		{
		}

		// Token: 0x06001C75 RID: 7285 RVA: 0x000128B8 File Offset: 0x00010AB8
		[Token(Token = "0x6001C75")]
		[Address(RVA = "0x9D64D0", Offset = "0x9D58D0", VA = "0x109D64D0")]
		internal static bool Dispatch()
		{
			return default(bool);
		}

		// Token: 0x06001C76 RID: 7286 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001C76")]
		[Address(RVA = "0x9D6DD0", Offset = "0x9D61D0", VA = "0x109D6DD0")]
		static ThreadPoolWorkQueue()
		{
		}

		// Token: 0x04000FCE RID: 4046
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000FCE")]
		internal ThreadPoolWorkQueue.QueueSegment queueHead;

		// Token: 0x04000FCF RID: 4047
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000FCF")]
		internal ThreadPoolWorkQueue.QueueSegment queueTail;

		// Token: 0x04000FD0 RID: 4048
		[Token(Token = "0x4000FD0")]
		internal static ThreadPoolWorkQueue.SparseArray<ThreadPoolWorkQueue.WorkStealingQueue> allThreadQueues;

		// Token: 0x04000FD1 RID: 4049
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000FD1")]
		private int numOutstandingThreadRequests;

		// Token: 0x0200032B RID: 811
		[Token(Token = "0x200032B")]
		internal class SparseArray<T> where T : class
		{
			// Token: 0x06001C77 RID: 7287 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001C77")]
			[Address(RVA = "0x950810", Offset = "0x94FC10", VA = "0x10950810")]
			internal SparseArray(int initialSize)
			{
			}

			// Token: 0x170003E7 RID: 999
			// (get) Token: 0x06001C78 RID: 7288 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170003E7")]
			internal T[] Current
			{
				[Token(Token = "0x6001C78")]
				[Address(RVA = "0x950870", Offset = "0x94FC70", VA = "0x10950870")]
				get
				{
					return null;
				}
			}

			// Token: 0x06001C79 RID: 7289 RVA: 0x000128D0 File Offset: 0x00010AD0
			[Token(Token = "0x6001C79")]
			[Address(RVA = "0x9504E0", Offset = "0x94F8E0", VA = "0x109504E0")]
			internal int Add(T e)
			{
				return 0;
			}

			// Token: 0x06001C7A RID: 7290 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001C7A")]
			[Address(RVA = "0x9506E0", Offset = "0x94FAE0", VA = "0x109506E0")]
			internal void Remove(T e)
			{
			}

			// Token: 0x04000FD2 RID: 4050
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000FD2")]
			private T[] m_array;
		}

		// Token: 0x0200032C RID: 812
		[Token(Token = "0x200032C")]
		internal class WorkStealingQueue
		{
			// Token: 0x06001C7B RID: 7291 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001C7B")]
			[Address(RVA = "0x9EA780", Offset = "0x9E9B80", VA = "0x109EA780")]
			public void LocalPush(IThreadPoolWorkItem obj)
			{
			}

			// Token: 0x06001C7C RID: 7292 RVA: 0x000128E8 File Offset: 0x00010AE8
			[Token(Token = "0x6001C7C")]
			[Address(RVA = "0x9EA1D0", Offset = "0x9E95D0", VA = "0x109EA1D0")]
			public bool LocalFindAndPop(IThreadPoolWorkItem obj)
			{
				return default(bool);
			}

			// Token: 0x06001C7D RID: 7293 RVA: 0x00012900 File Offset: 0x00010B00
			[Token(Token = "0x6001C7D")]
			[Address(RVA = "0x9EA4B0", Offset = "0x9E98B0", VA = "0x109EA4B0")]
			public bool LocalPop(out IThreadPoolWorkItem obj)
			{
				return default(bool);
			}

			// Token: 0x06001C7E RID: 7294 RVA: 0x00012918 File Offset: 0x00010B18
			[Token(Token = "0x6001C7E")]
			[Address(RVA = "0x9EADB0", Offset = "0x9EA1B0", VA = "0x109EADB0")]
			public bool TrySteal(out IThreadPoolWorkItem obj, ref bool missedSteal)
			{
				return default(bool);
			}

			// Token: 0x06001C7F RID: 7295 RVA: 0x00012930 File Offset: 0x00010B30
			[Token(Token = "0x6001C7F")]
			[Address(RVA = "0x9EAB70", Offset = "0x9E9F70", VA = "0x109EAB70")]
			private bool TrySteal(out IThreadPoolWorkItem obj, ref bool missedSteal, int millisecondsTimeout)
			{
				return default(bool);
			}

			// Token: 0x06001C80 RID: 7296 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001C80")]
			[Address(RVA = "0x9EADD0", Offset = "0x9EA1D0", VA = "0x109EADD0")]
			public WorkStealingQueue()
			{
			}

			// Token: 0x04000FD3 RID: 4051
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000FD3")]
			internal IThreadPoolWorkItem[] m_array;

			// Token: 0x04000FD4 RID: 4052
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000FD4")]
			private int m_mask;

			// Token: 0x04000FD5 RID: 4053
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000FD5")]
			private int m_headIndex;

			// Token: 0x04000FD6 RID: 4054
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000FD6")]
			private int m_tailIndex;

			// Token: 0x04000FD7 RID: 4055
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000FD7")]
			private SpinLock m_foreignLock;
		}

		// Token: 0x0200032D RID: 813
		[Token(Token = "0x200032D")]
		internal class QueueSegment
		{
			// Token: 0x06001C81 RID: 7297 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001C81")]
			[Address(RVA = "0x9D4080", Offset = "0x9D3480", VA = "0x109D4080")]
			private void GetIndexes(out int upper, out int lower)
			{
			}

			// Token: 0x06001C82 RID: 7298 RVA: 0x00012948 File Offset: 0x00010B48
			[Token(Token = "0x6001C82")]
			[Address(RVA = "0x9D4020", Offset = "0x9D3420", VA = "0x109D4020")]
			private bool CompareExchangeIndexes(ref int prevUpper, int newUpper, ref int prevLower, int newLower)
			{
				return default(bool);
			}

			// Token: 0x06001C83 RID: 7299 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001C83")]
			[Address(RVA = "0x9D4290", Offset = "0x9D3690", VA = "0x109D4290")]
			[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B740", Offset = "0x1AB40")]
			public QueueSegment()
			{
			}

			// Token: 0x06001C84 RID: 7300 RVA: 0x00012960 File Offset: 0x00010B60
			[Token(Token = "0x6001C84")]
			[Address(RVA = "0x9D40B0", Offset = "0x9D34B0", VA = "0x109D40B0")]
			public bool IsUsedUp()
			{
				return default(bool);
			}

			// Token: 0x06001C85 RID: 7301 RVA: 0x00012978 File Offset: 0x00010B78
			[Token(Token = "0x6001C85")]
			[Address(RVA = "0x9D41E0", Offset = "0x9D35E0", VA = "0x109D41E0")]
			public bool TryEnqueue(IThreadPoolWorkItem node)
			{
				return default(bool);
			}

			// Token: 0x06001C86 RID: 7302 RVA: 0x00012990 File Offset: 0x00010B90
			[Token(Token = "0x6001C86")]
			[Address(RVA = "0x9D40F0", Offset = "0x9D34F0", VA = "0x109D40F0")]
			public bool TryDequeue(out IThreadPoolWorkItem node)
			{
				return default(bool);
			}

			// Token: 0x04000FD8 RID: 4056
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000FD8")]
			internal readonly IThreadPoolWorkItem[] nodes;

			// Token: 0x04000FD9 RID: 4057
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000FD9")]
			private int indexes;

			// Token: 0x04000FDA RID: 4058
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000FDA")]
			public ThreadPoolWorkQueue.QueueSegment Next;
		}
	}
}
