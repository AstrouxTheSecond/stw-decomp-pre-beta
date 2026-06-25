using System;
using Cpp2IlInjected;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x02000221 RID: 545
	[Token(Token = "0x2000221")]
	[Flags]
	public enum TextureCreationFlags
	{
		// Token: 0x0400066D RID: 1645
		[Token(Token = "0x400066D")]
		None = 0,
		// Token: 0x0400066E RID: 1646
		[Token(Token = "0x400066E")]
		MipChain = 1,
		// Token: 0x0400066F RID: 1647
		[Token(Token = "0x400066F")]
		Crunch = 64
	}
}
