using System;
using System.Net.Sockets;
using Cpp2IlInjected;

namespace kcp2k
{
	// Token: 0x02000004 RID: 4
	[Token(Token = "0x2000004")]
	public static class Extensions
	{
		// Token: 0x06000003 RID: 3 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000003")]
		[Address(RVA = "0x10212B0", Offset = "0x10206B0", VA = "0x110212B0")]
		public static void SetReceiveBufferToOSLimit(this Socket socket, int stepSize = 1024, int attempts = 100000)
		{
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000004")]
		[Address(RVA = "0x1021390", Offset = "0x1020790", VA = "0x11021390")]
		public static void SetSendBufferToOSLimit(this Socket socket, int stepSize = 1024, int attempts = 100000)
		{
		}
	}
}
