using System;
using Cpp2IlInjected;

namespace TMPro
{
	// Token: 0x02000094 RID: 148
	[Token(Token = "0x2000064")]
	public enum TMP_VertexDataUpdateFlags
	{
		// Token: 0x0400052D RID: 1325
		[Token(Token = "0x4000498")]
		None,
		// Token: 0x0400052E RID: 1326
		[Token(Token = "0x4000499")]
		Vertices,
		// Token: 0x0400052F RID: 1327
		[Token(Token = "0x400049A")]
		Uv0,
		// Token: 0x04000530 RID: 1328
		[Token(Token = "0x400049B")]
		Uv2 = 4,
		// Token: 0x04000531 RID: 1329
		[Token(Token = "0x400049C")]
		Uv4 = 8,
		// Token: 0x04000532 RID: 1330
		[Token(Token = "0x400049D")]
		Colors32 = 16,
		// Token: 0x04000533 RID: 1331
		[Token(Token = "0x400049E")]
		All = 255
	}
}
