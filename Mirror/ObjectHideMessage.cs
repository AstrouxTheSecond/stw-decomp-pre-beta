using System;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x02000023 RID: 35
	[Token(Token = "0x2000023")]
	public struct ObjectHideMessage : NetworkMessage
	{
		// Token: 0x04000030 RID: 48
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000030")]
		public uint netId;
	}
}
