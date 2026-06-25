using System;
using Cpp2IlInjected;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x02000222 RID: 546
	[Token(Token = "0x2000222")]
	public enum FormatUsage
	{
		// Token: 0x04000671 RID: 1649
		[Token(Token = "0x4000671")]
		Sample,
		// Token: 0x04000672 RID: 1650
		[Token(Token = "0x4000672")]
		Linear,
		// Token: 0x04000673 RID: 1651
		[Token(Token = "0x4000673")]
		Sparse,
		// Token: 0x04000674 RID: 1652
		[Token(Token = "0x4000674")]
		Render = 4,
		// Token: 0x04000675 RID: 1653
		[Token(Token = "0x4000675")]
		Blend,
		// Token: 0x04000676 RID: 1654
		[Token(Token = "0x4000676")]
		GetPixels,
		// Token: 0x04000677 RID: 1655
		[Token(Token = "0x4000677")]
		SetPixels,
		// Token: 0x04000678 RID: 1656
		[Token(Token = "0x4000678")]
		SetPixels32,
		// Token: 0x04000679 RID: 1657
		[Token(Token = "0x4000679")]
		ReadPixels,
		// Token: 0x0400067A RID: 1658
		[Token(Token = "0x400067A")]
		LoadStore,
		// Token: 0x0400067B RID: 1659
		[Token(Token = "0x400067B")]
		MSAA2x,
		// Token: 0x0400067C RID: 1660
		[Token(Token = "0x400067C")]
		MSAA4x,
		// Token: 0x0400067D RID: 1661
		[Token(Token = "0x400067D")]
		MSAA8x,
		// Token: 0x0400067E RID: 1662
		[Token(Token = "0x400067E")]
		StencilSampling = 15
	}
}
