using System;
using Cpp2IlInjected;

namespace TMPro
{
	// Token: 0x0200002C RID: 44
	[Token(Token = "0x200001F")]
	public struct KerningPairKey
	{
		// Token: 0x06000149 RID: 329 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600011E")]
		[Address(RVA = "0x2B0CC0", Offset = "0x2B00C0", VA = "0x102B0CC0")]
		public KerningPairKey(uint ascii_left, uint ascii_right)
		{
		}

		// Token: 0x04000118 RID: 280
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000ED")]
		public uint ascii_Left;

		// Token: 0x04000119 RID: 281
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40000EE")]
		public uint ascii_Right;

		// Token: 0x0400011A RID: 282
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000EF")]
		public uint key;
	}
}
