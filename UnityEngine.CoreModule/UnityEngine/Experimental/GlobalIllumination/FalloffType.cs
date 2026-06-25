using System;
using Cpp2IlInjected;

namespace UnityEngine.Experimental.GlobalIllumination
{
	// Token: 0x0200020C RID: 524
	[Token(Token = "0x200020C")]
	public enum FalloffType : byte
	{
		// Token: 0x04000617 RID: 1559
		[Token(Token = "0x4000617")]
		InverseSquared,
		// Token: 0x04000618 RID: 1560
		[Token(Token = "0x4000618")]
		InverseSquaredNoRangeAttenuation,
		// Token: 0x04000619 RID: 1561
		[Token(Token = "0x4000619")]
		Linear,
		// Token: 0x0400061A RID: 1562
		[Token(Token = "0x400061A")]
		Legacy,
		// Token: 0x0400061B RID: 1563
		[Token(Token = "0x400061B")]
		Undefined
	}
}
