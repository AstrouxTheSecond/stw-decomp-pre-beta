using System;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x02000087 RID: 135
	[Token(Token = "0x2000068")]
	public enum TransportError : byte
	{
		// Token: 0x04000174 RID: 372
		[Token(Token = "0x4000130")]
		DnsResolve,
		// Token: 0x04000175 RID: 373
		[Token(Token = "0x4000131")]
		Refused,
		// Token: 0x04000176 RID: 374
		[Token(Token = "0x4000132")]
		Timeout,
		// Token: 0x04000177 RID: 375
		[Token(Token = "0x4000133")]
		Congestion,
		// Token: 0x04000178 RID: 376
		[Token(Token = "0x4000134")]
		InvalidReceive,
		// Token: 0x04000179 RID: 377
		[Token(Token = "0x4000135")]
		InvalidSend,
		// Token: 0x0400017A RID: 378
		[Token(Token = "0x4000136")]
		ConnectionClosed,
		// Token: 0x0400017B RID: 379
		[Token(Token = "0x4000137")]
		Unexpected
	}
}
