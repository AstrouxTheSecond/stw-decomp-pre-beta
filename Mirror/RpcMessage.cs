using System;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x0200001C RID: 28
	[Token(Token = "0x200001C")]
	public struct RpcMessage : NetworkMessage
	{
		// Token: 0x0400001E RID: 30
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400001E")]
		public uint netId;

		// Token: 0x0400001F RID: 31
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400001F")]
		public byte componentIndex;

		// Token: 0x04000020 RID: 32
		[FieldOffset(Offset = "0x6")]
		[Token(Token = "0x4000020")]
		public ushort functionHash;

		// Token: 0x04000021 RID: 33
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000021")]
		public ArraySegment<byte> payload;
	}
}
