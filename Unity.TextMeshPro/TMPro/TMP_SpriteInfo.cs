using System;
using Cpp2IlInjected;

namespace TMPro
{
	// Token: 0x02000099 RID: 153
	[Token(Token = "0x2000069")]
	public struct TMP_SpriteInfo
	{
		// Token: 0x04000548 RID: 1352
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004B3")]
		public int spriteIndex;

		// Token: 0x04000549 RID: 1353
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40004B4")]
		public int characterIndex;

		// Token: 0x0400054A RID: 1354
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40004B5")]
		public int vertexIndex;
	}
}
