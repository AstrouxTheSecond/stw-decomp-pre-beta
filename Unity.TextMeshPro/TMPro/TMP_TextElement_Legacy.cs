using System;
using Cpp2IlInjected;

namespace TMPro
{
	// Token: 0x02000084 RID: 132
	[Token(Token = "0x2000055")]
	[Serializable]
	public class TMP_TextElement_Legacy
	{
		// Token: 0x060004F7 RID: 1271 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000485")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public TMP_TextElement_Legacy()
		{
		}

		// Token: 0x040004C5 RID: 1221
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000432")]
		public int id;

		// Token: 0x040004C6 RID: 1222
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000433")]
		public float x;

		// Token: 0x040004C7 RID: 1223
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000434")]
		public float y;

		// Token: 0x040004C8 RID: 1224
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000435")]
		public float width;

		// Token: 0x040004C9 RID: 1225
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000436")]
		public float height;

		// Token: 0x040004CA RID: 1226
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000437")]
		public float xOffset;

		// Token: 0x040004CB RID: 1227
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000438")]
		public float yOffset;

		// Token: 0x040004CC RID: 1228
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000439")]
		public float xAdvance;

		// Token: 0x040004CD RID: 1229
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400043A")]
		public float scale;
	}
}
