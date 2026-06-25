using System;
using Cpp2IlInjected;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000064 RID: 100
	[Token(Token = "0x200003D")]
	[Serializable]
	public class TMP_Sprite : TMP_TextElement_Legacy
	{
		// Token: 0x06000312 RID: 786 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B6")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public TMP_Sprite()
		{
		}

		// Token: 0x04000311 RID: 785
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40002A3")]
		public string name;

		// Token: 0x04000312 RID: 786
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40002A4")]
		public int hashCode;

		// Token: 0x04000313 RID: 787
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40002A5")]
		public int unicode;

		// Token: 0x04000314 RID: 788
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40002A6")]
		public Vector2 pivot;

		// Token: 0x04000315 RID: 789
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40002A7")]
		public Sprite sprite;
	}
}
