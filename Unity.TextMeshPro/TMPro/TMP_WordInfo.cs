using System;
using Cpp2IlInjected;

namespace TMPro
{
	// Token: 0x02000098 RID: 152
	[Token(Token = "0x2000068")]
	public struct TMP_WordInfo
	{
		// Token: 0x06000586 RID: 1414 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000513")]
		[Address(RVA = "0x31D4E0", Offset = "0x31C8E0", VA = "0x1031D4E0")]
		public string GetWord()
		{
			return null;
		}

		// Token: 0x04000544 RID: 1348
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004AF")]
		public TMP_Text textComponent;

		// Token: 0x04000545 RID: 1349
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40004B0")]
		public int firstCharacterIndex;

		// Token: 0x04000546 RID: 1350
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40004B1")]
		public int lastCharacterIndex;

		// Token: 0x04000547 RID: 1351
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40004B2")]
		public int characterCount;
	}
}
