using System;
using Cpp2IlInjected;

namespace System.IO
{
	// Token: 0x020002A7 RID: 679
	[Token(Token = "0x20002A7")]
	internal enum MonoFileType
	{
		// Token: 0x04000C74 RID: 3188
		[Token(Token = "0x4000C74")]
		Unknown,
		// Token: 0x04000C75 RID: 3189
		[Token(Token = "0x4000C75")]
		Disk,
		// Token: 0x04000C76 RID: 3190
		[Token(Token = "0x4000C76")]
		Char,
		// Token: 0x04000C77 RID: 3191
		[Token(Token = "0x4000C77")]
		Pipe,
		// Token: 0x04000C78 RID: 3192
		[Token(Token = "0x4000C78")]
		Remote = 32768
	}
}
