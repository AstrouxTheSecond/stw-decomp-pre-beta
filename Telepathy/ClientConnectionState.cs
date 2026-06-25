using System;
using System.Threading;
using Cpp2IlInjected;

namespace Telepathy
{
	// Token: 0x02000002 RID: 2
	[Token(Token = "0x2000002")]
	internal class ClientConnectionState : ConnectionState
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000001")]
		public bool Connected
		{
			[Token(Token = "0x6000001")]
			[Address(RVA = "0x1042F40", Offset = "0x1042340", VA = "0x11042F40")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000002")]
		[Address(RVA = "0x1042ED0", Offset = "0x10422D0", VA = "0x11042ED0")]
		public ClientConnectionState(int MaxMessageSize)
		{
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000003")]
		[Address(RVA = "0x1042E70", Offset = "0x1042270", VA = "0x11042E70")]
		public void Dispose()
		{
		}

		// Token: 0x04000001 RID: 1
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000001")]
		public Thread receiveThread;

		// Token: 0x04000002 RID: 2
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000002")]
		public bool Connecting;

		// Token: 0x04000003 RID: 3
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000003")]
		public readonly MagnificentReceivePipe receivePipe;
	}
}
