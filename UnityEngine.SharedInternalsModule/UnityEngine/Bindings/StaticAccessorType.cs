using System;
using Cpp2IlInjected;

namespace UnityEngine.Bindings
{
	// Token: 0x02000017 RID: 23
	[Token(Token = "0x2000017")]
	[VisibleToOtherModules]
	internal enum StaticAccessorType
	{
		// Token: 0x0400001C RID: 28
		[Token(Token = "0x400001C")]
		Dot,
		// Token: 0x0400001D RID: 29
		[Token(Token = "0x400001D")]
		Arrow,
		// Token: 0x0400001E RID: 30
		[Token(Token = "0x400001E")]
		DoubleColon,
		// Token: 0x0400001F RID: 31
		[Token(Token = "0x400001F")]
		ArrowWithDefaultReturnIfNull
	}
}
