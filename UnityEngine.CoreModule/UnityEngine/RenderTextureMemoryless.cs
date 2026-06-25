using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x02000072 RID: 114
	[Token(Token = "0x2000072")]
	[Flags]
	public enum RenderTextureMemoryless
	{
		// Token: 0x04000193 RID: 403
		[Token(Token = "0x4000193")]
		None = 0,
		// Token: 0x04000194 RID: 404
		[Token(Token = "0x4000194")]
		Color = 1,
		// Token: 0x04000195 RID: 405
		[Token(Token = "0x4000195")]
		Depth = 2,
		// Token: 0x04000196 RID: 406
		[Token(Token = "0x4000196")]
		MSAA = 4
	}
}
