using System;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x02000024 RID: 36
	[Token(Token = "0x2000024")]
	public struct EntityStateMessage : NetworkMessage
	{
		// Token: 0x04000031 RID: 49
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000031")]
		public uint netId;

		// Token: 0x04000032 RID: 50
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000032")]
		public ArraySegment<byte> payload;
	}
}
