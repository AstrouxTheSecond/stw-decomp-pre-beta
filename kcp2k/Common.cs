using System;
using System.Net;
using System.Net.Sockets;
using Cpp2IlInjected;

namespace kcp2k
{
	// Token: 0x02000002 RID: 2
	[Token(Token = "0x2000002")]
	public static class Common
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000001")]
		[Address(RVA = "0x1021170", Offset = "0x1020570", VA = "0x11021170")]
		public static bool ResolveHostname(string hostname, out IPAddress[] addresses)
		{
			return default(bool);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000002")]
		[Address(RVA = "0x1020E50", Offset = "0x1020250", VA = "0x11020E50")]
		public static void MaximizeSocketBuffers(Socket socket)
		{
		}
	}
}
