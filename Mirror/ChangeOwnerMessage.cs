using System;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x0200001F RID: 31
	[Token(Token = "0x200001F")]
	public struct ChangeOwnerMessage : NetworkMessage
	{
		// Token: 0x0400002C RID: 44
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400002C")]
		public uint netId;

		// Token: 0x0400002D RID: 45
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400002D")]
		public bool isOwner;

		// Token: 0x0400002E RID: 46
		[FieldOffset(Offset = "0x5")]
		[Token(Token = "0x400002E")]
		public bool isLocalPlayer;
	}
}
