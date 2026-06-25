using System;
using System.Net;
using Cpp2IlInjected;

namespace kcp2k
{
	// Token: 0x0200000E RID: 14
	[Token(Token = "0x200000C")]
	public struct KcpServerConnection
	{
		// Token: 0x06000044 RID: 68 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600003D")]
		[Address(RVA = "0x1D0760", Offset = "0x1CFB60", VA = "0x101D0760")]
		public KcpServerConnection(KcpPeer peer, EndPoint remoteEndPoint)
		{
		}

		// Token: 0x0400004C RID: 76
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000045")]
		public readonly KcpPeer peer;

		// Token: 0x0400004D RID: 77
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000046")]
		public readonly EndPoint remoteEndPoint;
	}
}
