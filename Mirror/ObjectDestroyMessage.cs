using System;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x02000022 RID: 34
	[Token(Token = "0x2000022")]
	public struct ObjectDestroyMessage : NetworkMessage
	{
		// Token: 0x0400002F RID: 47
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400002F")]
		public uint netId;
	}
}
