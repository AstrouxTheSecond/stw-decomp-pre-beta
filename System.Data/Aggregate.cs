using System;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x0200004A RID: 74
	[Token(Token = "0x200004A")]
	internal enum Aggregate
	{
		// Token: 0x0400015B RID: 347
		[Token(Token = "0x400015B")]
		None = -1,
		// Token: 0x0400015C RID: 348
		[Token(Token = "0x400015C")]
		Sum = 30,
		// Token: 0x0400015D RID: 349
		[Token(Token = "0x400015D")]
		Avg,
		// Token: 0x0400015E RID: 350
		[Token(Token = "0x400015E")]
		Min,
		// Token: 0x0400015F RID: 351
		[Token(Token = "0x400015F")]
		Max,
		// Token: 0x04000160 RID: 352
		[Token(Token = "0x4000160")]
		Count,
		// Token: 0x04000161 RID: 353
		[Token(Token = "0x4000161")]
		StDev,
		// Token: 0x04000162 RID: 354
		[Token(Token = "0x4000162")]
		Var = 37
	}
}
