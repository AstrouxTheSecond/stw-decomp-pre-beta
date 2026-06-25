using System;
using Cpp2IlInjected;

namespace kcp2k
{
	// Token: 0x02000003 RID: 3
	[Token(Token = "0x2000003")]
	public enum ErrorCode : byte
	{
		// Token: 0x04000002 RID: 2
		[Token(Token = "0x4000002")]
		DnsResolve,
		// Token: 0x04000003 RID: 3
		[Token(Token = "0x4000003")]
		Timeout,
		// Token: 0x04000004 RID: 4
		[Token(Token = "0x4000004")]
		Congestion,
		// Token: 0x04000005 RID: 5
		[Token(Token = "0x4000005")]
		InvalidReceive,
		// Token: 0x04000006 RID: 6
		[Token(Token = "0x4000006")]
		InvalidSend,
		// Token: 0x04000007 RID: 7
		[Token(Token = "0x4000007")]
		ConnectionClosed,
		// Token: 0x04000008 RID: 8
		[Token(Token = "0x4000008")]
		Unexpected
	}
}
