using System;
using System.IO;
using System.Threading;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x020001BF RID: 447
	[Token(Token = "0x20001BF")]
	internal class FtpAsyncResult : IAsyncResult
	{
		// Token: 0x060009AF RID: 2479 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009AF")]
		[Address(RVA = "0x609200", Offset = "0x608600", VA = "0x10609200")]
		public FtpAsyncResult(AsyncCallback callback, object state)
		{
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x060009B0 RID: 2480 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001BC")]
		public object AsyncState
		{
			[Token(Token = "0x60009B0")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00", Slot = "6")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x060009B1 RID: 2481 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001BD")]
		public WaitHandle AsyncWaitHandle
		{
			[Token(Token = "0x60009B1")]
			[Address(RVA = "0x609260", Offset = "0x608660", VA = "0x10609260", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x060009B2 RID: 2482 RVA: 0x000055E0 File Offset: 0x000037E0
		[Token(Token = "0x170001BE")]
		public bool CompletedSynchronously
		{
			[Token(Token = "0x60009B2")]
			[Address(RVA = "0x39FE00", Offset = "0x39F200", VA = "0x1039FE00", Slot = "7")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x060009B3 RID: 2483 RVA: 0x000055F8 File Offset: 0x000037F8
		[Token(Token = "0x170001BF")]
		public bool IsCompleted
		{
			[Token(Token = "0x60009B3")]
			[Address(RVA = "0x609370", Offset = "0x608770", VA = "0x10609370", Slot = "4")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x060009B4 RID: 2484 RVA: 0x00005610 File Offset: 0x00003810
		[Token(Token = "0x170001C0")]
		internal bool GotException
		{
			[Token(Token = "0x60009B4")]
			[Address(RVA = "0x609360", Offset = "0x608760", VA = "0x10609360")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x060009B5 RID: 2485 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001C1")]
		internal Exception Exception
		{
			[Token(Token = "0x60009B5")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x060009B6 RID: 2486 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001C2")]
		internal FtpWebResponse Response
		{
			[Token(Token = "0x60009B6")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001C3 RID: 451
		// (set) Token: 0x060009B7 RID: 2487 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001C3")]
		internal Stream Stream
		{
			[Token(Token = "0x60009B7")]
			[Address(RVA = "0x211350", Offset = "0x210750", VA = "0x10211350")]
			set
			{
			}
		}

		// Token: 0x060009B8 RID: 2488 RVA: 0x00005628 File Offset: 0x00003828
		[Token(Token = "0x60009B8")]
		[Address(RVA = "0x6091B0", Offset = "0x6085B0", VA = "0x106091B0")]
		internal bool WaitUntilComplete(int timeout, bool exitContext)
		{
			return default(bool);
		}

		// Token: 0x060009B9 RID: 2489 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009B9")]
		[Address(RVA = "0x6090D0", Offset = "0x6084D0", VA = "0x106090D0")]
		internal void SetCompleted(bool synch, Exception exc, FtpWebResponse response)
		{
		}

		// Token: 0x060009BA RID: 2490 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009BA")]
		[Address(RVA = "0x609090", Offset = "0x608490", VA = "0x10609090")]
		internal void SetCompleted(bool synch, FtpWebResponse response)
		{
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009BB")]
		[Address(RVA = "0x6090B0", Offset = "0x6084B0", VA = "0x106090B0")]
		internal void SetCompleted(bool synch, Exception exc)
		{
		}

		// Token: 0x060009BC RID: 2492 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009BC")]
		[Address(RVA = "0x608FB0", Offset = "0x6083B0", VA = "0x10608FB0")]
		internal void DoCallback()
		{
		}

		// Token: 0x040006A3 RID: 1699
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40006A3")]
		private FtpWebResponse response;

		// Token: 0x040006A4 RID: 1700
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40006A4")]
		private ManualResetEvent waitHandle;

		// Token: 0x040006A5 RID: 1701
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40006A5")]
		private Exception exception;

		// Token: 0x040006A6 RID: 1702
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40006A6")]
		private AsyncCallback callback;

		// Token: 0x040006A7 RID: 1703
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40006A7")]
		private Stream stream;

		// Token: 0x040006A8 RID: 1704
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40006A8")]
		private object state;

		// Token: 0x040006A9 RID: 1705
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40006A9")]
		private bool completed;

		// Token: 0x040006AA RID: 1706
		[FieldOffset(Offset = "0x21")]
		[Token(Token = "0x40006AA")]
		private bool synch;

		// Token: 0x040006AB RID: 1707
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40006AB")]
		private object locker;
	}
}
