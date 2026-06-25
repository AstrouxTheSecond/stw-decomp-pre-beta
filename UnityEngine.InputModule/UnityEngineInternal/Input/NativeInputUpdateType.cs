using System;
using Cpp2IlInjected;

namespace UnityEngineInternal.Input
{
	// Token: 0x02000004 RID: 4
	[Token(Token = "0x2000004")]
	[Flags]
	internal enum NativeInputUpdateType
	{
		// Token: 0x04000006 RID: 6
		[Token(Token = "0x4000006")]
		Dynamic = 1,
		// Token: 0x04000007 RID: 7
		[Token(Token = "0x4000007")]
		Fixed = 2,
		// Token: 0x04000008 RID: 8
		[Token(Token = "0x4000008")]
		BeforeRender = 4,
		// Token: 0x04000009 RID: 9
		[Token(Token = "0x4000009")]
		Editor = 8,
		// Token: 0x0400000A RID: 10
		[Token(Token = "0x400000A")]
		IgnoreFocus = -2147483648
	}
}
