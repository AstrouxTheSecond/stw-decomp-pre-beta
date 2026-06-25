using System;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x02000199 RID: 409
	[Token(Token = "0x2000199")]
	internal enum CookieVariant
	{
		// Token: 0x04000606 RID: 1542
		[Token(Token = "0x4000606")]
		Unknown,
		// Token: 0x04000607 RID: 1543
		[Token(Token = "0x4000607")]
		Plain,
		// Token: 0x04000608 RID: 1544
		[Token(Token = "0x4000608")]
		Rfc2109,
		// Token: 0x04000609 RID: 1545
		[Token(Token = "0x4000609")]
		Rfc2965,
		// Token: 0x0400060A RID: 1546
		[Token(Token = "0x400060A")]
		Default = 2
	}
}
