using System;
using Cpp2IlInjected;

namespace System.IO
{
	// Token: 0x020002AA RID: 682
	[Token(Token = "0x20002AA")]
	internal struct MonoIOStat
	{
		// Token: 0x04000C96 RID: 3222
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000C96")]
		public FileAttributes fileAttributes;

		// Token: 0x04000C97 RID: 3223
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000C97")]
		public long Length;

		// Token: 0x04000C98 RID: 3224
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000C98")]
		public long CreationTime;

		// Token: 0x04000C99 RID: 3225
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000C99")]
		public long LastAccessTime;

		// Token: 0x04000C9A RID: 3226
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000C9A")]
		public long LastWriteTime;
	}
}
