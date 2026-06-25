using System;
using Cpp2IlInjected;

namespace Newtonsoft.Json
{
	// Token: 0x02000038 RID: 56
	[Token(Token = "0x2000038")]
	[Flags]
	public enum TypeNameHandling
	{
		// Token: 0x0400010A RID: 266
		[Token(Token = "0x400010A")]
		None = 0,
		// Token: 0x0400010B RID: 267
		[Token(Token = "0x400010B")]
		Objects = 1,
		// Token: 0x0400010C RID: 268
		[Token(Token = "0x400010C")]
		Arrays = 2,
		// Token: 0x0400010D RID: 269
		[Token(Token = "0x400010D")]
		All = 3,
		// Token: 0x0400010E RID: 270
		[Token(Token = "0x400010E")]
		Auto = 4
	}
}
