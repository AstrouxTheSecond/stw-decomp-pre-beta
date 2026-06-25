using System;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x02000026 RID: 38
	[Token(Token = "0x2000026")]
	public struct NetworkPongMessage : NetworkMessage
	{
		// Token: 0x04000034 RID: 52
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000034")]
		public double clientTime;

		// Token: 0x04000035 RID: 53
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000035")]
		public double serverTime;
	}
}
