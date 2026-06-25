using System;
using Cpp2IlInjected;

namespace System.Threading
{
	// Token: 0x02000014 RID: 20
	[Token(Token = "0x2000014")]
	internal class ReaderWriterCount
	{
		// Token: 0x06000046 RID: 70 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000046")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public ReaderWriterCount()
		{
		}

		// Token: 0x04000004 RID: 4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000004")]
		public long lockID;

		// Token: 0x04000005 RID: 5
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000005")]
		public int readercount;

		// Token: 0x04000006 RID: 6
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000006")]
		public int writercount;

		// Token: 0x04000007 RID: 7
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000007")]
		public int upgradecount;

		// Token: 0x04000008 RID: 8
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000008")]
		public ReaderWriterCount next;
	}
}
