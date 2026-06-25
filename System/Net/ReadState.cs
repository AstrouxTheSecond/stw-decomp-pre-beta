using System;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x020001DD RID: 477
	[Token(Token = "0x20001DD")]
	internal enum ReadState
	{
		// Token: 0x0400078D RID: 1933
		[Token(Token = "0x400078D")]
		None,
		// Token: 0x0400078E RID: 1934
		[Token(Token = "0x400078E")]
		Status,
		// Token: 0x0400078F RID: 1935
		[Token(Token = "0x400078F")]
		Headers,
		// Token: 0x04000790 RID: 1936
		[Token(Token = "0x4000790")]
		Content,
		// Token: 0x04000791 RID: 1937
		[Token(Token = "0x4000791")]
		Aborted
	}
}
