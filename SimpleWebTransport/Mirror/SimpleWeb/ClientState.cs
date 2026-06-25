using System;
using Cpp2IlInjected;

namespace Mirror.SimpleWeb
{
	// Token: 0x02000002 RID: 2
	[Token(Token = "0x2000002")]
	public enum ClientState
	{
		// Token: 0x04000002 RID: 2
		[Token(Token = "0x4000002")]
		NotConnected,
		// Token: 0x04000003 RID: 3
		[Token(Token = "0x4000003")]
		Connecting,
		// Token: 0x04000004 RID: 4
		[Token(Token = "0x4000004")]
		Connected,
		// Token: 0x04000005 RID: 5
		[Token(Token = "0x4000005")]
		Disconnecting
	}
}
