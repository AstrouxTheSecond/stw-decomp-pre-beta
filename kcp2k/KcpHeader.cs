using System;
using Cpp2IlInjected;

namespace kcp2k
{
	// Token: 0x02000008 RID: 8
	[Token(Token = "0x2000008")]
	public enum KcpHeader : byte
	{
		// Token: 0x04000020 RID: 32
		[Token(Token = "0x4000020")]
		Handshake = 1,
		// Token: 0x04000021 RID: 33
		[Token(Token = "0x4000021")]
		Ping,
		// Token: 0x04000022 RID: 34
		[Token(Token = "0x4000022")]
		Data,
		// Token: 0x04000023 RID: 35
		[Token(Token = "0x4000023")]
		Disconnect
	}
}
