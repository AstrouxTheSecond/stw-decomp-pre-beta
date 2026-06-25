using System;
using System.IO;
using Cpp2IlInjected;

namespace System.Data.SqlTypes
{
	// Token: 0x020000B1 RID: 177
	[Token(Token = "0x20000B1")]
	internal abstract class SqlStreamChars
	{
		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000A0B RID: 2571
		[Token(Token = "0x17000164")]
		public abstract long Length { [Token(Token = "0x6000A0B")] [Address(Slot = "4")] get; }

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000A0C RID: 2572
		[Token(Token = "0x17000165")]
		public abstract long Position { [Token(Token = "0x6000A0C")] [Address(Slot = "5")] get; }

		// Token: 0x06000A0D RID: 2573
		[Token(Token = "0x6000A0D")]
		[Address(Slot = "6")]
		public abstract int Read(char[] buffer, int offset, int count);

		// Token: 0x06000A0E RID: 2574
		[Token(Token = "0x6000A0E")]
		[Address(Slot = "7")]
		public abstract long Seek(long offset, SeekOrigin origin);
	}
}
