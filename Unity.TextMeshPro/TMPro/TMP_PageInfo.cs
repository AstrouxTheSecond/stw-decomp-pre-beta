using System;
using Cpp2IlInjected;

namespace TMPro
{
	// Token: 0x02000096 RID: 150
	[Token(Token = "0x2000066")]
	public struct TMP_PageInfo
	{
		// Token: 0x04000538 RID: 1336
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004A3")]
		public int firstCharacterIndex;

		// Token: 0x04000539 RID: 1337
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40004A4")]
		public int lastCharacterIndex;

		// Token: 0x0400053A RID: 1338
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40004A5")]
		public float ascender;

		// Token: 0x0400053B RID: 1339
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40004A6")]
		public float baseLine;

		// Token: 0x0400053C RID: 1340
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40004A7")]
		public float descender;
	}
}
