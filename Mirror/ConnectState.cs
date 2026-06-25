using System;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x0200002E RID: 46
	[Token(Token = "0x200002D")]
	public enum ConnectState
	{
		// Token: 0x0400004D RID: 77
		[Token(Token = "0x400004B")]
		None,
		// Token: 0x0400004E RID: 78
		[Token(Token = "0x400004C")]
		Connecting,
		// Token: 0x0400004F RID: 79
		[Token(Token = "0x400004D")]
		Connected,
		// Token: 0x04000050 RID: 80
		[Token(Token = "0x400004E")]
		Disconnecting,
		// Token: 0x04000051 RID: 81
		[Token(Token = "0x400004F")]
		Disconnected
	}
}
