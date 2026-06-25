using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000627 RID: 1575
	[Token(Token = "0x2000627")]
	internal enum ControllerCommand
	{
		// Token: 0x04001937 RID: 6455
		[Token(Token = "0x4001937")]
		Update,
		// Token: 0x04001938 RID: 6456
		[Token(Token = "0x4001938")]
		SendManifest = -1,
		// Token: 0x04001939 RID: 6457
		[Token(Token = "0x4001939")]
		Enable = -2,
		// Token: 0x0400193A RID: 6458
		[Token(Token = "0x400193A")]
		Disable = -3
	}
}
