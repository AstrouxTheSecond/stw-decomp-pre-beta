using System;
using Cpp2IlInjected;

namespace kcp2k
{
	// Token: 0x02000005 RID: 5
	[Token(Token = "0x2000005")]
	public enum KcpChannel : byte
	{
		// Token: 0x0400000A RID: 10
		[Token(Token = "0x400000A")]
		Reliable = 1,
		// Token: 0x0400000B RID: 11
		[Token(Token = "0x400000B")]
		Unreliable
	}
}
