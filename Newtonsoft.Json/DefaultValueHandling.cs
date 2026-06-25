using System;
using Cpp2IlInjected;

namespace Newtonsoft.Json
{
	// Token: 0x0200000E RID: 14
	[Token(Token = "0x200000E")]
	[Flags]
	public enum DefaultValueHandling
	{
		// Token: 0x0400001B RID: 27
		[Token(Token = "0x400001B")]
		Include = 0,
		// Token: 0x0400001C RID: 28
		[Token(Token = "0x400001C")]
		Ignore = 1,
		// Token: 0x0400001D RID: 29
		[Token(Token = "0x400001D")]
		Populate = 2,
		// Token: 0x0400001E RID: 30
		[Token(Token = "0x400001E")]
		IgnoreAndPopulate = 3
	}
}
