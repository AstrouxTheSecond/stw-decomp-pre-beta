using System;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x02000013 RID: 19
	[Token(Token = "0x2000013")]
	public class LocalConnectionToClient : NetworkConnectionToClient
	{
		// Token: 0x06000023 RID: 35 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000023")]
		[Address(RVA = "0x62E5B0", Offset = "0x62D9B0", VA = "0x1062E5B0")]
		public LocalConnectionToClient()
		{
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000024 RID: 36 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x17000002")]
		public override string address
		{
			[Token(Token = "0x6000024")]
			[Address(RVA = "0x62E5D0", Offset = "0x62D9D0", VA = "0x1062E5D0", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000025")]
		[Address(RVA = "0x62E520", Offset = "0x62D920", VA = "0x1062E520", Slot = "5")]
		internal override void Send(ArraySegment<byte> segment, int channelId = 0)
		{
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000020B8 File Offset: 0x000002B8
		[Token(Token = "0x6000026")]
		[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "8")]
		internal override bool IsAlive(float timeout)
		{
			return default(bool);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000027")]
		[Address(RVA = "0x62E480", Offset = "0x62D880", VA = "0x1062E480")]
		internal void DisconnectInternal()
		{
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000028")]
		[Address(RVA = "0x62E4A0", Offset = "0x62D8A0", VA = "0x1062E4A0", Slot = "9")]
		public override void Disconnect()
		{
		}

		// Token: 0x0400000E RID: 14
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x400000E")]
		internal LocalConnectionToServer connectionToServer;
	}
}
