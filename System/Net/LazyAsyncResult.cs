using System;
using System.Threading;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x0200018D RID: 397
	[Token(Token = "0x200018D")]
	internal class LazyAsyncResult : IAsyncResult
	{
		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000885 RID: 2181 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700016E")]
		private static LazyAsyncResult.ThreadContext CurrentThreadContext
		{
			[Token(Token = "0x6000885")]
			[Address(RVA = "0x73DF70", Offset = "0x73D370", VA = "0x1073DF70")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000886")]
		[Address(RVA = "0x73DE40", Offset = "0x73D240", VA = "0x1073DE40")]
		internal LazyAsyncResult(object myObject, object myState, AsyncCallback myCallBack)
		{
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000887 RID: 2183 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700016F")]
		internal object AsyncObject
		{
			[Token(Token = "0x6000887")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000888 RID: 2184 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000170")]
		public object AsyncState
		{
			[Token(Token = "0x6000888")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "6")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000889 RID: 2185 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000171")]
		public WaitHandle AsyncWaitHandle
		{
			[Token(Token = "0x6000889")]
			[Address(RVA = "0x73DEB0", Offset = "0x73D2B0", VA = "0x1073DEB0", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x00004FE0 File Offset: 0x000031E0
		[Token(Token = "0x600088A")]
		[Address(RVA = "0x73D7D0", Offset = "0x73CBD0", VA = "0x1073D7D0")]
		private bool LazilyCreateEvent(out ManualResetEvent waitHandle)
		{
			return default(bool);
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x0600088B RID: 2187 RVA: 0x00004FF8 File Offset: 0x000031F8
		[Token(Token = "0x17000172")]
		public bool CompletedSynchronously
		{
			[Token(Token = "0x600088B")]
			[Address(RVA = "0x73DF40", Offset = "0x73D340", VA = "0x1073DF40", Slot = "7")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x0600088C RID: 2188 RVA: 0x00005010 File Offset: 0x00003210
		[Token(Token = "0x17000173")]
		public bool IsCompleted
		{
			[Token(Token = "0x600088C")]
			[Address(RVA = "0x73DFF0", Offset = "0x73D3F0", VA = "0x1073DFF0", Slot = "4")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x0600088D RID: 2189 RVA: 0x00005028 File Offset: 0x00003228
		[Token(Token = "0x17000174")]
		internal bool InternalPeekCompleted
		{
			[Token(Token = "0x600088D")]
			[Address(RVA = "0x73DFD0", Offset = "0x73D3D0", VA = "0x1073DFD0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600088E")]
		[Address(RVA = "0x73D970", Offset = "0x73CD70", VA = "0x1073D970")]
		protected void ProtectedInvokeCallback(object result, IntPtr userToken)
		{
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600088F")]
		[Address(RVA = "0x73D790", Offset = "0x73CB90", VA = "0x1073D790")]
		internal void InvokeCallback(object result)
		{
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000890")]
		[Address(RVA = "0x73D5E0", Offset = "0x73C9E0", VA = "0x1073D5E0", Slot = "8")]
		protected virtual void Complete(IntPtr userToken)
		{
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000891")]
		[Address(RVA = "0x73DD70", Offset = "0x73D170", VA = "0x1073DD70")]
		private void WorkerThreadComplete(object state)
		{
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000892")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "9")]
		protected virtual void Cleanup()
		{
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000893")]
		[Address(RVA = "0x73D770", Offset = "0x73CB70", VA = "0x1073D770")]
		internal object InternalWaitForCompletion()
		{
			return null;
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000894")]
		[Address(RVA = "0x73DB20", Offset = "0x73CF20", VA = "0x1073DB20")]
		private object WaitForCompletion(bool snap)
		{
			return null;
		}

		// Token: 0x040005E5 RID: 1509
		[Token(Token = "0x40005E5")]
		[ThreadStatic]
		private static LazyAsyncResult.ThreadContext t_ThreadContext;

		// Token: 0x040005E6 RID: 1510
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40005E6")]
		private object m_AsyncObject;

		// Token: 0x040005E7 RID: 1511
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40005E7")]
		private object m_AsyncState;

		// Token: 0x040005E8 RID: 1512
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40005E8")]
		private AsyncCallback m_AsyncCallback;

		// Token: 0x040005E9 RID: 1513
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40005E9")]
		private object m_Result;

		// Token: 0x040005EA RID: 1514
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40005EA")]
		private int m_IntCompleted;

		// Token: 0x040005EB RID: 1515
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40005EB")]
		private bool m_UserEvent;

		// Token: 0x040005EC RID: 1516
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40005EC")]
		private object m_Event;

		// Token: 0x0200018E RID: 398
		[Token(Token = "0x200018E")]
		private class ThreadContext
		{
			// Token: 0x06000895 RID: 2197 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000895")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public ThreadContext()
			{
			}

			// Token: 0x040005ED RID: 1517
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40005ED")]
			internal int m_NestedIOCount;
		}
	}
}
