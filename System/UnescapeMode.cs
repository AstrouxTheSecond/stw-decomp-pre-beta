using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x02000080 RID: 128
	[Token(Token = "0x2000080")]
	[Flags]
	internal enum UnescapeMode
	{
		// Token: 0x040001DB RID: 475
		[Token(Token = "0x40001DB")]
		CopyOnly = 0,
		// Token: 0x040001DC RID: 476
		[Token(Token = "0x40001DC")]
		Escape = 1,
		// Token: 0x040001DD RID: 477
		[Token(Token = "0x40001DD")]
		Unescape = 2,
		// Token: 0x040001DE RID: 478
		[Token(Token = "0x40001DE")]
		EscapeUnescape = 3,
		// Token: 0x040001DF RID: 479
		[Token(Token = "0x40001DF")]
		V1ToStringFlag = 4,
		// Token: 0x040001E0 RID: 480
		[Token(Token = "0x40001E0")]
		UnescapeAll = 8,
		// Token: 0x040001E1 RID: 481
		[Token(Token = "0x40001E1")]
		UnescapeAllOrThrow = 24
	}
}
