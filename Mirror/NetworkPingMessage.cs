using System;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x02000025 RID: 37
	[Token(Token = "0x2000025")]
	public struct NetworkPingMessage : NetworkMessage
	{
		// Token: 0x06000032 RID: 50 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000032")]
		[Address(RVA = "0x619B50", Offset = "0x618F50", VA = "0x10619B50")]
		public NetworkPingMessage(double value)
		{
		}

		// Token: 0x04000033 RID: 51
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000033")]
		public double clientTime;
	}
}
