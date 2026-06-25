using System;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x0200001B RID: 27
	[Token(Token = "0x200001B")]
	public struct CommandMessage : NetworkMessage
	{
		// Token: 0x0400001A RID: 26
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400001A")]
		public uint netId;

		// Token: 0x0400001B RID: 27
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400001B")]
		public byte componentIndex;

		// Token: 0x0400001C RID: 28
		[FieldOffset(Offset = "0x6")]
		[Token(Token = "0x400001C")]
		public ushort functionHash;

		// Token: 0x0400001D RID: 29
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400001D")]
		public ArraySegment<byte> payload;
	}
}
