using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x0200005D RID: 93
	[Token(Token = "0x200005D")]
	public enum RenderingPath
	{
		// Token: 0x040000C3 RID: 195
		[Token(Token = "0x40000C3")]
		UsePlayerSettings = -1,
		// Token: 0x040000C4 RID: 196
		[Token(Token = "0x40000C4")]
		VertexLit,
		// Token: 0x040000C5 RID: 197
		[Token(Token = "0x40000C5")]
		Forward,
		// Token: 0x040000C6 RID: 198
		[Token(Token = "0x40000C6")]
		DeferredLighting,
		// Token: 0x040000C7 RID: 199
		[Token(Token = "0x40000C7")]
		DeferredShading
	}
}
