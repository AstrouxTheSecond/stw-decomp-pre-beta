using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.XR
{
	// Token: 0x02000019 RID: 25
	[Token(Token = "0x2000019")]
	[Flags]
	[UsedByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4F9C0", Offset = "0x4EDC0")]
	public enum MeshVertexAttributes
	{
		// Token: 0x0400005F RID: 95
		[Token(Token = "0x400005F")]
		None = 0,
		// Token: 0x04000060 RID: 96
		[Token(Token = "0x4000060")]
		Normals = 1,
		// Token: 0x04000061 RID: 97
		[Token(Token = "0x4000061")]
		Tangents = 2,
		// Token: 0x04000062 RID: 98
		[Token(Token = "0x4000062")]
		UVs = 4,
		// Token: 0x04000063 RID: 99
		[Token(Token = "0x4000063")]
		Colors = 8
	}
}
