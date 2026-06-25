using System;
using Cpp2IlInjected;

namespace kcp2k
{
	// Token: 0x02000009 RID: 9
	[Token(Token = "0x2000009")]
	internal enum KcpState
	{
		// Token: 0x04000025 RID: 37
		[Token(Token = "0x4000025")]
		Connected,
		// Token: 0x04000026 RID: 38
		[Token(Token = "0x4000026")]
		Authenticated,
		// Token: 0x04000027 RID: 39
		[Token(Token = "0x4000027")]
		Disconnected
	}
}
