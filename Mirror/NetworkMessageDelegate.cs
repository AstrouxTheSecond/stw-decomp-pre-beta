using System;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x0200007F RID: 127
	// (Invoke) Token: 0x060003C3 RID: 963
	[Token(Token = "0x2000060")]
	public delegate void NetworkMessageDelegate(NetworkConnection conn, NetworkReader reader, int channelId);
}
