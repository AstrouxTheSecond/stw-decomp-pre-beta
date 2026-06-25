using System;
using Cpp2IlInjected;

namespace System.Threading
{
	// Token: 0x0200033A RID: 826
	[Token(Token = "0x200033A")]
	internal class LockQueue
	{
		// Token: 0x06001CD4 RID: 7380 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001CD4")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		public LockQueue(ReaderWriterLock rwlock)
		{
		}

		// Token: 0x06001CD5 RID: 7381 RVA: 0x00012CF0 File Offset: 0x00010EF0
		[Token(Token = "0x6001CD5")]
		[Address(RVA = "0x886810", Offset = "0x885C10", VA = "0x10886810")]
		public bool Wait(int timeout)
		{
			return default(bool);
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06001CD6 RID: 7382 RVA: 0x00012D08 File Offset: 0x00010F08
		[Token(Token = "0x170003EA")]
		public bool IsEmpty
		{
			[Token(Token = "0x6001CD6")]
			[Address(RVA = "0x8869B0", Offset = "0x885DB0", VA = "0x108869B0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06001CD7 RID: 7383 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001CD7")]
		[Address(RVA = "0x886700", Offset = "0x885B00", VA = "0x10886700")]
		public void Pulse()
		{
		}

		// Token: 0x04001000 RID: 4096
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001000")]
		private ReaderWriterLock rwlock;

		// Token: 0x04001001 RID: 4097
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001001")]
		private int lockCount;
	}
}
