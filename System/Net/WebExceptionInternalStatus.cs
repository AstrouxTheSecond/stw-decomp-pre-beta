using System;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x0200017C RID: 380
	[Token(Token = "0x200017C")]
	internal enum WebExceptionInternalStatus
	{
		// Token: 0x04000591 RID: 1425
		[Token(Token = "0x4000591")]
		RequestFatal,
		// Token: 0x04000592 RID: 1426
		[Token(Token = "0x4000592")]
		ServicePointFatal,
		// Token: 0x04000593 RID: 1427
		[Token(Token = "0x4000593")]
		Recoverable,
		// Token: 0x04000594 RID: 1428
		[Token(Token = "0x4000594")]
		Isolated
	}
}
