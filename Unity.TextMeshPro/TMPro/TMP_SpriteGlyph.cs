using System;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.TextCore;

namespace TMPro
{
	// Token: 0x0200006A RID: 106
	[Token(Token = "0x2000041")]
	[Serializable]
	public class TMP_SpriteGlyph : Glyph
	{
		// Token: 0x06000346 RID: 838 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002E0")]
		[Address(RVA = "0x1A92F0", Offset = "0x1A86F0", VA = "0x101A92F0")]
		public TMP_SpriteGlyph()
		{
		}

		// Token: 0x06000347 RID: 839 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002E1")]
		[Address(RVA = "0x1A9300", Offset = "0x1A8700", VA = "0x101A9300")]
		public TMP_SpriteGlyph(uint index, GlyphMetrics metrics, GlyphRect glyphRect, float scale, int atlasIndex)
		{
		}

		// Token: 0x06000348 RID: 840 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002E2")]
		[Address(RVA = "0x1A9380", Offset = "0x1A8780", VA = "0x101A9380")]
		public TMP_SpriteGlyph(uint index, GlyphMetrics metrics, GlyphRect glyphRect, float scale, int atlasIndex, Sprite sprite)
		{
		}

		// Token: 0x0400033A RID: 826
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40002B9")]
		public Sprite sprite;
	}
}
