using System;
using Cpp2IlInjected;

namespace System.Threading
{
	// Token: 0x0200032E RID: 814
	[Token(Token = "0x200032E")]
	internal sealed class ThreadPoolWorkQueueThreadLocals
	{
		// Token: 0x06001C87 RID: 7303 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C87")]
		[Address(RVA = "0x9D60B0", Offset = "0x9D54B0", VA = "0x109D60B0")]
		public ThreadPoolWorkQueueThreadLocals(ThreadPoolWorkQueue tpq)
		{
		}

		// Token: 0x06001C88 RID: 7304 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C88")]
		[Address(RVA = "0x9D5ED0", Offset = "0x9D52D0", VA = "0x109D5ED0")]
		private void CleanUp()
		{
		}

		// Token: 0x06001C89 RID: 7305 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C89")]
		[Address(RVA = "0x9D5FD0", Offset = "0x9D53D0", VA = "0x109D5FD0", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x04000FDB RID: 4059
		[Token(Token = "0x4000FDB")]
		[ThreadStatic]
		public static ThreadPoolWorkQueueThreadLocals threadLocals;

		// Token: 0x04000FDC RID: 4060
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000FDC")]
		public readonly ThreadPoolWorkQueue workQueue;

		// Token: 0x04000FDD RID: 4061
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000FDD")]
		public readonly ThreadPoolWorkQueue.WorkStealingQueue workStealingQueue;

		// Token: 0x04000FDE RID: 4062
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000FDE")]
		public readonly Random random;
	}
}
