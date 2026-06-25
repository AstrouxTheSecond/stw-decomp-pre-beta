using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x02000068 RID: 104
	[Token(Token = "0x2000068")]
	public enum MeshTopology
	{
		// Token: 0x04000100 RID: 256
		[Token(Token = "0x4000100")]
		Triangles,
		// Token: 0x04000101 RID: 257
		[Token(Token = "0x4000101")]
		Quads = 2,
		// Token: 0x04000102 RID: 258
		[Token(Token = "0x4000102")]
		Lines,
		// Token: 0x04000103 RID: 259
		[Token(Token = "0x4000103")]
		LineStrip,
		// Token: 0x04000104 RID: 260
		[Token(Token = "0x4000104")]
		Points
	}
}
