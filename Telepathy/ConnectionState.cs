using System;
using System.Net.Sockets;
using System.Threading;
using Cpp2IlInjected;

namespace Telepathy
{
	// Token: 0x02000007 RID: 7
	[Token(Token = "0x2000005")]
	public class ConnectionState
	{
		// Token: 0x06000012 RID: 18 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600000E")]
		[Address(RVA = "0x1043D00", Offset = "0x1043100", VA = "0x11043D00")]
		public ConnectionState(TcpClient client, int MaxMessageSize)
		{
		}

		// Token: 0x04000012 RID: 18
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400000E")]
		public TcpClient client;

		// Token: 0x04000013 RID: 19
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400000F")]
		public readonly MagnificentSendPipe sendPipe;

		// Token: 0x04000014 RID: 20
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000010")]
		public ManualResetEvent sendPending;
	}
}
