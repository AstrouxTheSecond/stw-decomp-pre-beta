using System;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000004 RID: 4
	[Token(Token = "0x2000004")]
	internal enum AggregateType
	{
		// Token: 0x04000005 RID: 5
		[Token(Token = "0x4000005")]
		None,
		// Token: 0x04000006 RID: 6
		[Token(Token = "0x4000006")]
		Sum = 4,
		// Token: 0x04000007 RID: 7
		[Token(Token = "0x4000007")]
		Mean,
		// Token: 0x04000008 RID: 8
		[Token(Token = "0x4000008")]
		Min,
		// Token: 0x04000009 RID: 9
		[Token(Token = "0x4000009")]
		Max,
		// Token: 0x0400000A RID: 10
		[Token(Token = "0x400000A")]
		First,
		// Token: 0x0400000B RID: 11
		[Token(Token = "0x400000B")]
		Count,
		// Token: 0x0400000C RID: 12
		[Token(Token = "0x400000C")]
		Var,
		// Token: 0x0400000D RID: 13
		[Token(Token = "0x400000D")]
		StDev
	}
}
