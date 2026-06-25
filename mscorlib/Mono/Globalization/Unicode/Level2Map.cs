using System;
using Cpp2IlInjected;

namespace Mono.Globalization.Unicode
{
	// Token: 0x02000023 RID: 35
	[Token(Token = "0x2000023")]
	internal class Level2Map
	{
		// Token: 0x0600007A RID: 122 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600007A")]
		[Address(RVA = "0x8A0C00", Offset = "0x8A0000", VA = "0x108A0C00")]
		public Level2Map(byte source, byte replace)
		{
		}

		// Token: 0x0400005F RID: 95
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400005F")]
		public byte Source;

		// Token: 0x04000060 RID: 96
		[FieldOffset(Offset = "0x9")]
		[Token(Token = "0x4000060")]
		public byte Replace;
	}
}
