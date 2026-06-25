using System;
using System.Net.Sockets;
using System.Threading;
using Cpp2IlInjected;

namespace Telepathy
{
	// Token: 0x02000014 RID: 20
	[Token(Token = "0x200000D")]
	public static class ThreadFunctions
	{
		// Token: 0x0600003E RID: 62 RVA: 0x00002294 File Offset: 0x00000494
		[Token(Token = "0x6000030")]
		[Address(RVA = "0x1046EE0", Offset = "0x10462E0", VA = "0x11046EE0")]
		public static bool SendMessagesBlocking(NetworkStream stream, byte[] payload, int packetSize)
		{
			return default(bool);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x000022AC File Offset: 0x000004AC
		[Token(Token = "0x6000031")]
		[Address(RVA = "0x1046520", Offset = "0x1045920", VA = "0x11046520")]
		public static bool ReadMessageBlocking(NetworkStream stream, int MaxMessageSize, byte[] headerBuffer, byte[] payloadBuffer, out int size)
		{
			return default(bool);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000032")]
		[Address(RVA = "0x1046760", Offset = "0x1045B60", VA = "0x11046760")]
		public static void ReceiveLoop(int connectionId, TcpClient client, int MaxMessageSize, MagnificentReceivePipe receivePipe, int QueueLimit)
		{
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000033")]
		[Address(RVA = "0x1046B90", Offset = "0x1045F90", VA = "0x11046B90")]
		public static void SendLoop(int connectionId, TcpClient client, MagnificentSendPipe sendPipe, ManualResetEvent sendPending)
		{
		}
	}
}
