using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x02000067 RID: 103
	[Token(Token = "0x2000067")]
	[Flags]
	public enum DepthTextureMode
	{
		// Token: 0x040000FB RID: 251
		[Token(Token = "0x40000FB")]
		None = 0,
		// Token: 0x040000FC RID: 252
		[Token(Token = "0x40000FC")]
		Depth = 1,
		// Token: 0x040000FD RID: 253
		[Token(Token = "0x40000FD")]
		DepthNormals = 2,
		// Token: 0x040000FE RID: 254
		[Token(Token = "0x40000FE")]
		MotionVectors = 4
	}
}
