using System;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x02000038 RID: 56
	[Token(Token = "0x2000031")]
	public class NetworkConnectionToServer : NetworkConnection
	{
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000118 RID: 280 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x17000025")]
		public override string address
		{
			[Token(Token = "0x6000103")]
			[Address(RVA = "0x63C490", Offset = "0x63B890", VA = "0x1063C490", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000104")]
		[Address(RVA = "0x63C410", Offset = "0x63B810", VA = "0x1063C410", Slot = "6")]
		protected override void SendToTransport(ArraySegment<byte> segment, int channelId = 0)
		{
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000105")]
		[Address(RVA = "0x63C390", Offset = "0x63B790", VA = "0x1063C390", Slot = "9")]
		public override void Disconnect()
		{
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000106")]
		[Address(RVA = "0x63C480", Offset = "0x63B880", VA = "0x1063C480")]
		public NetworkConnectionToServer()
		{
		}
	}
}
