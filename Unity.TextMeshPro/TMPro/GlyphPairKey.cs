using System;
using Cpp2IlInjected;

namespace TMPro
{
	// Token: 0x0200003C RID: 60
	[Token(Token = "0x200002A")]
	public struct GlyphPairKey
	{
		// Token: 0x06000197 RID: 407 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600015E")]
		[Address(RVA = "0x2B0950", Offset = "0x2AFD50", VA = "0x102B0950")]
		public GlyphPairKey(uint firstGlyphIndex, uint secondGlyphIndex)
		{
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600015F")]
		[Address(RVA = "0x2B0970", Offset = "0x2AFD70", VA = "0x102B0970")]
		internal GlyphPairKey(TMP_GlyphPairAdjustmentRecord record)
		{
		}

		// Token: 0x04000146 RID: 326
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400010F")]
		public uint firstGlyphIndex;

		// Token: 0x04000147 RID: 327
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000110")]
		public uint secondGlyphIndex;

		// Token: 0x04000148 RID: 328
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000111")]
		public uint key;
	}
}
