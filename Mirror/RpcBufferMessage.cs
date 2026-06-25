using System;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x0200001D RID: 29
	[Token(Token = "0x200001D")]
	public struct RpcBufferMessage : NetworkMessage
	{
		// Token: 0x04000022 RID: 34
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000022")]
		public ArraySegment<byte> payload;
	}
}
