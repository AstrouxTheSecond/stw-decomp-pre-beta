using System;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x0200003C RID: 60
	[Token(Token = "0x2000034")]
	public struct NetworkIdentitySerialization
	{
		// Token: 0x0400009C RID: 156
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400008B")]
		public int tick;

		// Token: 0x0400009D RID: 157
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400008C")]
		public NetworkWriter ownerWriter;

		// Token: 0x0400009E RID: 158
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400008D")]
		public NetworkWriter observersWriter;
	}
}
