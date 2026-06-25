using System;
using Cpp2IlInjected;
using UnityEngine.TextCore;

namespace TMPro
{
	// Token: 0x0200000B RID: 11
	[Token(Token = "0x200000B")]
	[Serializable]
	public class TMP_Character : TMP_TextElement
	{
		// Token: 0x0600002E RID: 46 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600002E")]
		[Address(RVA = "0x2B5530", Offset = "0x2B4930", VA = "0x102B5530")]
		public TMP_Character()
		{
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600002F")]
		[Address(RVA = "0x2B54E0", Offset = "0x2B48E0", VA = "0x102B54E0")]
		public TMP_Character(uint unicode, Glyph glyph)
		{
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000030")]
		[Address(RVA = "0x2B5490", Offset = "0x2B4890", VA = "0x102B5490")]
		public TMP_Character(uint unicode, TMP_FontAsset fontAsset, Glyph glyph)
		{
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000031")]
		[Address(RVA = "0x2B5550", Offset = "0x2B4950", VA = "0x102B5550")]
		internal TMP_Character(uint unicode, uint glyphIndex)
		{
		}
	}
}
