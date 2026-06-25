using System;
using System.Threading;
using Cpp2IlInjected;

namespace System.IO
{
	// Token: 0x020002A6 RID: 678
	[Token(Token = "0x20002A6")]
	internal class FileStreamAsyncResult : IAsyncResult
	{
		// Token: 0x060017FC RID: 6140 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017FC")]
		[Address(RVA = "0x7E9880", Offset = "0x7E8C80", VA = "0x107E9880")]
		public FileStreamAsyncResult(AsyncCallback cb, object state)
		{
		}

		// Token: 0x060017FD RID: 6141 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017FD")]
		[Address(RVA = "0x7E9800", Offset = "0x7E8C00", VA = "0x107E9800")]
		private static void CBWrapper(IAsyncResult ares)
		{
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x060017FE RID: 6142 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170002D8")]
		public object AsyncState
		{
			[Token(Token = "0x60017FE")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "6")]
			get
			{
				return null;
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x060017FF RID: 6143 RVA: 0x000100E0 File Offset: 0x0000E2E0
		[Token(Token = "0x170002D9")]
		public bool CompletedSynchronously
		{
			[Token(Token = "0x60017FF")]
			[Address(RVA = "0x1A2100", Offset = "0x1A1500", VA = "0x101A2100", Slot = "7")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06001800 RID: 6144 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170002DA")]
		public WaitHandle AsyncWaitHandle
		{
			[Token(Token = "0x6001800")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06001801 RID: 6145 RVA: 0x000100F8 File Offset: 0x0000E2F8
		[Token(Token = "0x170002DB")]
		public bool IsCompleted
		{
			[Token(Token = "0x6001801")]
			[Address(RVA = "0x31F630", Offset = "0x31EA30", VA = "0x1031F630", Slot = "4")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x04000C6A RID: 3178
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000C6A")]
		private object state;

		// Token: 0x04000C6B RID: 3179
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000C6B")]
		private bool completed;

		// Token: 0x04000C6C RID: 3180
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000C6C")]
		private ManualResetEvent wh;

		// Token: 0x04000C6D RID: 3181
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000C6D")]
		private AsyncCallback cb;

		// Token: 0x04000C6E RID: 3182
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000C6E")]
		private bool completedSynch;

		// Token: 0x04000C6F RID: 3183
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000C6F")]
		public int Count;

		// Token: 0x04000C70 RID: 3184
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000C70")]
		public int OriginalCount;

		// Token: 0x04000C71 RID: 3185
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000C71")]
		public int BytesRead;

		// Token: 0x04000C72 RID: 3186
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000C72")]
		private AsyncCallback realcb;
	}
}
