using System;
using Cpp2IlInjected;

namespace Newtonsoft.Json
{
	// Token: 0x02000033 RID: 51
	[Token(Token = "0x2000033")]
	[Flags]
	public enum PreserveReferencesHandling
	{
		// Token: 0x040000F5 RID: 245
		[Token(Token = "0x40000F5")]
		None = 0,
		// Token: 0x040000F6 RID: 246
		[Token(Token = "0x40000F6")]
		Objects = 1,
		// Token: 0x040000F7 RID: 247
		[Token(Token = "0x40000F7")]
		Arrays = 2,
		// Token: 0x040000F8 RID: 248
		[Token(Token = "0x40000F8")]
		All = 3
	}
}
