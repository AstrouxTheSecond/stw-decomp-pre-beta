using System;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x02000002 RID: 2
	[Token(Token = "0x2000002")]
	internal struct QueuedMessage
	{
		// Token: 0x04000001 RID: 1
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000001")]
		public int connectionId;

		// Token: 0x04000002 RID: 2
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000002")]
		public byte[] bytes;

		// Token: 0x04000003 RID: 3
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000003")]
		public double time;
	}
}
